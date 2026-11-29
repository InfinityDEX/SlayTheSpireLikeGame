using UnityEngine;
using VContainer;
using AudioComponent;
using VisualEffectsComponent;

namespace CreaturesComponent
{
    /// <summary>
    /// プレイヤーマネージャー
    /// </summary>
    public class PlayerManager
    {
        [field: SerializeField, Header("プレイヤー")]
        public Creature Player { get; private set; }

        /// <summary>
        /// オーディオコントローラー
        /// </summary>
        [Inject]
        private AudioController audioController;

        /// <summary>
        /// ダメージポップアップジェネレーター
        /// </summary>
        [Inject]
        private DamagePopupGenerator damagePopupGenerator;

        /// <summary>
        /// ビジュアルエフェクトライブラリ
        /// </summary>
        [Inject]
        private VisualEffectLibrary visualEffectLibrary;

        /// <summary>
        /// プレイヤーの登録
        /// </summary>
        /// <param name="player">プレイヤー本体</param>
        public void SetPlayer(Creature player)
        {
            Player = player;
            // プレイヤーの初期化
            // プレイヤーはカードを通して盤面に干渉する為、プレイヤーマネージャー及びエネミーマネージャーはnullとする。
            // (むしろDIで循環参照となってしまうのでこう記載せざるを得ない)
            Player.Init(audioController, damagePopupGenerator, null, null, visualEffectLibrary);
        }

        /// <summary>
        /// プレイヤー死亡判定
        /// </summary>
        /// <returns>trueならプレイヤー死亡</returns>
        public bool IsPlayerDead()
        {
            return Player.Hp <= 0;
        }
    
        /// <summary>
        /// プレイヤーのバフリフレッシュ
        /// </summary>
        public void RefreshBuff()
        {
            // ブロック値のリセット
            Player.ResetBlock();

            // TODO:今後リセットするバフが増えたらここに追記する
        }
    }
}
