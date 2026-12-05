namespace BattleComponent.BattleState
{
    /// <summary>
    /// バトルループ中の状態定義クラス（Stateパターン）
    /// </summary>
    public interface IBattlePhase
    {
        /// <summary>
        /// 状態の更新
        /// </summary>
        /// <returns>次の状態</returns>
        IBattlePhase UpdatePhase();
    }
}
