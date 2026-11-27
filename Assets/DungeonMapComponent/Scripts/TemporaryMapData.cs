
using SaveDataComponent;
using UnityEngine;
using VContainer;

namespace DungeonMapComponent
{
    /// <summary>
    /// バトル画面で使用する為の一時的なマップデータ管理クラス
    /// </summary>
    public class TemporaryMapData : MonoBehaviour
    {
        /// <summary>
        /// ダンジョンマップ情報
        /// </summary>
        private DungeonMapJson dungeonMapData;

        /// <summary>
        /// 最終フロアか？
        /// </summary>
        public bool CurrentFloorIsFinal { get { return dungeonMapData.CurrentGridPos.Row + 1 == dungeonMapData.DungeonMapGrid.Count;}}

        /// <summary>
        /// セーブデータホルダー
        /// </summary>
        private SaveDataHolder saveDataHolder;

        /// <summary>
        /// ダンジョンマップ情報IO
        /// </summary>
        private IDungeonMapDataIO dungeonMapDataIO;

        /// <summary>
        /// 依存性注入
        /// </summary>
        /// <param name="dungeonMapDataIO">ダンジョンマップ情報IO</param>
        /// <param name="saveDataHolder">セーブデータホルダー</param>
        [Inject]
        public void Init(
            IDungeonMapDataIO dungeonMapDataIO,
            SaveDataHolder saveDataHolder
            )
        {
            this.dungeonMapDataIO = dungeonMapDataIO;
            this.saveDataHolder = saveDataHolder;
        }

        /// <summary>
        /// ダンジョンマップデータ登録
        /// </summary>
        /// <param name="dungeonMapData">ダンジョンマップ情報本体</param>
        public void SetData(
            DungeonMapJson dungeonMapData)
        {
            this.dungeonMapData = dungeonMapData;
        }

        /// <summary>
        /// ダンジョンマップ情報の永続化（セーブ）
        /// </summary>
        public void SaveDungeonMapData()
        {
            // マップ情報の保存
            dungeonMapDataIO.Save(dungeonMapData);

            // セーブデータの書き換え・保存
            saveDataHolder.SetCurrentFloor(dungeonMapData.CurrentGridPos.Row);
            saveDataHolder.WriteSaveData();
        }
    }
}
