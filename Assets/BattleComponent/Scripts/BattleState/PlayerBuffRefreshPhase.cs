using CreaturesComponent;
using System;

namespace BattleComponent.BattleState
{
    /// <summary>
    /// プレイヤーバフリフレッシュフェーズの状態定義
    /// </summary>
    public class PlayerBuffRefreshPhase : IBattlePhase
    {
        /// <summary>
        /// プレイヤーマネージャー
        /// </summary>
        private PlayerManager playerManager;

        /// <summary>
        /// エナジーマネージャー
        /// </summary>
        private EnergyManager energyManager;

        /// <summary>
        /// エネミーマネージャー
        /// </summary>
        private EnemyManager enemyManager;

        /// <summary>
        /// ドローフェーズの状態定義（遷移先）
        /// </summary>
        private DrawPhase drawPhase;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="playerManager">プレイヤーマネージャー</param>
        /// <param name="energyManager">エナジーマネージャー</param>
        /// <param name="enemyManager">エネミーマネージャー</param>
        public PlayerBuffRefreshPhase(
            PlayerManager playerManager,
            EnergyManager energyManager,
            EnemyManager enemyManager)
        {
            this.playerManager = playerManager;
            this.energyManager = energyManager;
            this.enemyManager = enemyManager;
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
            // バフや状態異常のリフレッシュ処理
            playerManager.RefreshBuff();

            energyManager.RefreshEnergy();

            // エネミーの次の行動を示す
            enemyManager.Enemies.ForEach(e => e.RefreshActionBadge());


            // ドローフェーズへ
            if (drawPhase == null) throw new InvalidOperationException($"{nameof(drawPhase)}がnullです。次のフェーズへ遷移できません。");
            return drawPhase;
        }
    }
}
