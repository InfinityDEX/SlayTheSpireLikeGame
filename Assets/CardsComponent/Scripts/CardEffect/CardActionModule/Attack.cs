using CardEffect.Expressions;
using CreaturesComponent;
using System.Collections.Generic;

namespace CardEffect.CardActionModules
{
    /// <summary>
    /// 攻撃モジュール
    ///
    /// 一つのターゲッを対象とした攻撃効果を定義する
    /// </summary>
    public class Attack : CardActionComponent
    {
        /// <summary>
        /// プレイヤーマネージャー
        /// </summary>
        private PlayerManager playerManager;

        public Attack(PlayerManager playerManager)
        {
            this.playerManager = playerManager;
        }

        /// <summary>
        /// 自己複製コンポーネント
        /// </summary>
        /// <returns>複製したコンポーネント</returns>
        public override CardActionComponent Spawn()
        {
            return new Attack(playerManager);
        }

        /// <summary>
        /// カードの実行
        /// </summary>
        /// <param name="targets">攻撃対象</param>
        /// <returns>null</returns>
        public override ValueExpressionComponent Execute(IReadOnlyList<Creature> targets)
        {
            float damageVal = 0;
            if (Args[0].IsT0)
            {
                var preVal = Args[0].AsT0.Execute(null).EvaluateToValue();
                if (preVal.IsT1)
                {
                    // string型は非対応
                    throw new System.InvalidOperationException("Attackモジュールに再帰的な計算を実施すると最終的にstring型が出力されるArgsが渡されました。");
                }
                else if (preVal.IsT0)
                {
                    damageVal = preVal.AsT0;
                }
            }
            else if (Args[0].IsT1)
            {
                var preVal = Args[0].AsT1.EvaluateToValue();
                if (preVal.IsT1)
                {
                    // string型は非対応
                    throw new System.InvalidOperationException("Attackモジュールに再帰的な計算を実施すると最終的にstring型が出力されるArgsが渡されました。");
                }
                else if (preVal.IsT0)
                {
                    damageVal = preVal.AsT0;
                }
            }

            // 対象にダメージを与える
            foreach (var target in targets)
            {
                target.TakeDamage((int)damageVal + playerManager.Player.Muscle);
            }

            return null;
        }
    }
}