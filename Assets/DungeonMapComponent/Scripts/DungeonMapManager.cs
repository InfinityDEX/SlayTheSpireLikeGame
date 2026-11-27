using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using AudioComponent;
using CreaturesComponent;
using SaveDataComponent;

namespace DungeonMapComponent
{
    /// <summary>
    /// ダンジョンマップマネージャクラス
    /// </summary>
    public class DungeonMapManager : MonoBehaviour
    {
        [field:SerializeField, Header("DEBUG:常に新しくダンジョンマップを生成する")]
        private bool isAlwaysMakeNewDungeonMap = false;

        [field:SerializeField, Header("メインカメラ")]
        private Camera mainCamera;

        /// <summary>
        /// メインカメラのデフォルトY座標
        /// </summary>
        private float mainCameraDefault_YPos;

        [field:SerializeField, Header("ステージデータ")]
        private StageData stageData;

        [field:SerializeField, Header("敵パターンジェネレータ")]
        private EnemyCombinationsDataGenerator enemyCombinationsDataGenerator;

        [field:SerializeField, Header("マップグリッドのPrefab")]
        private MapGrid mapGridPrefab;

        [field:SerializeField, Header("マップグリッドを配置するCanvas")]
        private Canvas mapGridCanvas;

        [field:SerializeField, Header("経路線を配置するCanvas")]
        private Canvas routeLineCanvas;

        [field:SerializeField, Header("マップの分岐数")]
        private int branchCount = 3;

        [field:SerializeField, Header("マップのフロア数")]
        private int floorCount = 5;

        [field:SerializeField, Header("グリッド同士の横スペース")]
        private float xOffset = 2.0f;

        [field:SerializeField, Header("グリッド同士の縦スペース")]
        private float yOffset = 4.0f;

        [field:SerializeField, Header("生成できるマップグリッド情報リスト")]
        private MapGridInfoList availableMapGridInfoList;

        // スタートマスとボスマス（終端）のMapGridInfo(1列しかないので別枠で管理)
        [field: SerializeField, Header("スタートマス情報")]
        private MapGridInfo startGridInfo;

        [field: SerializeField, Header("ボスマス(終端)情報")]
        private MapGridInfo bossGridInfo;

        /// <summary>
        /// マップのマス配置情報
        /// </summary>
        private List<List<MapGridInfo>> mapGridInfos;

        /// <summary>
        /// マップのマスオブジェクトリスト
        /// </summary>
        private List<List<MapGrid>> mapGrids;

        /// <summary>
        /// ダンジョンマップ情報Jsonエンティティ
        /// </summary>
        private DungeonMapJson dungeonMapJson = null;

        /// <summary>
        /// セーブデータの保存パス
        /// </summary>
        public static string saveDataFolderPath { private set; get;} = "SaveData";
        public static string saveDataFileName { private set; get;} = "CurrentDungeonData.json";

        /// <summary>
        /// 移動経路
        /// </summary>
        private List<MapGridJsonEntity.MapGridPos> movePath;

        /// <summary>
        /// 現在の位置
        /// </summary>
        private MapGridJsonEntity.MapGridPos currentGridPos;

        [field:SerializeField, Header("セレクト音再生Event(Wwiseイベント)")]
        private AK.Wwise.Event selectSE_Event;


        [field:SerializeField, Header("決定音再生Event(Wwiseイベント)")]
        private AK.Wwise.Event dicisionSE_Event;

        /// <summary>
        /// オーディオコントローラー
        /// </summary>
        private AudioController audioController;

        /// <summary>
        /// ダンジョンマップ情報IO
        /// </summary>
        private IDungeonMapDataIO dungeonMapDataIO;

        /// <summary>
        /// セーブデータホルダー
        /// </summary>
        private SaveDataHolder saveDataHolder;

        /// <summary>
        /// 一時的なマップデータ
        /// </summary>
        private TemporaryMapData temporaryDungeonMapData;

        /// <summary>
        /// 依存性注入
        /// </summary>
        /// <param name="audioController">オーディオコントローラー</param>
        /// <param name="dungeonMapDataIO">ダンジョンマップデータIO</param>
        /// <param name="saveDataHolder">セーブデータホルダー</param>
        /// <param name="temporaryDungeonMapData">一時的なマップデータ</param>
        [Inject]
        public void Init(
            AudioController audioController,
            IDungeonMapDataIO dungeonMapDataIO,
            SaveDataHolder saveDataHolder,
            TemporaryMapData temporaryDungeonMapData)
        {
            this.audioController = audioController;
            this.dungeonMapDataIO = dungeonMapDataIO;
            this.saveDataHolder = saveDataHolder;
            this.temporaryDungeonMapData = temporaryDungeonMapData;
        }

        /// <summary>
        /// 次に進むマップグリッドが、現在いるマップグリッドのupperLayerの何番目かを表すインデックス
        /// </summary>
        private int nextGridUpperLayerIndex;

        private void Start()
        {
            movePath = new();

            var dungeonFactory = new DungeonMapFactory();
            // 全てのマップグリッド情報をファクトリーに登録
            foreach (var item in availableMapGridInfoList.mapGridInfos)
            {
                dungeonFactory.AddMapGridInfo(item);
            }

            // セーブデータ読み込み
            saveDataHolder.LoadSaveData(); // プレイヤー情報
            var loadedDungeonMapSaveData = dungeonMapDataIO.Load(); // マップ情報

            // セーブデータの有無でマップ生成処理を分ける
            if (!isAlwaysMakeNewDungeonMap && loadedDungeonMapSaveData != null)
            {
                // セーブデータからマップを読み込み
                mapGridInfos = dungeonFactory.GenerateDungeonMap(loadedDungeonMapSaveData);
                movePath = loadedDungeonMapSaveData.MovePath;
                currentGridPos = loadedDungeonMapSaveData.CurrentGridPos;

                // ダンジョンマップの実体を生成
                mapGrids = dungeonFactory.SpawnDungeonMap(
                    mapGridInfos,
                    startGridInfo,
                    bossGridInfo,
                    mapGridPrefab,
                    mapGridCanvas,
                    routeLineCanvas,
                    xOffset,
                    yOffset,
                    false,
                    loadedDungeonMapSaveData
                );
            }
            else
            {
                // マップのマス配置情報をランダムに生成
                mapGridInfos = dungeonFactory.GenerateDungeonMap(branchCount, floorCount);

                // ダンジョンマップの実体を生成
                mapGrids = dungeonFactory.SpawnDungeonMap(
                    mapGridInfos,
                    startGridInfo,
                    bossGridInfo,
                    mapGridPrefab,
                    mapGridCanvas,
                    routeLineCanvas,
                    xOffset,
                    yOffset,
                    true
                );

                // マップグリッド(マス)間をランダムに接続させる
                dungeonFactory.ConnectRandomGridCells(ref mapGrids, routeLineCanvas);

                // 現在位置をスタートマス（row : 0, col : 0）に設定する
                currentGridPos.Row = 0;
                currentGridPos.Col = 0;
                movePath.Add(currentGridPos);

                // データセーブ
                SaveDungeonMapData();
            }

            var currentGrid = mapGrids[currentGridPos.Row][currentGridPos.Col];
            // 最初に選択状態になるグリッドは、現在いるグリッドから進行可能なグリッド（UpperLayer）の中で
            // 一番最初（左端）に登録されているグリッドを登録する
            if (currentGrid.upperLayer != null &&
                currentGrid.upperLayer.Count > 0)
            {
                nextGridUpperLayerIndex = 0;
            }

            var nextGrid = currentGrid.upperLayer[nextGridUpperLayerIndex];

            // 進行予定のマスを点滅させる
            nextGrid.FlickerGrid(true);

            // 進行経路データを渡して着色する
            var startGrid = mapGrids[0][0]; // 最初のマスから辿っていく
            // 進行予定の経路も含めいて線に色を付ける
            var nextMovePath = new List<MapGridJsonEntity.MapGridPos>(movePath);
            nextGrid = mapGrids[currentGridPos.Row][currentGridPos.Col].upperLayer[nextGridUpperLayerIndex];
            nextMovePath.Add(nextGrid.pos);
            startGrid.ColoringRouteLine(nextMovePath);

            // カメラのY座標を現在のマスと次のフロアの中間になるように設定する
            mainCameraDefault_YPos = (currentGrid.transform.position.y + nextGrid.transform.position.y) / 2;
            Vector3 cameraPos = mainCamera.transform.position;
            cameraPos.y = mainCameraDefault_YPos;
            mainCamera.transform.position = cameraPos;
        }

        private void Update()
        {
            var nextGrid = mapGrids[currentGridPos.Row][currentGridPos.Col].upperLayer[nextGridUpperLayerIndex];

            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                // カーソルを左に移動
                MoveSelectCursor(nextGrid, -1);
            }

            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                // カーソルを右に移動
                MoveSelectCursor(nextGrid, 1);
            }

            if (Input.GetKeyDown(KeyCode.Space))
            {

                bool shouldNotTransition = false;
                string transSceneName = "";
                switch (nextGrid.gridInfo.type)
                {
                    case MapGridInfo.FloorInfo.StartFloor:
                        shouldNotTransition = true;
                        break; // 何もしない。
                    case MapGridInfo.FloorInfo.EnemyFloor:
                        enemyCombinationsDataGenerator.GenerateData(EnemyCombinationsDataGenerator.EnemyType.Enemy, stageData);
                        transSceneName = "BattleScene";
                        break;
                    case MapGridInfo.FloorInfo.EliteEnemyFloor:
                        enemyCombinationsDataGenerator.GenerateData(EnemyCombinationsDataGenerator.EnemyType.EliteEnemy, stageData);
                        transSceneName = "BattleScene";
                        break;
                    case MapGridInfo.FloorInfo.BossFloor:
                        enemyCombinationsDataGenerator.GenerateData(EnemyCombinationsDataGenerator.EnemyType.Boss, stageData);
                        transSceneName = "BattleScene";
                        break;
                    case MapGridInfo.FloorInfo.ShopFloor:
                        transSceneName = "StoreScene";
                        break;
                }

                if (!shouldNotTransition)
                {
                    // 高速点滅
                    nextGrid = mapGrids[currentGridPos.Row][currentGridPos.Col].upperLayer[nextGridUpperLayerIndex];
                    nextGrid.FlickerGrid(true, true);

                    // 選択したグリッドに合わせて画面遷移する
                    audioController.FireWwiseEvent(dicisionSE_Event);
                    StartCoroutine(LoadSceneAfterDelay(2f, transSceneName));
                }
            }

            // 現在の階層情報をセーブデータホルダー経由でセーブデータクラスに反映(Jsonファイルへの保存はしない)
            saveDataHolder.SetCurrentFloor(currentGridPos.Row);
        }

        /// <summary>
        /// 選択するマップグリッドを変更する
        /// </summary>
        /// <param name="currentNextGrid">現在選択中のマップグリッド</param>
        /// <param name="dir">移動方向（右：１　左：-1）</param>
        private void MoveSelectCursor(MapGrid currentNextGrid, int dir)
        {
            if (dir != 1 && dir != -1) throw new System.ArgumentException("dirは1または-1でなければなりません。", nameof(dir));

            // 経路線のマテリアルを一旦リセットする
            mapGrids[0][0].ResetAllLinkLineMaterial();

            // 今選択しているグリッドの点滅を止める
            currentNextGrid.FlickerGrid(false);

            // dir方向にカーソル移動した際に範囲外になるなら、ループしてdir方向の反対側の端を選択する
            var upperLayerCount = mapGrids[currentGridPos.Row][currentGridPos.Col].upperLayer.Count;
            nextGridUpperLayerIndex = (nextGridUpperLayerIndex + dir + upperLayerCount) % upperLayerCount;

            audioController.FireWwiseEvent(selectSE_Event);

            currentNextGrid = mapGrids[currentGridPos.Row][currentGridPos.Col].upperLayer[nextGridUpperLayerIndex];

            currentNextGrid.FlickerGrid(true);

            // 進行予定の経路も含めいて線に色を付ける
            var nextMovePath = new List<MapGridJsonEntity.MapGridPos>(movePath);
            nextMovePath.Add(currentNextGrid.pos);
            mapGrids[0][0].ColoringRouteLine(nextMovePath);
        }

        /// <summary>
        /// 指定した遅延時間後に指定したシーンへ遷移するコルーチン
        /// </summary>
        /// <param name="delaySeconds">遅延時間（秒）</param>
        /// <param name="sceneName">遷移先のシーン名</param>
        /// <returns>IEnumerator</returns>
        private IEnumerator LoadSceneAfterDelay(float delaySeconds, string sceneName)
        {
            // 指定した秒数だけ待機
            yield return new WaitForSeconds(delaySeconds);

            // 移動経路（movePath）と現在のフロア（currentGridPos）を更新
            currentGridPos = mapGrids[currentGridPos.Row][currentGridPos.Col].upperLayer[nextGridUpperLayerIndex].pos;

            // 現在位置を移動経路に追加
            movePath.Add(currentGridPos);
            
            // ダンジョンマップデータJsonエンティティの更新
            UpdateDungeonMapJson();

            // 一時的なダンジョンマップデータに今の進行データを渡して、次のシーンにデータを渡す。
            // 遷移先のシーンが終了したら正式にマップ情報を保存する。
            temporaryDungeonMapData.SetData(dungeonMapJson);

            // セーブデータの書き換え
            saveDataHolder.SetCurrentFloor(currentGridPos.Row);
            
            // 指定されたシーンへ遷移
            SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }

        /// <summary>
        /// ダンジョンマップデータJsonエンティティの更新
        /// </summary>
        private void UpdateDungeonMapJson()
        {
            // dungeonMapJsonがまだ生成されていない（新しく作られたマップだった）場合
            // 今あるマップ情報からdungeonMapJsonを生成する
            if (dungeonMapJson == null)
            {
                dungeonMapJson = new();
                for (int row = 0; row < mapGrids.Count; row++)
                {
                    DungeonFloorJson floor = new();
                    for (int column = 0; column < mapGrids[row].Count; column++)
                    {
                        MapGridJsonEntity mapGridJson = new()
                        {
                            mapGridInfoID = mapGrids[row][column].gridInfoId,
                            Pos = mapGrids[row][column].pos
                        };
                        foreach (var item in mapGrids[row][column].upperLayer)
                        {
                            mapGridJson.UpperMapGridPos.Add(item.pos);
                        }
                        foreach (var item in mapGrids[row][column].lowerLayer)
                        {
                            mapGridJson.LowerMapGridPos.Add(item.pos);
                        }

                        floor.FloorGrids.Add(mapGridJson);
                    }
                    dungeonMapJson.DungeonMapGrid.Add(floor);
                }
            }
            // 移動経路の登録
            dungeonMapJson.MovePath = movePath;
            // プレイヤーの現在位置の登録
            dungeonMapJson.CurrentGridPos = currentGridPos;
        }

        /// <summary>
        /// ダンジョンマップ情報の永続化（セーブ）
        /// </summary>
        private void SaveDungeonMapData()
        {
            // ダンジョンマップデータJsonエンティティの更新
            UpdateDungeonMapJson();

            // ファイルに保存
            dungeonMapDataIO.Save(dungeonMapJson);
        }
    }
}
