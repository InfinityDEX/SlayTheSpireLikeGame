using CreaturesComponent;
using System;
using UnityEngine.UI;

namespace BattleComponent.BattleState
{
    /// <summary>
    /// プレイヤーフェーズの状態定義
    /// </summary>
    public class PlayerPhase : IBattlePhase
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
        /// ターン終了ボタン
        /// </summary>
        private Button turnEndButton;

        /// <summary>
        /// ターンエンドボタンを押したか？
        /// </summary>
        private bool isPushedTurnEndButton = false;

        /// <summary>
        /// エンドプレイヤーフェーズの状態定義（遷移先）
        /// </summary>
        private EndPlayerPhase endPlayerPhase;
        
        /// <summary>
        /// エンドバトルフェーズの状態定義（遷移先）
        /// </summary>
        private EndBattlePhase endBattlePhase;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="enemyManager">エネミーマネージャー</param>
        /// <param name="playerManager">プレイヤーマネージャー</param>
        /// <param name="turnEndButton">ターンエンドボタン</param>
        public PlayerPhase(
            EnemyManager enemyManager,
            PlayerManager playerManager,
            Button turnEndButton)
        {
            this.enemyManager = enemyManager;
            this.playerManager = playerManager;
            this.turnEndButton = turnEndButton;

            this.turnEndButton.onClick.AddListener(() => isPushedTurnEndButton = true);
        }

        /// <summary>
        /// 遷移する状態定義の設定
        /// </summary>
        /// <param name="endPlayerPhase">エンドプレイヤーフェーズの状態定義</param>
        /// <param name="endBattlePhase">エンドバトルフェーズの状態定義</param>
        public void SetTransitionPhase(
            EndPlayerPhase endPlayerPhase,
            EndBattlePhase endBattlePhase)
        {
            this.endPlayerPhase = endPlayerPhase;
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
                if (endBattlePhase == null) throw new InvalidOperationException($"{nameof(endBattlePhase)}がnullです。次のフェーズへ遷移できません。");
                return endBattlePhase;
            }

            // ターンエンドボタンを押していたらEndPlayerフェーズに移行
            if (isPushedTurnEndButton)
            {
                isPushedTurnEndButton = false;
    
                // ボタンを無効にする
                turnEndButton.interactable = false;
                
                if (endPlayerPhase == null) throw new InvalidOperationException($"{nameof(endPlayerPhase)}がnullです。次のフェーズへ遷移できません。");
                return endPlayerPhase;
            }

            return this;
        }
    }
}
