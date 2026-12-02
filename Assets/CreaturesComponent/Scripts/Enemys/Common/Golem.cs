using UnityEngine;

namespace CreaturesComponent
{
    /// <summary>
    /// ゴーレム（ロボット）のクラス
    /// 
    /// エリートエネミー
    /// </summary>
    public class Golem : Enemy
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
            Punch = 1, // パンチ
            Defense = 2, // 防御魔法(全体防御)
        }

        [SerializeField, Header("現在の行動パターン")]
        private ActionPattern currentActionPattern;

        [SerializeField, Header("ゴーレムのアニメータ")]
        private Animator animator;

        ///////////////////////////////////////////////////////////
        // パンチに関するパラメータ
        ///////////////////////////////////////////////////////////
        [Space]
        [Space]
        [Header("■パンチ")]
        [SerializeField, Header("パンチダメージ")]
        private int punchDamage = 10;

        /// <summary>
        /// アニメーション開始からパンチ攻撃が実際に放たれるまでの時間
        /// </summary>
        private const float punchTime = 0.5f;
        ///////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////
        // 防御魔法に関するパラメータ
        ///////////////////////////////////////////////////////////
        [Space]
        [Space]
        [Header("■防御魔法")]
        [SerializeField, Header("防御魔法で全体に振りまくShield値")]
        private int defenceShieldNum = 10;

        /// <summary>
        /// アニメーション開始から防御魔法が実際に適用されるまでの時間
        /// </summary>
        private const float defenseTime = 0.5f;
        ///////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////
        // サウンドエフェクト
        ///////////////////////////////////////////////////////////
        [Space]
        [Space]
        [Header("■サウンドエフェクト")]
        [SerializeField, Header("パンチ音再生イベント(Wwiseイベント)")]
        private AK.Wwise.Event punchSE_Event;

        [SerializeField, Header("防御魔法音再生イベント(Wwiseイベント)")]
        private AK.Wwise.Event defenseSE_Event;
        ///////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////
        // ビジュアルエフェクト
        ///////////////////////////////////////////////////////////
        [Space]
        [Space]
        [Header("■ビジュアルエフェクト")]
        [SerializeField, Header("パンチエフェクト（Prefab）")]
        private GameObject punchEffectPrefab;

        [SerializeField, Header("防御魔法エフェクト（Prefab）")]
        private GameObject defenseEffectPrefab;
        ///////////////////////////////////////////////////////////

        ///////////////////////////////////////////////////////////
        // アクションバッジ
        ///////////////////////////////////////////////////////////
        [Space]
        [Space]
        [Header("■アクションバッジ")]
        [SerializeField, Header("パンチアクションバッジ（Sprite）")]
        private Sprite punchActionBadgeSprite;

        [SerializeField, Header("防御魔法アクションバッジ（Sprite）")]
        private Sprite defenseActionBadgeSprite;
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
                case ActionPattern.Punch:
                    // パンチ発動バッジ表示
                    badge = BadgeManager.GenerateActionBadge(punchActionBadgeSprite);
                    badge.effectCount = punchDamage + Muscle;
                    break;
                case ActionPattern.Defense:
                    // 防御魔法発動バッジ表示
                    badge = BadgeManager.GenerateActionBadge(defenseActionBadgeSprite);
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
            ActionPattern[] patterns = { ActionPattern.Punch, ActionPattern.Defense };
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
                case ActionPattern.Punch:
                    if (Punch())
                    {
                        currentActionPattern = GetRandomNonIdleAction();
                        return true;
                    }
                    break;
                case ActionPattern.Defense:
                    if (Defense())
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
        /// パンチ
        /// </summary>
        /// <returns>行動完了したか？</returns>
        private bool Punch()
        {
            // アニメーション起動
            if (animator != null && !inAction)
            {
                animator.SetTrigger("Punch");
                inAction = true;
            }
            animationCurrentTime += Time.deltaTime;
            if (animationCurrentTime >= punchTime)
            {
                Debug.Log("パンチ発動");
                if (punchSE_Event != null) AudioControllerInstance.FireWwiseEvent(punchSE_Event);
                animationCurrentTime = 0;
                inAction = false;
                PlayerManagerInstance.Player.TakeDamage(punchDamage + Muscle);

                // パンチエフェクトを生成
                if (punchEffectPrefab != null)
                {
                    GameObject ve = Instantiate(punchEffectPrefab);

                    ve.transform.position = PlayerManagerInstance.Player.transform.position;
                    ve.transform.Rotate(Vector3.forward, -90);
                }

                currentActionPattern = ActionPattern.Idle;
                return true;
            }
            return false;
        }

        /// <summary>
        /// 防御魔法
        /// </summary>
        /// <returns>行動完了したか？</returns>
        private bool Defense()
        {
            // アニメーション起動
            if (animator != null && !inAction)
            {
                animator.SetTrigger("Defense");
                inAction = true;
            }
            animationCurrentTime += Time.deltaTime;
            if (animationCurrentTime >= defenseTime)
            {
                Debug.Log("防御魔法を発動");
                animationCurrentTime = 0;
                inAction = false;

                // 全ての敵キャラ（ゴーレムにとっては味方）にShieldを付与する
                foreach(var enemy in EnemyManagerInstance.Enemies)
                {
                    // Shieldを付与
                    enemy.AddBlock(defenceShieldNum);

                    if (defenseEffectPrefab != null)
                    {
                        var go = Instantiate(defenseEffectPrefab);
                        go.transform.position = enemy.transform.position;
                    }   
                }

                if (defenseSE_Event != null) AudioControllerInstance.FireWwiseEvent(defenseSE_Event);

                currentActionPattern = ActionPattern.Idle;
                return true;
            }
            return false;
        }
    }
}
