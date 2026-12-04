using AudioComponent;
using CardsComponent;
using CreaturesComponent;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VContainer;
using VisualEffectsComponent;

namespace BattleComponent
{
    /// <summary>
    /// カードをマウスで掴んで使用する機能を提供するクラス
    /// </summary>
    public class CardDragHandler : MonoBehaviour
    {
        [SerializeField, Header("ドラッグ先のレイヤー")]
        private LayerMask targetLayers = ~0; // 必要なら Layer を絞る

        [SerializeField, Header("カードプレイ判定とする為にカードを動かす必要のある最短距離")]
        private float cardPlayDragDistance = 2;

        /// <summary>
        /// 現在ホールド中のカード実体
        /// </summary>
        private Card holdCard = null;

        /// <summary>
        /// マウスをホールド開始した位置
        /// </summary>
        private Vector3 holdPos;

        /// <summary>
        /// マウスホールド開始位置から掴んでいるカードの中心位置とのオフセット
        /// </summary>
        private Vector3 dragOffset;

        /// <summary>
        /// エナジーマネージャー
        /// </summary>
        private EnergyManager energyManager;

        /// <summary>
        /// プレイヤーマネージャー
        /// </summary>
        private PlayerManager playerManager;

        /// <summary>
        /// エネミーマネージャー
        /// </summary>
        private EnemyManager enemyManager;

        /// <summary>
        /// ビジュアルエフェクトライブラリ
        /// </summary>
        private VisualEffectLibrary visualEffectLibrary;

        /// <summary>
        /// オーディオコントローラー
        /// </summary>
        private AudioController audioController;

        /// <summary>
        /// デッキマネージャー
        /// </summary>
        private DeckManager deckManager;

        /// <summary>
        /// 手札の見た目制御コンポーネント
        /// </summary>
        private HandView handView;

        /// <summary>
        /// 依存性注入
        /// </summary>
        /// <param name="energyManager">エナジーマネージャー</param>
        /// <param name="visualEffectLibrary">ビジュアルエフェクトライブラリ</param>
        /// <param name="playerManager">プレイヤーマネージャー</param>
        /// <param name="enemyManager">エネミーマネージャー</param>
        /// <param name="audioController">オーディオコントローラー</param>
        /// <param name="deckManager">デッキマネージャー</param>
        /// <param name="handView">手札の見た目制御コンポーネント</param>
        [Inject]
        public void Init(
            EnergyManager energyManager,
            VisualEffectLibrary visualEffectLibrary,
            PlayerManager playerManager,
            EnemyManager enemyManager,
            AudioController audioController,
            DeckManager deckManager,
            HandView handView)
        {
            this.energyManager = energyManager;
            this.visualEffectLibrary = visualEffectLibrary;
            this.enemyManager = enemyManager;
            this.playerManager = playerManager;
            this.audioController = audioController;
            this.deckManager = deckManager;
            this.handView = handView;
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector3 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Vector2 point = new Vector2(world.x, world.y);
                Collider2D hit = Physics2D.OverlapPoint(point, targetLayers);
                holdCard = hit?.GetComponent<Card>();
                if (holdCard == null) return;
                holdPos = holdCard.transform.position;
                // クリックした位置とのズレを保持（カード中心がマウスに吸い付かない）
                dragOffset = holdPos - world;
            }

            if (Input.GetMouseButton(0) && holdCard != null)
            {
                Vector3 world = GetMouseWorldPosition();
                world.z = 0; // z座標は変更する必要がないのでそのまま
                holdCard.transform.position = world + dragOffset;
            }
            if (Input.GetMouseButtonUp(0) && holdCard != null)
            {
                // マウスカーソルの座標算出
                Vector3 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Vector2 point = new Vector2(world.x, world.y);
                // ドラッグ中のカードのコストを取得
                int cost = holdCard.ThisCardData.Cost;

                // エナジーが支払えるか確認して、払えたらカードの効果を適用する。
                if (energyManager.CanAfford(cost) && TryResolveTargets(point, out var creatures))
                {
                    // エナジーを消費する
                    energyManager.UseEnergy(cost);

                    // カードを実行する
                    PlayCard(creatures);
                }
                // 元の位置に戻す
                holdCard.transform.position = holdPos;
                holdCard = null;
            }
        }

        /// <summary>
        /// ゲーム内のワールド座標系で見たときのマウス座標を取得する
        /// </summary>
        /// <returns>ワールド座標系上のマウス座標</returns>
        private Vector3 GetMouseWorldPosition()
        {
            Vector3 screenPos = Input.mousePosition;
            // カードのZ深度を使うと、2Dでも正確に変換できる
            if (holdCard != null)
                screenPos.z = Camera.main.WorldToScreenPoint(holdCard.transform.position).z;
            else
                screenPos.z = -Camera.main.transform.position.z;
            return Camera.main.ScreenToWorldPoint(screenPos);
        }

        /// <summary>
        /// カードを実行する
        /// </summary>
        /// <param name="creatures">カード効果の対象クリーチャーの一覧</param>
        private void PlayCard(IReadOnlyList<Creature> creatures)
        {
            // 掴んでいるカードを実行する
            holdCard.Play(creatures);

            // 音声の再生
            audioController.FireWwiseEvent(holdCard.ThisCardData.CastCardSE_Event);

            // ビジュアルエフェクトを生成
            GameObject visualEffectPrefab = visualEffectLibrary.GetEffectById(holdCard.ThisCardData.VisualEffectID);
            foreach (var selectCreature in creatures)
            {
                if (visualEffectPrefab != null)
                {
                    GameObject ve = Instantiate(visualEffectPrefab);
                    ve.transform.position = selectCreature.transform.position;
                }
            }
            
            // カードを捨て札に置く
            deckManager.DiscardCardById(holdCard.HandIdx);

            // カードをゲーム空間から削除
            Destroy(holdCard.gameObject);

            // 手札の配置リセット
            handView.ResetHandCardView();
        }

        /// <summary>
        /// 効果対象のターゲットをカードの種別から選出する
        /// </summary>
        /// <param name="mousePoint">マウスカーソルの座標</param>
        /// <param name="creatures">カードの効果対象クリーチャーリスト（出力）</param>
        /// <returns>ターゲットを選出できたか？</returns>
        private bool TryResolveTargets(Vector2 mousePoint, out IReadOnlyList<Creature> creatures)
        {
            switch (holdCard.ThisCardData.TargetType)
            {
                case CardData.Target.OneEnemy:
                    // マウスカーソルがエネミーの位置にある場合、そのエネミーを
                    // 効果対象クリーチャーとして設定する。
                    // もしもドラッグ先にエネミークリーチャーが無ければ、nullを渡す。
                    Collider2D hit = Physics2D.OverlapPoint(mousePoint, targetLayers);
                    var selectCreature = hit?.GetComponent<Creature>();
                    if (selectCreature is Enemy)
                    {
                        creatures = new List<Creature> { selectCreature };
                        return true;
                    }
                    else
                    {
                        // nullを渡す。（カード不発）
                        creatures = null;
                        return false;
                    }
                case CardData.Target.AllEnemy:
                    // カードをドラッグし始めた地点からcardPlayDragDistanceの値以上の距離移動させていたら、
                    // 全てのエネミーを効果対象クリーチャーとして設定する。
                    // もしもドラッグ距離がcardPlayDragDistance以下なら、nullを渡す。
                    if (IsDraggedEnough(mousePoint))
                    {
                        creatures = enemyManager.Enemies.ToList();
                        return true;
                    }
                    else
                    {
                        // nullを渡す。（カード不発）
                        creatures = null;
                        return false;
                    }
                case CardData.Target.OnePlayer:
                    // カードをドラッグし始めた地点からcardPlayDragDistanceの値以上の距離移動させていたら、
                    // プレイヤーを効果対象クリーチャーとして設定する。
                    // もしもドラッグ距離がcardPlayDragDistance以下なら、nullを渡す。
                    if (IsDraggedEnough(mousePoint))
                    {
                        creatures = new List<Creature> { playerManager.Player };
                        return true;
                    }
                    else
                    {
                        // nullを渡す。（カード不発）
                        creatures = null;
                        return false;
                    }
                default:
                    // nullを渡す。（カード不発）
                    creatures = null;
                    return false;
            }
        }

        /// <summary>
        /// マウスドラッグの距離がカード使用のトリガーとして
        /// 設定している距離以上になっているか確認
        /// </summary>
        /// <param name="mousePoint">マウスカーソル座標</param>
        /// <returns>カード使用条件で定義した距離(cardPlayDragDistance)以上マウスドラッグしたらtrue</returns>
        private bool IsDraggedEnough(Vector2 mousePoint)
        {
            return Vector3.Distance(holdPos, mousePoint) >= cardPlayDragDistance;
        }
    }
}
