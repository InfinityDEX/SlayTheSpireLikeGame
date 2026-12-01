using CardsComponent;
using CreaturesComponent;
using SaveDataComponent;
using System;
using System.Linq;
using UnityEngine.UI;

namespace BattleComponent.BattleState
{
    /// <summary>
    /// 初期化
    /// </summary>
    public class InitializePhase : IBattlePhase
    {
        /// <summary>
        /// デッキマネージャー
        /// </summary>
        private DeckManager deckManager;

        /// <summary>
        /// エネミーマネージャー
        /// </summary>
        private EnemyManager enemyManager;

        /// <summary>
        /// プレイヤーマネージャー
        /// </summary>
        private PlayerManager playerManager;

        /// <summary>
        /// セーブデータホルダー
        /// </summary>
        private SaveDataHolder saveDataHolder;

        /// <summary>
        /// ターン終了ボタン
        /// </summary>
        private Button turnEndButton;

        /// <summary>
        /// ドローフェーズの状態定義（遷移先）
        /// </summary>
        private DrawPhase drawPhase;

        /// <summary>
        /// 最初の更新かどうか
        /// </summary>
        private bool isFirstUpdate = true;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="deckManager">デッキマネージャー</param>
        /// <param name="enemyManager">エネミーマネージャー</param>
        /// <param name="playerManager">プレイヤーマネージャー</param>
        /// <param name="saveDataHolder">セーブデータホルダー</param>
        /// <param name="turnEndButton">ターン終了ボタン</param>
        public InitializePhase(
            DeckManager deckManager,
            EnemyManager enemyManager,
            PlayerManager playerManager,
            SaveDataHolder saveDataHolder,
            Button turnEndButton)
        {
            this.deckManager = deckManager;
            this.enemyManager = enemyManager;
            this.playerManager = playerManager;
            this.saveDataHolder = saveDataHolder;
            this.turnEndButton = turnEndButton;

            // ターン終了ボタンを無効状態にする
            turnEndButton.interactable = false;
        }

        /// <summary>
        /// 遷移する状態定義の設定
        /// </summary>
        /// <param name="drawPhase">ドローフェーズの状態定義</param>
        public void SetTransitionPhase(DrawPhase drawPhase)
        {
            this.drawPhase = drawPhase;
        }

        /// <summary>
        /// 状態の更新
        /// </summary>
        /// <returns>次の状態</returns>
        public IBattlePhase UpdatePhase()
        {
            // プレイヤーの体力値をセーブデータから取得
            if (isFirstUpdate && saveDataHolder != null)
            {
                playerManager.Player.SetHealth(saveDataHolder.SaveData.currentHealth);
                isFirstUpdate = false;
            }

            // 全てのエネミークリーチャーがStart処理を終えるまで待つ
            if (enemyManager.Enemies.All(e => e.IsEndStartFunc()))
            {
                // エネミーの次の行動をエネミーの頭上に表示する
                enemyManager.Enemies.ForEach(e => e.RefreshActionBatch());

                // デッキデータのクリーンナップ(シャッフルも行う)
                deckManager.ClearDeck();

                // このフェーズは1バトル中1回のみの実行で、基本戻ってこない予定だが、
                // 仕様変更等でコードが変わった時にバグらないよう一応trueに戻しておく
                isFirstUpdate = true;

                // ドローフェーズへ
                if (drawPhase == null) throw new InvalidOperationException($"{nameof(drawPhase)}がnullです。次のフェーズへ遷移できません。");
                return drawPhase;
            }
            
            return this;
        }
    }
}
