using UnityEngine;

namespace CreaturesComponent
{
    /// <summary>
    /// 戦士クラス
    ///
    /// ノーマルエネミー
    /// </summary>
    public class Warrior : Enemy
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
            Slash = 1, // 斬撃
            PumpUp = 2, // 身体強化
            ConsecutiveSlash = 3, // 連続切り
        }

        [SerializeField, Header("現在の行動パターン")]
        private ActionPattern currentActionPattern;

        [SerializeField, Header("戦士のアニメータ")]
        private Animator animator;

        ///////////////////////////////////////////////////////////
        // 斬撃に関するパラメータ
        ///////////////////////////////////////////////////////////
        [Space]
        [Space]
        [Header("■斬撃")]
        [SerializeField, Header("斬撃ダメージ")]
        private int slashDamage = 10;

        /// <summary>
        /// アニメーション開始から斬撃が当たるまでの時間
        /// </summary>
        private const float slashTime = 0.5f;
        ///////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////
        // 連続斬撃に関するパラメータ
        ///////////////////////////////////////////////////////////
        [Space]
        [Space]
        [Header("■連続斬撃")]
        [SerializeField, Header("連撃斬撃の回数")]
        private int consecutiveSlashCount = 3;

        /// <summary>
        /// 現在連撃攻撃の何回目の斬撃中か
        /// </summary>
        private int currentConsecutiveSlashCount = 1;
        ///////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////
        // 身体強化に関するパラメータ
        ///////////////////////////////////////////////////////////
        [Space]
        [Space]
        [Header("■身体強化")]
        [SerializeField, Header("身体強化時に上がる筋力")]
        private int muscleNum = 5;

        /// <summary>
        /// アニメーション開始から強化魔法が適用されるまでの時間
        /// </summary>
        private const float pumpUpTime = 0.5f;
        ///////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////
        // サウンドエフェクト
        ///////////////////////////////////////////////////////////
        [Space]
        [Space]
        [Header("■サウンドエフェクト")]
        [SerializeField, Header("斬撃音再生イベント(Wwiseイベント)")]
        private AK.Wwise.Event slashSE_Event;

        [SerializeField, Header("身体強化音再生イベント(Wwiseイベント)")]
        private AK.Wwise.Event pumpUpSE_Event;
        ///////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////
        // ビジュアルエフェクト
        ///////////////////////////////////////////////////////////
        [Space]
        [Space]
        [Header("■ビジュアルエフェクト")]
        [SerializeField, Header("斬撃エフェクト（Prefab）")]
        private GameObject slashEffectPrefab;

        [SerializeField, Header("身体強化エフェクト（Prefab）")]
        private GameObject pumpUpEffectPrefab;
        ///////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////
        // アクションバッジ
        ///////////////////////////////////////////////////////////
        [Space]
        [Space]
        [Header("■アクションバッジ")]
        [SerializeField, Header("斬撃アクションバッジ（Sprite）")]
        private Sprite slashActionBadgeSprite;

        [SerializeField, Header("連続斬撃アクションバッジ（Sprite）")]
        private Sprite consecutiveSlashActionBadgeSprite;

        [SerializeField, Header("身体強化アクションバッジ（Sprite）")]
        private Sprite pumpUpActionBadgeSprite;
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
        /// 次の行動を表すバッジを更新する
        /// </summary>
        public override void RefreshActionBadge()
        {
            BadgeManager.ResetActionBadgees();

            IconBadge badge = null;
            switch (currentActionPattern)
            {
                case ActionPattern.Slash:
                    // 斬撃発動バッジ表示
                    badge = BadgeManager.GenerateActionBadge(slashActionBadgeSprite);
                    badge.effectCount = slashDamage + Muscle;
                    break;
                case ActionPattern.ConsecutiveSlash:
                    // 連続斬撃発動バッジ表示
                    badge = BadgeManager.GenerateActionBadge(consecutiveSlashActionBadgeSprite);
                    badge.effectCount = slashDamage + Muscle;
                    badge.ratioCount = consecutiveSlashCount;
                    break;
                case ActionPattern.PumpUp:
                    // 身体強化バッジ表示
                    badge = BadgeManager.GenerateActionBadge(pumpUpActionBadgeSprite);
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
            ActionPattern[] patterns = { ActionPattern.Slash, ActionPattern.ConsecutiveSlash, ActionPattern.PumpUp };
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
                case ActionPattern.Slash:
                    if (Slash())
                    {
                        currentActionPattern = GetRandomNonIdleAction();
                        return true;
                    }
                    break;
                case ActionPattern.ConsecutiveSlash:
                    if (ConsecutiveSlash())
                    {
                        currentActionPattern = GetRandomNonIdleAction();
                        return true;
                    }
                    break;
                case ActionPattern.PumpUp:
                    if (PumpUp())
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
        /// 斬撃
        /// </summary>
        /// <returns>行動完了したか？</returns>
        private bool Slash()
        {
            // アニメーション起動
            if (animator != null && !inAction)
            {
                animator.SetTrigger("Slash");
                inAction = true;
            }
            animationCurrentTime += Time.deltaTime;
            if (animationCurrentTime >= slashTime)
            {
                Debug.Log("斬撃発動");
                if (slashSE_Event != null) AudioControllerInstance.FireWwiseEvent(slashSE_Event);
                animationCurrentTime = 0;
                inAction = false;
                PlayerManagerInstance.Player.TakeDamage(slashDamage + Muscle);

                // ビジュアルエフェクトを生成
                if (slashEffectPrefab != null)
                {
                    GameObject ve = Instantiate(slashEffectPrefab);

                    ve.transform.position = PlayerManagerInstance.Player.transform.position;
                }

                currentActionPattern = ActionPattern.Idle;
                return true;
            }
            return false;
        }

        /// <summary>
        /// 連続斬撃
        /// </summary>
        /// <returns>行動完了したか？</returns>
        private bool ConsecutiveSlash()
        {
            // アニメーション起動
            if (animator != null && !inAction)
            {
                animator.SetTrigger("Slash");
                animator.SetBool("ConsecutiveSlash", true);
                inAction = true;
            }
            animationCurrentTime += Time.deltaTime;
            if (animationCurrentTime >= slashTime)
            {
                Debug.Log("斬撃発動");
                if (slashSE_Event != null) AudioControllerInstance.FireWwiseEvent(slashSE_Event);
                animationCurrentTime = 0;
                PlayerManagerInstance.Player.TakeDamage(slashDamage + Muscle);

                // ビジュアルエフェクトを生成
                if (slashEffectPrefab != null)
                {
                    GameObject ve = Instantiate(slashEffectPrefab);

                    ve.transform.position = PlayerManagerInstance.Player.transform.position;
                }

                if (consecutiveSlashCount <= currentConsecutiveSlashCount)
                {
                    inAction = false;
                    currentConsecutiveSlashCount = 1;
                    animator.SetBool("ConsecutiveSlash", false);
                    currentActionPattern = ActionPattern.Idle;
                    return true;
                }
                currentConsecutiveSlashCount++;
            }
            return false;
        }

        /// <summary>
        /// 身体強化（PumpUp）処理
        /// </summary>
        /// <returns>行動完了したか？</returns>
        private bool PumpUp()
        {
            // アニメーション起動
            if (animator != null && !inAction)
            {
                animator.SetTrigger("PumpUp");
                inAction = true;
            }
            animationCurrentTime += Time.deltaTime;
            if (animationCurrentTime >= pumpUpTime)
            {
                Debug.Log("身体強化(PumpUp)を発動");
                animationCurrentTime = 0;
                inAction = false;

                // 筋力上昇等のパラメータ強化処理
                AddMuscle(muscleNum);
                if (pumpUpEffectPrefab != null)
                {
                    var go = Instantiate(pumpUpEffectPrefab);
                    go.transform.position = transform.position;
                }


                if (pumpUpSE_Event != null) AudioControllerInstance.FireWwiseEvent(pumpUpSE_Event);

                currentActionPattern = ActionPattern.Idle;
                return true;
            }
            return false;
        }
    }
}
