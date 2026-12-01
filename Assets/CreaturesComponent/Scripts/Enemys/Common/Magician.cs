using UnityEngine;

namespace CreaturesComponent
{
    /// <summary>
    /// 魔法使いクラス
    /// 
    /// ノーマルエネミー
    /// </summary>
    public class Magician : Enemy
    {
        /// <summary>
        /// アニメーション経過時間
        /// </summary>
        private float animationCurrentTime = 0;

        /// <summary>
        /// 行動中かどうか
        /// </summary>
        private bool inAction = false;

        /// <summary>
        /// 行動パターン
        /// </summary>
        private enum ActionPattern
        {
            Idle = 0, // 待機状態
            CastMagic = 1, // 魔法攻撃
            Guard = 2, // シールド展開
        }

        [SerializeField, Header("現在の行動パターン")]
        private ActionPattern currentActionPattern;

        [SerializeField, Header("魔法使いのアニメータ")]
        private Animator animator;

        /// <summary>
        /// アニメーション開始から詠唱した魔法の効果が適応されるまでの時間
        /// （魔法攻撃・シールド展開で共通）
        /// </summary>
        private const float castTime = 0.5f;

        ///////////////////////////////////////////////////////////
        // 魔法攻撃に関するパラメータ
        ///////////////////////////////////////////////////////////
        [Space]
        [Space]
        [Header("■魔法攻撃")]
        [SerializeField, Header("魔法のダメージ")]
        private int magicDamage = 10;
        ///////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////
        // シールド展開に関するパラメータ
        ///////////////////////////////////////////////////////////
        [Space]
        [Space]
        [Header("■シールド展開")]
        [SerializeField, Header("シールド展開で貼るシールド数")]
        private int activateShieldNum = 5;
        ///////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////
        // サウンドエフェクト
        ///////////////////////////////////////////////////////////
        [Space]
        [Space]
        [Header("■サウンドエフェクト")]
        [SerializeField, Header("魔法発動音再生イベント(Wwiseイベント)")]
        private AK.Wwise.Event magicCastSE_Event;

        [SerializeField, Header("シールド展開音再生イベント(Wwiseイベント)")]
        private AK.Wwise.Event activateShieldSE_Event;
        ///////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////
        // ビジュアルエフェクト
        ///////////////////////////////////////////////////////////
        [Space]
        [Space]
        [Header("■ビジュアルエフェクト")]
        [SerializeField, Header("魔法攻撃エフェクト（Prefab）")]
        private GameObject magicCastEffectPrefab;

        [SerializeField, Header("シールド展開エフェクト（Prefab）")]
        private GameObject activateShieldEffectPrefab;
        ///////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////
        // アクションバッチ
        ///////////////////////////////////////////////////////////
        [Space]
        [Space]
        [Header("■アクションバッチ")]
        [SerializeField, Header("魔法攻撃アクションバッチ（Sprite）")]
        private Sprite magicCastActionBatchSprite;

        [SerializeField, Header("シールド展開アクションバッチ（Sprite）")]
        private Sprite activateShieldActionBatchSprite;
        ///////////////////////////////////////////////////////////

        private void Awake()
        {
            // ダメージを受けたときの処理をイベント処理に登録
            RegisterTakeDamageEvent(ExecuteTakeDamageAnima);
            currentActionPattern = GetRandomNonIdleAction();
        }

        /// <summary>
        /// 被ダメージ時のアニメーション再生処理
        /// 
        /// damageとhpは本関数を登録するイベントハンドラ側が
        /// 指定している引数の為、使用していないが残す
        /// </summary>
        /// <param name="damage">ダメージ量</param>
        /// <param name="hp">体力</param>
        private void ExecuteTakeDamageAnima(int damage, int hp)
        {
            animator.SetTrigger("TakeDamage");
        }

        /// <summary>
        /// 次の行動を表すバッチを更新する
        /// </summary>
        public override void RefreshActionBatch()
        {
            BatchManager.ResetActionBatches();

            IconBatch batch = null;
            switch(currentActionPattern)
            {
                case ActionPattern.CastMagic:
                    // 魔法発動バッチ表示
                    batch = BatchManager.GenerateActionBatch(magicCastActionBatchSprite);
                    batch.effectCount = magicDamage;
                    break;
                case ActionPattern.Guard:
                    // シールド展開バッチ表示
                    batch = BatchManager.GenerateActionBatch(activateShieldActionBatchSprite);
                    break;
                case ActionPattern.Idle:
                    break;
            }
        } 

        /// <summary>
        /// Idle以外の行動パターンをランダムで返す
        /// </summary>
        /// <returns>Idle以外のActionPattern</returns>
        private ActionPattern GetRandomNonIdleAction()
        {
            ActionPattern[] patterns = { ActionPattern.CastMagic, ActionPattern.Guard };
            int idx = Random.Range(0, patterns.Length);
            return patterns[idx];
        }

        /// <summary>
        /// 現在の行動パターンに合わせてアクション実行
        /// </summary>
        /// <returns>アクションは完了したか？（まだ行動中ならfalse。アニメーションの実行等全ての処理が終わったらtrue）</returns>
        public override bool Action()
        {
            switch (currentActionPattern)
            {
                case ActionPattern.CastMagic:
                    if (CastMagic()) 
                    {
                        currentActionPattern = GetRandomNonIdleAction();
                        return true;
                    }
                    break;
                case ActionPattern.Guard:
                    if (ActivateShield()) 
                    {
                        currentActionPattern = GetRandomNonIdleAction();
                        return true;
                    }
                    break;
                case ActionPattern.Idle:
                    Debug.LogError("本来であればここは通らないはず");
                    Debug.Log("様子をうかがっている");
                    return false;
            }
            return false;
        }

        /// <summary>
        /// 魔法詠唱
        /// </summary>
        /// <returns>行動完了したか？</returns>
        private bool CastMagic()
        {
            // アニメーション起動
            if(animator != null && !inAction)
            {
                animator.SetTrigger("CastMagic");
                inAction = true;
            }
            animationCurrentTime += Time.deltaTime;
            if(animationCurrentTime >= castTime)
            {
                Debug.Log("魔法発動");
                if (magicCastSE_Event != null) AudioControllerInstance.FireWwiseEvent(magicCastSE_Event);
                animationCurrentTime = 0;
                // プレイヤーにダメージを与える
                PlayerManagerInstance.Player.TakeDamage(magicDamage);
                inAction = false;

                // ビジュアルエフェクトを生成
                if (magicCastEffectPrefab != null)
                {
                    GameObject ve = Instantiate(magicCastEffectPrefab);

                    ve.transform.position = PlayerManagerInstance.Player.transform.position;
                }
                currentActionPattern = ActionPattern.Idle;
                return true;
            }
            return false;
        }

        /// <summary>
        /// シールド展開
        /// </summary>
        /// <returns>行動完了したか？</returns>
        private bool ActivateShield()
        {
            // アニメーション起動
            if(animator != null && !inAction)
            {
                animator.SetTrigger("ActivateShield");
                inAction = true;
            }
            animationCurrentTime += Time.deltaTime;
            if(animationCurrentTime >= castTime)
            {
                Debug.Log("シールド展開");
                if (activateShieldSE_Event != null) AudioControllerInstance.FireWwiseEvent(activateShieldSE_Event);
                animationCurrentTime = 0;
                inAction = false;

                // シールドを張る
                AddBlock(activateShieldNum);

                if (activateShieldEffectPrefab != null)
                {
                    var go = Instantiate(activateShieldEffectPrefab);
                    go.transform.position = transform.position;
                }

                currentActionPattern = ActionPattern.Idle;
                return true;
            }
            return false;
        }
    }
}
