using CardsComponent;
using System;
using UnityEngine.UI;

namespace BattleComponent.BattleState
{
    /// <summary>
    /// ドローフェーズの状態定義
    /// </summary>
    public class DrawPhase : IBattlePhase
    {
        /// <summary>
        /// ドローフェーズで引くカードの枚数
        /// </summary>
        private readonly int drawCardCount;

        /// <summary>
        /// デッキマネージャー
        /// </summary>
        private DeckManager deckManager;

        /// <summary>
        /// ハンドビュー
        /// </summary>
        private HandView handView;

        /// <summary>
        /// ターン終了ボタン
        /// </summary>
        private Button turnEndButton;

        /// <summary>
        /// プレイヤーフェーズの状態定義（遷移先）
        /// </summary>
        private PlayerPhase playerPhase;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        /// <param name="deckManager">デッキマネージャー</param>
        /// <param name="handView">ハンドビュー</param>
        /// <param name="turnEndButton">ターンエンドボタン</param>
        /// <param name="drawCardCount">ドローフェーズで引くカードの枚数</param>
        public DrawPhase(
            DeckManager deckManager,
            HandView handView,
            Button turnEndButton,
            int drawCardCount)
        {
            this.deckManager = deckManager;
            this.handView = handView;
            this.turnEndButton = turnEndButton;
            this.drawCardCount = drawCardCount;
        }

        /// <summary>
        /// 遷移する状態定義の設定
        /// </summary>
        /// <param name="playerPhase">プレイヤーフェーズの状態定義</param>
        public void SetTransitionPhase(PlayerPhase playerPhase)
        {
            this.playerPhase = playerPhase;
        }

        /// <summary>
        /// 状態の更新
        /// </summary>
        /// <returns>次の状態</returns>
        public IBattlePhase UpdatePhase()
        {
            // プレイヤーターン開始時の処理: カードを[drawCardCount]枚引く
            for (int i = 0; i < drawCardCount; i++)
                deckManager.DrawCard();

            // 手札の見た目を修正
            handView.ResetHandCardView();

            // TODO：今後、他のプレイヤーターン開始処理をここに追加予定

            // ボタンを有効にする
            turnEndButton.interactable = true;

            // プレイヤーフェーズへ
            if (playerPhase == null) throw new InvalidOperationException($"{nameof(playerPhase)}がnullです。次のフェーズへ遷移できません。");
            return playerPhase;
        }
    }
}
