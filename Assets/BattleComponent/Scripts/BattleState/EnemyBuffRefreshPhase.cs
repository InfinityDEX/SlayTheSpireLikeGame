using CreaturesComponent;
using System;

namespace BattleComponent.BattleState
{
    /// <summary>
    /// エネミーバフリフレッシュフェーズの状態定義
    /// </summary>
    public class EnemyBuffRefreshPhase : IBattlePhase
    {
        /// <summary>
        /// エネミーマネージャー
        /// </summary>
        private EnemyManager enemyManager;

        /// <summary>
        /// エネミー行動フェーズの状態定義（遷移先）
        /// </summary>
        private EnemyActionPhase enemyActionPhase;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="enemyManager">エネミーマネージャー</param>
        public EnemyBuffRefreshPhase(EnemyManager enemyManager)
        {
            this.enemyManager = enemyManager;
        }

        /// <summary>
        /// 遷移する状態定義の設定
        /// </summary>
        /// <param name="enemyActionPhase">エネミー行動フェーズの状態定義</param>
        public void SetTransitionPhase(EnemyActionPhase enemyActionPhase)
        {
            this.enemyActionPhase = enemyActionPhase;
        }

        /// <summary>
        /// 状態の更新
        /// </summary>
        /// <returns>次の状態</returns>
        public IBattlePhase UpdatePhase()
        {
            enemyManager.Enemies.ForEach(e => e.ResetBlock());

            // エネミー行動フェーズへ
            if (enemyActionPhase == null) throw new InvalidOperationException($"{nameof(enemyActionPhase)}がnullです。次のフェーズへ遷移できません。");
            return enemyActionPhase;
        }
    }
}
