using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using AudioComponent;
using VisualEffectsComponent;

namespace CreaturesComponent
{
    /// <summary>
    /// クリーチャクラス
    ///
    /// 全ての生物（プレイヤーキャラ・エネミー含む）のベースとなるクラス
    /// </summary>
    public class Creature : MonoBehaviour
    {
        [SerializeField, Header("クリーチャデータ")]
        public CreatureData CreatureData;

        [field:SerializeField, Header("クリーチャ画像表示オブジェクト")]
        public Image CreatureSprite { get; private set;}

        [SerializeField, Header("HPバー スライダー")]
        private Slider healthSlider;

        [SerializeField, Header("HPバー テキスト")]
        private TextMeshProUGUI healthText;

        [field:SerializeField, Header("体力値")]
        public int Hp { get; private set;} = 0;
        /// <summary>
        /// 最大体力
        /// </summary>
        public int MaxHealth { get {return CreatureData.maxHealth;} }

        [field:SerializeField, Header("ブロック数")]
        public int Block { get; private set; } = 0;

        [field:SerializeField, Header("筋力値")]
        public int Muscle { get; private set; } = 0;

        [field:SerializeField, Header("脆弱値")]
        public int Weakened { get; private set; } = 0;

        [field:SerializeField, Header("ダメージバッジ生成位置")]
        private Transform damageBadgeGeneratePoint;

        [field:SerializeField, Header("バッジマネージャー")]
        public IconBadgeManager BadgeManager { get; private set; }
        
        ///////////////////////////////////////////////////////////
        // エフェクトバッジID
        ///////////////////////////////////////////////////////////
        /// <summary>
        /// ブロックアイコン
        /// </summary>
        private const int blockActionIconId = 0;

        /// <summary>
        /// 筋力強化アイコン
        /// </summary>
        private const int muscleActionIconId = 1;

        /// <summary>
        /// 弱体化アイコン
        /// </summary>
        private const int weakenedActionIconId = 6;
        ///////////////////////////////////////////////////////////

        /// <summary>
        /// オーディオコントローラー
        /// </summary>
        protected AudioController AudioControllerInstance { get; private set; }

        /// <summary>
        /// ダメージポップアップジェネレーター
        /// </summary>
        protected DamagePopupGenerator DamagePopupGeneratorInstance { get; private set; }

        /// <summary>
        /// プレイヤーマネージャー
        /// </summary>
        protected PlayerManager PlayerManagerInstance { get; private set; }

        /// <summary>
        /// エネミーマネージャー
        /// </summary>
        protected EnemyManager EnemyManagerInstance { get; private set; }

        /// <summary>
        /// 初期化処理
        /// </summary>
        /// <param name="audioController">オーディオコントローラー</param>
        /// <param name="damagePopupGenerator">ダメージポップアップジェネレーター</param>
        /// <param name="playerManager">プレイヤーマネージャー</param>
        /// <param name="enemyManager">エネミーマネージャー</param>
        public void Init(
            AudioController audioController,
            DamagePopupGenerator damagePopupGenerator,
            PlayerManager playerManager,
            EnemyManager enemyManager)
        {
            this.AudioControllerInstance = audioController;
            this.DamagePopupGeneratorInstance = damagePopupGenerator;
            this.PlayerManagerInstance = playerManager;
            this.EnemyManagerInstance = enemyManager;
        }

        /// <summary>
        /// ブロック値バッジ（エフェクト）
        /// </summary>
        private IconBadge blockBadge;

        /// <summary>
        /// 筋力値バッジ（エフェクト）
        /// </summary>
        private IconBadge muscleBadge;

        /// <summary>
        /// 脆弱値バッジ（エフェクト）
        /// </summary>
        private IconBadge weakenedBadge;

        /// <summary>
        /// Startメソッドが終了したかどうか
        /// </summary>
        private bool endStartFunc = false;

        /// <summary>
        /// 被ダメージ処理ハンドラ（デリゲート）
        /// </summary>
        /// <param name="damage">受けたダメージ値</param>
        /// <param name="hp">現在の体力</param>
        public delegate void TakeDamageEventHandler(int damage, int hp);
        /// <summary>
        /// 被ダメージのイベント処理
        /// </summary>
        private event TakeDamageEventHandler TakeDamageEvents;

        private void Start()
        {
            Hp = CreatureData.maxHealth;
            healthSlider.value = healthSlider.maxValue = CreatureData.maxHealth;
            UpdateHealthText();
            CreatureSprite.sprite = CreatureData.creatureSprite;
            CreatureSprite.color = new Color(1, 1, 1, 1);
            endStartFunc = true;
        }

        private void Update()
        {
            // ブロック値の更新処理
            if(Block == 0)
            {
                if(blockBadge != null)
                {
                    blockBadge.gameObject.SetActive(false);
                }
            }
            else
            {
                if(blockBadge == null)
                {
                    blockBadge = BadgeManager.GenerateEffectBadge(blockActionIconId);
                }
                blockBadge.gameObject.SetActive(true);
                blockBadge.effectCount = Block;
            }

            // 筋力値の更新
            if(Muscle == 0)
            {
                if(muscleBadge != null)
                {
                    muscleBadge.gameObject.SetActive(false);
                }
            }
            else
            {
                if(muscleBadge == null)
                {
                    muscleBadge = BadgeManager.GenerateEffectBadge(muscleActionIconId);
                }
                muscleBadge.gameObject.SetActive(true);
                muscleBadge.effectCount = Muscle;
            }

            // 脆弱値の更新
            if(Weakened == 0)
            {
                if(weakenedBadge != null)
                {
                    weakenedBadge.gameObject.SetActive(false);
                }
            }
            else
            {
                if(weakenedBadge == null)
                {
                    weakenedBadge = BadgeManager.GenerateEffectBadge(weakenedActionIconId);
                }
                weakenedBadge.gameObject.SetActive(true);
                weakenedBadge.effectCount = Weakened;
            }
        }

        /// <summary>
        /// このオブジェクトのStartメソッドの処理が完了しているか？
        /// </summary>
        /// <returns>trueなら完了している</returns>
        public bool IsEndStartFunc()
        {
            return endStartFunc;
        }

        /// <summary>
        /// ブロックを追加
        /// </summary>
        /// <param name="block">追加するブロック値</param>
        public void AddBlock(int block)
        {
            Block += Math.Max(block - Weakened, 0);
        }

        /// <summary>
        /// 筋力を追加
        /// </summary>
        /// <param name="muscle">追加する筋力値</param>
        public void AddMuscle(int muscle)
        {
            Muscle += muscle;
        }

        /// <summary>
        /// 脆弱を追加
        /// </summary>
        /// <param name="weakened">追加する脆弱値</param>
        public void AddWeakened(int weakened)
        {
            Weakened += weakened;
        }

        /// <summary>
        /// ブロック値のリセット
        /// </summary>
        public void ResetBlock()
        {
            Block = 0;
        }

        /// <summary>
        /// 被ダメージ処理イベントハンドラの登録
        /// </summary>
        /// <param name="e">このクリーチャがダメージを受けたときに実行するイベントハンドラ</param>
        public void RegisterTakeDamageEvent(TakeDamageEventHandler e)
        {
            TakeDamageEvents += e;
        }

        /// <summary>
        /// 被ダメージ処理イベントハンドラの
        /// </summary>
        /// <param name="e">削除したいイベントハンドラ</param>
        public void UnregisterTakeDamageEvent(TakeDamageEventHandler e)
        {
            TakeDamageEvents -= e;
        }

        /// <summary>
        /// 現在の体力値を指定した値にする
        /// </summary>
        /// <param name="currentHealth">設定したい現在の体力値</param>
        public void SetHealth(int currentHealth)
        {
            Hp = Mathf.Max(Mathf.Min(currentHealth, MaxHealth), 0);
            healthSlider.value = Hp;
            UpdateHealthText();
        }

        /// <summary>
        /// ダメージ処理
        /// </summary>
        /// <param name="damage">受けるダメージ値</param>
        public void TakeDamage(int damage)
        {
            int diff = damage;
            // まずブロックからダメージを受ける
            if(Block > 0)
            {
                Block -= damage;
                diff = -Block;
                Block = Mathf.Max(Block, 0);
            }

            // 余剰ダメージ
            if(diff > 0)
            {
                Hp = Mathf.Max(Hp - diff, 0);
            }
            healthSlider.value = Hp;
            UpdateHealthText();
            if(diff > 0 && damageBadgeGeneratePoint != null)
            {
                DamagePopupGeneratorInstance.GenerateDamagePopup(damageBadgeGeneratePoint.position, diff);
            }
            TakeDamageEvents?.Invoke(damage, Hp);
        }

        /// <summary>
        /// 体力値表示UIの更新
        /// </summary>
        private void UpdateHealthText()
        {
            healthText.text = $"{Hp}/{healthSlider.maxValue}";
            Debug.Log("体力を更新");
        }
    }
}
