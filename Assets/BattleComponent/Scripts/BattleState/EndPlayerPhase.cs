using CardsComponent;
using System;

namespace BattleComponent.BattleState
{
    /// <summary>
    /// エンドプレイヤーフェーズの状態定義
    /// </summary>
    public class EndPlayerPhase : IBattlePhase
    {
        /// <summary>
        /// デッキマネージャー
        /// </summary>
        private DeckManager deckManager;

        /// <summary>
        /// エネミーバフリフレッシュフェーズの状態定義（遷移先）
        /// </summary>
        private EnemyBuffRefreshPhase enemyBuffRefreshPhase;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="deckManager">デッキマネージャ</param>
        public EndPlayerPhase(DeckManager deckManager)
        {
            this.deckManager = deckManager;
        }

        /// <summary>
        /// 遷移する状態定義の設定
        /// </summary>
        /// <param name="enemyBuffRefreshPhase">エネミーバフリフレッシュフェーズの状態定義</param>
        public void SetTransitionPhase(EnemyBuffRefreshPhase enemyBuffRefreshPhase)
        {
            this.enemyBuffRefreshPhase = enemyBuffRefreshPhase;
        }

        /// <summary>
        /// 状態の更新
        /// </summary>
        /// <returns>次の状態</returns>
        public IBattlePhase UpdatePhase()
        {
            // 手札全捨て処理関数
            deckManager.DiscardHandCardAll();
            
            // エネミーバフリフレッシュフェーズへ
            if (enemyBuffRefreshPhase == null) throw new InvalidOperationException($"{nameof(enemyBuffRefreshPhase)}がnullです。次のフェーズへ遷移できません。");
            return enemyBuffRefreshPhase;
        }
    }
}
