using System.Collections.Generic;
using UnityEngine;
using VContainer;
using AudioComponent;
using VisualEffectsComponent;
using SaveDataComponent;
using System.Linq;

namespace CreaturesComponent
{
    /// <summary>
    /// エネミーマネージャ
    /// 
    /// 現在のバトルに参加している全てのエネミーを管理する
    /// </summary>
    public class EnemyManager : MonoBehaviour
    {
        [field:SerializeField, Header("現在のバトルに参加しているエネミーリスト")]
        public List<Enemy> Enemies { get; private set; } = new List<Enemy>();

        /// <summary>
        /// 行動中のエネミーのインデックス
        /// </summary>
        private int currentActionEnemy = 0;

        /// <summary>
        /// 行動するエネミーのリスト
        /// 
        /// エネミーが途中で死亡してしまうとEnemiesの内容が変わってインデックスの指すエネミーが
        /// ずれてしまうので、行動処理中はこの変数にEnemiesの内容をコピーして使う
        /// </summary>
        private List<Enemy> actionEnemies = null;

        /// <summary>
        /// オーディオコントローラー
        /// </summary>
        private AudioController audioController;

        /// <summary>
        /// ダメージポップアップジェネレーター
        /// </summary>
        private DamagePopupGenerator damagePopupGenerator;

        /// <summary>
        /// プレイヤーマネージャー
        /// </summary>
        private PlayerManager playerManager;

        /// <summary>
        /// セーブデータホルダー
        /// </summary>
        private SaveDataHolder saveDataHolder;

        /// <summary>
        /// ビジュアルエフェクトライブラリ
        /// </summary>
        private VisualEffectLibrary visualEffectLibrary;

        /// <summary>
        /// 依存性注入
        /// </summary>
        /// <param name="audioController">オーディオコントローラー</param>
        /// <param name="damagePopupGenerator">ダメージポップアップジェネレーター</param>
        /// <param name="playerManager">プレイヤーマネージャー</param>
        /// <param name="saveDataHolder">セーブデータホルダー</param>
        /// <param name="visualEffectLibrary">ビジュアルエフェクトライブラリ</param>
        [Inject]
        public void Init(
            AudioController audioController,
            DamagePopupGenerator damagePopupGenerator,
            PlayerManager playerManager,
            SaveDataHolder saveDataHolder,
            VisualEffectLibrary visualEffectLibrary)
        {
            this.audioController = audioController;
            this.damagePopupGenerator = damagePopupGenerator;
            this.playerManager = playerManager;
            this.saveDataHolder = saveDataHolder;
            this.visualEffectLibrary = visualEffectLibrary;
        }

        /// <summary>
        /// エネミーの追加
        /// </summary>
        /// <param name="enemyCombinationData">エネミーコンビネーションデータ（バトルに参加させる全エネミーの情報）</param>
        public void SetEnemy(EnemyCombinationData enemyCombinationData)
        {
            foreach (var enemyData in enemyCombinationData.enemyCombinations)
            {
                var enemy = Instantiate(enemyData.enemyPrefab, this.transform);
                enemy.Init(audioController, damagePopupGenerator, playerManager, this, visualEffectLibrary);
                enemy.transform.position = enemyData.spawnPosition;
                Enemies.Add(enemy);
            }
        }
        
        /// <summary>
        /// 死亡済みのエネミーを削除
        /// </summary>
        public void RemoveDeadEnemies()
        {
            // 死亡済みの（nullになっている）エネミー要素をリストから削除する
            Enemies.RemoveAll(enemy => enemy == null);

            // 体力が0ならクリーチャを破壊する
            var nextEnemies = Enemies.ToList(); // 死亡チェック処理後のエネミーリスト。複製したリストなのでリストの編集可能。
            
            foreach (var enemy in Enemies)
            {
                if (enemy.Hp <= 0)
                {
                    // 所持金追加
                    if (enemy.CreatureData is EnemyData enemyData)
                    {
                        saveDataHolder.AddMoney(enemyData.gold);
                    }
                    Destroy(enemy.gameObject);

                    nextEnemies.Remove(enemy); // 死亡チェック処理後のエネミーリストから破壊予定のエネミーをリムーブする
                }
            }

            // エネミーリストを差し替える
            Enemies = nextEnemies;
        }

        /// <summary>
        /// エネミーが全滅したか確認
        /// </summary>
        /// <returns>trueなら全滅</returns>
        public bool IsEnemiesWipeout()
        {
            return Enemies.Count == 0;
        }

        /// <summary>
        /// エネミーの行動処理
        /// </summary>
        /// <returns>エネミーの行動がすべて終わったらtrue</returns>
        public bool EnemyAction()
        {
            if (actionEnemies == null)
            {
                // エネミーリストをコピー
                actionEnemies = Enemies.ToList();

                // 一応インデックスも0に初期化する
                currentActionEnemy = 0;
            }

            // エネミーの行動処理
            //
            // エネミーの行動が終わったか、エネミーが死亡していたら次のエネミーに行動を移す
            // この流れを繰り返して全てのエネミーの行動処理が終わったらtrueを返す
            if (actionEnemies[currentActionEnemy].Hp <= 0 || actionEnemies[currentActionEnemy].Action())
            {
                currentActionEnemy++;
                if (actionEnemies.Count <= currentActionEnemy)
                {
                    currentActionEnemy = 0;
                    actionEnemies = null;
                    return true;
                }
            }
            return false;
        }
    }
}
