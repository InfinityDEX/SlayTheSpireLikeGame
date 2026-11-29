using CardEffect.Expressions;
using CreaturesComponent;
using System.Collections.Generic;

namespace CardEffect.CardActionModules
{
    /// <summary>
    /// 脆弱追加クラス
    ///
    /// 一つのターゲットを対象とした脆弱追加効果を定義する
    /// </summary>
    public class AddWeakened : CardActionComponent
    {
        /// <summary>
        /// 自己複製コンポーネント
        /// </summary>
        /// <returns>複製したコンポーネント</returns>
        public override CardActionComponent Spawn()
        {
            return new AddWeakened();
        }

        /// <summary>
        /// カードの実行
        /// </summary>
        /// <param name="targets">バフ対象</param>
        /// <returns>null</returns>
        public override ValueExpressionComponent Execute(IReadOnlyList<Creature> targets)
        {
            // 型チェック
            if (!(Args.Count == 1 && Args[0].IsT1 == true && Args[0].AsT1 is Number))
            {
                throw new System.InvalidCastException("Args[0] is not of type Number.");
            }

            // 対象に弱体追加
            foreach (var target in targets)
            {
                target.AddWeakened((int)((Number)Args[0].AsT1).Evaluate().AsT0);
            }
            return null;
        }
    }
}