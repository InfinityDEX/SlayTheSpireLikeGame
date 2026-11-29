using System;
using TMPro;
using UnityEngine;

namespace BattleComponent
{
    /// <summary>
    /// エナジー管理クラス
    /// 
    /// カードをプレイする際に支払うエナジーを管理するクラス
    /// </summary>
    public class EnergyManager : MonoBehaviour
    {
        [Header("コスト値表示GUI")]
        [SerializeField]
        private TextMeshProUGUI energyPointGUI;

        [Header("エナジー最大値")]
        [SerializeField]
        private int maxEnergy = 3;

        [Header("エナジー残量")]
        [SerializeField]
        private int currentEnergyInspector;
        public int currentEnergy{ get; private set;}

        private void Update()
        {
            currentEnergyInspector = currentEnergy;
            if(energyPointGUI != null)
                energyPointGUI.text = $"{currentEnergy}/{maxEnergy}";
        }

        /// <summary>
        /// エナジーの全回復処理
        /// </summary>
        public void RefreshEnergy()
        {
            currentEnergy = maxEnergy;
        }

        /// <summary>
        /// エナジー消費処理
        /// </summary>
        /// <param name="cost">支払いたいエナジー量</param>
        public void UseEnergy(int cost)
        {
            if (cost < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cost), $"消費したいエナジー量として[{cost}]が指定されました。負の数は使用できません。");
            }

            if (CanAfford(cost))
            {
                currentEnergy -= cost;
            }
            else
            {
                throw new InvalidOperationException($"エナジーを[{cost}]消費しようとしました。現在のエナジー量は[{currentEnergy}]でした。");
            }
        }

        /// <summary>
        /// エナジー消費可能か確認
        /// </summary>
        /// <param name="cost">使いたいエナジー</param>
        /// <returns>エナジー消費可能か？</returns>
        public bool CanAfford(int cost)
        {
            if (cost < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cost), $"消費できるか確認したいエナジー量として[{cost}]が指定されました。負の数は使用できません。");
            }

            return cost <= currentEnergy; // costが現在のエナジー量以下ならtrue
        }

        /// <summary>
        /// エナジー回復処理
        /// </summary>
        /// <param name="energy">回復するエナジー量</param>
        public void RecoveryEnergy(int energy)
        {
            currentEnergy += energy;
        }

        /// <summary>
        /// エナジーの最大値を設定する
        /// </summary>
        /// <param name="max">設定したいエナジー最大値</param>
        public void SetMaxEnergyPoint(int max)
        {
            maxEnergy = max;
        }
    }
}
