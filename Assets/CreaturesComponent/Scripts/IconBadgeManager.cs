using System.Collections.Generic;
using UnityEngine;

namespace CreaturesComponent
{
    /// <summary>
    /// アイコンバッジ管理クラス
    /// </summary>
    public class IconBadgeManager : MonoBehaviour
    {
        [field:SerializeField, Header("行動アイコンバッジを配置するオブジェクト")]
        private GameObject actionBadgeGroup;

        [field:SerializeField, Header("効果アイコンバッジを配置するオブジェクト")]
        private GameObject effectBadgeGroup;

        [field:SerializeField, Header("アイコンバッジのプレハブ")]
        private IconBadge badgePrefab;
        
        [Space]
        [Space]
        [Header("■効果アイコン画像")]
        [field:SerializeField, Header("ブロックアイコン画像")]
        private Sprite blockSprite;

        [field:SerializeField, Header("筋力アイコン画像")]
        private Sprite muscleSprite;

        [field:SerializeField, Header("脆弱アイコン画像")]
        private Sprite weakenedSprite;

        /// <summary>
        /// 行動アイコンバッジ
        /// </summary>
        private List<IconBadge> actionBadges;

        /// <summary>
        /// 効果アイコンバッジ
        /// </summary>
        private List<IconBadge> effectBadges;

        public void Awake()
        {
            actionBadges = new List<IconBadge>();
            effectBadges = new List<IconBadge>();
        }

        /// <summary>
        /// 新しい行動バッジを追加。
        /// </summary>
        /// <param name="iconSprite">バッジ画像</param>
        /// <returns>生成した行動バッジオブジェクト本体</returns>
        public IconBadge GenerateActionBadge(Sprite iconSprite)
        {
            var badge = GenerateBadge(iconSprite, actionBadgeGroup.transform);
            actionBadges.Add(badge);
            return badge;
        }

        /// <summary>
        /// 新しいブロック効果バッジを追加。
        /// </summary>
        /// <returns>生成したブロック効果バッジオブジェクト本体</returns>
        public IconBadge GenerateBlockEffectBadge()
        {
            return GenerateEffectBadge(blockSprite);
        }

        /// <summary>
        /// 新しい筋力効果バッジを追加。
        /// </summary>
        /// <returns>生成した筋力効果バッジオブジェクト本体</returns>
        public IconBadge GenerateMuscleEffectBadge()
        {
            return GenerateEffectBadge(muscleSprite);
        }

        /// <summary>
        /// 新しい脆弱効果バッジを追加。
        /// </summary>
        /// <returns>生成した脆弱効果バッジオブジェクト本体</returns>
        public IconBadge GenerateWeakenedEffectBadge()
        {
            return GenerateEffectBadge(weakenedSprite);
        }

        /// <summary>
        /// 新しい効果バッジを追加。
        /// </summary>
        /// <param name="iconSprite">バッジ画像</param>
        /// <returns>生成した効果バッジオブジェクト本体</returns>
        private IconBadge GenerateEffectBadge(Sprite iconSprite)
        {
            var badge = GenerateBadge(iconSprite, effectBadgeGroup.transform);
            effectBadges.Add(badge);
            return badge;
        }

        /// <summary>
        /// 新しいバッジを追加
        /// </summary>
        /// <param name="iconSprite">バッジ画像</param>
        /// <param name="parent">生成したバッジの親オブジェクト</param>
        /// <returns>生成したバッジ本体</returns>
        private IconBadge GenerateBadge(Sprite iconSprite, Transform parent)
        {
            // バッジ画像が設定されていなかったら
            if (iconSprite == null)
            {
                Debug.LogWarning($"[{name}]のバッジ画像が設定されていません。");
                // 何も生成せずに終了
                return null;
            }

            IconBadge effectBadge = Instantiate(badgePrefab, parent);
            // Spriteを渡してセット
            effectBadge.SetIconSprite(iconSprite);
            return effectBadge;
        }

        /// <summary>
        /// 行動バッジを全て削除
        /// </summary>
        public void ResetActionBadges()
        {
            ResetBadges(actionBadges);
        }

        /// <summary>
        /// 効果バッジを全て削除
        /// </summary>
        public void ResetEffectBadges()
        {
            ResetBadges(effectBadges);
        }

        /// <summary>
        /// 渡したリストにある全てのバッジを削除
        /// </summary>
        /// <param name="badges">アイコンバッジ</param>
        private void ResetBadges(List<IconBadge> badges)
        {
            badges.ForEach(e => {
                if(e != null)
                    Destroy(e.gameObject);
            });
        }
    }
}
