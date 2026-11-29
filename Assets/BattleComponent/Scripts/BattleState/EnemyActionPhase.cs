using CreaturesComponent;
using System;

namespace BattleComponent.BattleState
{
    /// <summary>
    /// エネミー行動フェーズの状態定義
    /// </summary>
    public class EnemyActionPhase : IBattlePhase
    {
        /// <summary>
        /// エネミーマネージャー
        /// </summary>
        private EnemyManager enemyManager;

        /// <summary>
        /// プレイヤーマネージャー
        /// </summary>
        private PlayerManager playerManager;

        /// <summary>
        /// プレイヤーバフリフレッシュフェーズの状態定義（遷移先）
        /// </summary>
        private PlayerBuffRefreshPhase playerBuffRefreshPhase;

        /// <summary>
        /// バトル終了フェーズの状態定義（遷移先）
        /// </summary>
        private EndBattlePhase endBattlePhase;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="enemyManager">エネミーマネージャー</param>
        /// <param name="playerManager">プレイヤーマネージャー</param>
        public EnemyActionPhase(
            EnemyManager enemyManager,
            PlayerManager playerManager)
        {
            this.enemyManager = enemyManager;
            this.playerManager = playerManager;
        }

        /// <summary>
        /// 遷移する状態定義の設定
        /// </summary>
        /// <param name="playerBuffRefreshPhase">プレイヤーバフリフレッシュフェーズの状態定義</param>
        /// <param name="endBattlePhase">バトル終了フェーズの状態定義</param>
        public void SetTransitionPhase(
            PlayerBuffRefreshPhase playerBuffRefreshPhase,
            EndBattlePhase endBattlePhase)
        {
            this.playerBuffRefreshPhase = playerBuffRefreshPhase;
            this.endBattlePhase = endBattlePhase;
        }

        /// <summary>
        /// 状態の更新
        /// </summary>
        /// <returns>次の状態</returns>
        public IBattlePhase UpdatePhase()
        {
            // 死亡済みのエネミーを削除する
            enemyManager.RemoveDeadEnemies();

            // プレイヤーが死亡するか、エネミーが全滅していたらEndBattleフェーズに移行
            if (playerManager.IsPlayerDead() || enemyManager.IsEnemiesWipeout())
            {
                // バトル終了フェーズへ
                if (endBattlePhase == null) throw new InvalidOperationException($"{nameof(endBattlePhase)}がnullです。次のフェーズへ遷移できません。");
                return endBattlePhase;
            }
            // エネミーの行動処理
            else if (enemyManager.EnemyAction())
            {
                // プレイヤーバフリフレッシュフェーズへ
                if (playerBuffRefreshPhase == null) throw new InvalidOperationException($"{nameof(playerBuffRefreshPhase)}がnullです。次のフェーズへ遷移できません。");
                return playerBuffRefreshPhase;
            }

            return this;
        }
    }
}
