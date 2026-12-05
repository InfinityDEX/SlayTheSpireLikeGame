using CardsComponent;
using CommonComponent;
using DungeonMapComponent;
using SaveDataComponent;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;

namespace BattleComponent
{
    /// <summary>
    /// バトル終了要因
    /// </summary>
    public enum EndBattleFactor
    {
        PlayerWin,
        PlayerLoss,
        GameClear,
        ERROR,
    }

    /// <summary>
    /// バトルリザルトハンドラーインターフェース
    /// </summary>
    public interface IBattleResultHandler
    {
        /// <summary>
        /// バトル終了処理
        /// </summary>
        /// <param name="clearFlag">バトル終了要因</param>
        public void EndBattle(EndBattleFactor clearFlag);
    }

    /// <summary>
    /// バトルリザルトハンドラー
    /// </summary>
    public class BattleResultHandler : IBattleResultHandler
    {
        /// <summary>
        /// バトルリワードマネージャー
        /// </summary>
        private BattleRewardManager battleRewardManager;

        /// <summary>
        /// カードデータライブラリ
        /// </summary>
        private CardDataLibrary cardDataLibrary;

        /// <summary>
        /// ダンジョンマップデータIO
        /// </summary>
        private IDungeonMapDataIO dungeonMapDataIO;

        /// <summary>
        /// デッキ情報
        /// </summary>
        private DeckInfomation deckInfomation;

        /// <summary>
        /// デッキデータIO
        /// </summary>
        private IDeckDataIO deckDataIO;

        /// <summary>
        /// セーブデータホルダー
        /// </summary>
        private SaveDataHolder saveDataHolder;

        /// <summary>
        /// 一時的なダンジョンデータ
        /// </summary>
        private TemporaryMapData temporaryMapData;
        
        /// <summary>
        /// 依存性注入
        /// </summary>
        /// <param name="battleRewardManager">バトルリワードマネージャー</param>
        /// <param name="cardDataLibrary">カードデータライブラリ</param>
        /// <param name="deckDataIO">デッキデータIO</param>
        /// <param name="deckInfomation">デッキ情報</param>
        /// <param name="dungeonMapDataIO">ダンジョンマップデータIO</param>
        /// <param name="saveDataHolder">セーブデータホルダー</param>
        /// <param name="temporaryMapData">一時的なマップデータ</param>
        [Inject]
        public void Init(
            BattleRewardManager battleRewardManager,
            CardDataLibrary cardDataLibrary,
            IDeckDataIO deckDataIO,
            DeckInfomation deckInfomation,
            IDungeonMapDataIO dungeonMapDataIO,
            SaveDataHolder saveDataHolder,
            TemporaryMapData temporaryMapData)
        {
            this.battleRewardManager = battleRewardManager;
            this.cardDataLibrary = cardDataLibrary;
            this.deckDataIO = deckDataIO;
            this.deckInfomation = deckInfomation;
            this.dungeonMapDataIO = dungeonMapDataIO;
            this.saveDataHolder = saveDataHolder;
            this.temporaryMapData = temporaryMapData;
        }

        /// <summary>
        /// バトル終了処理
        /// </summary>
        /// <param name="clearFlag">バトル終了要因</param>
        public void EndBattle(EndBattleFactor clearFlag)
        {
            // バトル終了要因によって分岐
            switch (clearFlag)
            {
                //////////////////////////////
                /// プレイヤーが勝利した時
                //////////////////////////////
                case EndBattleFactor.PlayerWin:
                    // ゲームデータの保存
                    saveDataHolder.WriteSaveData();

                    // リワードビュワーの表示
                    List<CardData> cardDatas = cardDataLibrary.GetRandomCards(3);
                    battleRewardManager.EnableRewardView(cardDatas);

                    // バトル中のデッキ情報のリセット
                    deckInfomation.ResetPlayedDeck();

                    // 一時的な情報としていたダンジョンマップデータを保存する
                    temporaryMapData.SaveDungeonMapData();

                    break;
                //////////////////////////////
                /// プレイヤーが敗北した時
                //////////////////////////////
                case EndBattleFactor.PlayerLoss:
                    // ゲームデータの破棄（はじめから）
                    DeleteGameData();

                    // ゲームオーバーシーンに移動
                    SceneManager.LoadScene(SceneNames.GameOver, LoadSceneMode.Additive);
                    break;
                //////////////////////////////
                /// プレイヤーが最終階層のボスを倒してクリアした時
                //////////////////////////////
                case EndBattleFactor.GameClear:
                    // ゲームデータの破棄（はじめから）
                    DeleteGameData();

                    // ゲームクリアシーンに移動
                    SceneManager.LoadScene(SceneNames.GameClear, LoadSceneMode.Additive);
                    break;
                //////////////////////////////
                /// エラー。適切なバトル終了フラグが割り振られていない
                //////////////////////////////
                case EndBattleFactor.ERROR:
                    Debug.LogError("想定外の理由によるゲームオーバーが発生しました。clearFlag: " + clearFlag);
                    SceneManager.LoadScene(SceneNames.GameOver, LoadSceneMode.Single);
                    break;
            }
        }

        /// <summary>
        /// ゲームデータの削除
        /// </summary>
        private void DeleteGameData()
        {
            // プレイヤー情報の削除
            saveDataHolder.DeleteSaveDataFile();
            saveDataHolder.ClearSaveData();

            // デッキデータファイルの削除
            deckDataIO.DeleteDeckDataJsonFile();

            // ダンジョンマップファイルの削除
            dungeonMapDataIO.Delete();
        }
    }
}
