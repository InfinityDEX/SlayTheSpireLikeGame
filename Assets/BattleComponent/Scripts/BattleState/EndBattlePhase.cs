using CreaturesComponent;
using DungeonMapComponent;

namespace BattleComponent.BattleState
{
    /// <summary>
    /// バトル終了フェーズの状態定義
    /// </summary>
    public class EndBattlePhase : IBattlePhase
    {
        /// <summary>
        /// プレイヤーマネージャー
        /// </summary>
        private PlayerManager playerManager;

        /// <summary>
        /// エネミーマネージャー
        /// </summary>
        private EnemyManager enemyManager;

        /// <summary>
        /// バトルリザルトハンドラー
        /// </summary>
        private IBattleResultHandler battleResultHandler;

        /// <summary>
        /// 一時的なマップデータ
        /// </summary>
        private TemporaryMapData temporaryMapData;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="playerManager">プレイヤーマネージャー</param>
        /// <param name="enemyManager">エネミーマネージャー</param>
        /// <param name="battleResultHandler">バトルリザルトハンドラー</param>
        /// <param name="temporaryMapData">一時的なマップデータ</param>
        public EndBattlePhase(
            PlayerManager playerManager,
            EnemyManager enemyManager,
            IBattleResultHandler battleResultHandler,
            TemporaryMapData temporaryMapData)
        {
            this.playerManager = playerManager;
            this.enemyManager = enemyManager;
            this.battleResultHandler = battleResultHandler;
            this.temporaryMapData = temporaryMapData;
        }

        /// <summary>
        /// 状態の更新
        /// </summary>
        /// <returns>次の状態</returns>
        public IBattlePhase UpdatePhase()
        {
            // バトル終了処理
            EndBattleFactor result = EndBattleFactor.ERROR;
            bool playerDead = playerManager.IsPlayerDead();
            bool enemiesWipeout = enemyManager.IsEnemiesWipeout();
            if (enemiesWipeout && !playerDead)
            {
                if (temporaryMapData.CurrentFloorIsFinal)
                {
                    result = EndBattleFactor.GameClear;
                }
                else
                {
                    result = EndBattleFactor.PlayerWin;
                }
            }
            else if (playerDead)
            {
                result = EndBattleFactor.PlayerLoss;
            }

            // バトルリザルト処理を呼び出す
            battleResultHandler.EndBattle(result);

            // どこにも遷移しない
            return null;
        }
    }
}
