using UnityEngine;
using VContainer;
using CardsComponent;
using CreaturesComponent;
using DungeonMapComponent;
using SaveDataComponent;
using BattleComponent.BattleState;
using UnityEngine.UI;

namespace BattleComponent
{
    /// <summary>
    /// バトルマネージャクラス
    ///
    /// バトルの進行や、プレイヤーおよびエネミーの死亡判定を行う。
    /// </summary>
    public class BattleManager : MonoBehaviour
    {
        [field: SerializeField, Header("プレイヤー")]
        private Creature player;

        [SerializeField, Header("ターン終了ボタン")]
        private Button turnEndButton;

        [SerializeField, Header("ドローフェーズで引くカードの枚数")]
        private int drawCardCount = 5;

        /// <summary>
        /// 現在のフェーズ
        /// </summary>
        private IBattlePhase currentBattlePhase;

        /// <summary>
        /// エナジー管理マネージャー
        /// </summary>
        private EnergyManager energyManager;

        /// <summary>
        /// 一時的なダンジョンデータ
        /// </summary>
        private TemporaryMapData temporaryMapData;

        /// <summary>
        /// バトルリザルトハンドラー
        /// </summary>
        private IBattleResultHandler battleResultHandler;

        /// <summary>
        /// デッキマネージャー
        /// </summary>
        private DeckManager deckManager;

        /// <summary>
        /// エネミーマネージャー
        /// </summary>
        private EnemyManager enemyManager;

        /// <summary>
        /// プレイヤーマネージャー
        /// </summary>
        private PlayerManager playerManager;

        /// <summary>
        /// セーブデータホルダー
        /// </summary>
        private SaveDataHolder saveDataHolder;

        /// <summary>
        /// エネミー組み合わせデータマネージャー
        /// </summary>
        private EnemyCombinationsDataManager enemyCombinationsDataManager;

        /// <summary>
        /// 手札の見た目制御コンポーネント
        /// </summary>
        private HandView handView;

        /// <summary>
        /// 依存性注入
        /// </summary>
        /// <param name="energyManager">エナジーマネージャー</param>
        /// <param name="temporaryMapData">仮マップデータ</param>
        /// <param name="battleResultHandler">バトルリザルトハンドラー</param>
        /// <param name="deckManager">デッキマネージャー</param>
        /// <param name="enemyManager">エネミーマネージャー</param>
        /// <param name="playerManager">プレイヤーマネージャー</param>
        /// <param name="saveDataHolder">セーブデータマネージャー</param>
        /// <param name="enemyCombinationsDataManager">エネミー組み合わせデータマネージャー</param>
        /// <param name="handView">手札の見た目制御コンポーネント</param>
        [Inject]
        public void Init(
            EnergyManager energyManager,
            TemporaryMapData temporaryMapData,
            IBattleResultHandler battleResultHandler,
            DeckManager deckManager,
            EnemyManager enemyManager,
            PlayerManager playerManager,
            SaveDataHolder saveDataHolder,
            EnemyCombinationsDataManager enemyCombinationsDataManager,
            HandView handView)
        {
            this.energyManager = energyManager;
            this.temporaryMapData = temporaryMapData;
            this.battleResultHandler = battleResultHandler;
            this.deckManager = deckManager;
            this.enemyManager = enemyManager;
            this.playerManager = playerManager;
            this.saveDataHolder = saveDataHolder;
            this.enemyCombinationsDataManager = enemyCombinationsDataManager;
            this.handView = handView;
        }

        private void Start()
        {
            // プレイヤーマネージャーにプレイヤーをセット(カード効果モジュールに渡す用)
            playerManager.SetPlayer(player);

            // エナジーの初期化（回復）
            energyManager.RefreshEnergy();

            // EnemyCombinationDataManagerから今回生成するエネミー群データを取得してEnemyManagerもセットする
            enemyManager.SetEnemy(enemyCombinationsDataManager.GetData());

            //////////////////////////////////////////////////////////
            // 各フェーズ制御インスタンス生成・依存性注入
            //////////////////////////////////////////////////////////
            
            // インスタンス生成
            var initializePhase = new InitializePhase(deckManager, enemyManager, playerManager, saveDataHolder, turnEndButton);
            var drawPhase = new DrawPhase(deckManager, handView, turnEndButton, drawCardCount);
            var playerPhase = new PlayerPhase(enemyManager, playerManager, turnEndButton);
            var endPlayerPhase = new EndPlayerPhase(deckManager);
            var enemyBuffRefreshPhase = new EnemyBuffRefreshPhase(enemyManager);
            var enemyActionPhase = new EnemyActionPhase(enemyManager, playerManager);
            var playerBuffRefreshPhase = new PlayerBuffRefreshPhase(playerManager, energyManager, enemyManager);
            var endBattlePhase = new EndBattlePhase(playerManager, enemyManager, battleResultHandler, temporaryMapData);

            // 初期化（遷移先フェーズの登録）
            initializePhase.SetTransitionPhase(drawPhase);
            drawPhase.SetTransitionPhase(playerPhase);
            playerPhase.SetTransitionPhase(endPlayerPhase, endBattlePhase);
            endPlayerPhase.SetTransitionPhase(enemyBuffRefreshPhase);
            enemyBuffRefreshPhase.SetTransitionPhase(enemyActionPhase);
            enemyActionPhase.SetTransitionPhase(playerBuffRefreshPhase, endBattlePhase);
            playerBuffRefreshPhase.SetTransitionPhase(drawPhase);
            // endBattlePhaseには遷移先のフェーズが存在しないのでSetTransitionPhase無し

            // 初期フェーズの登録
            currentBattlePhase = initializePhase;
            //////////////////////////////////////////////////////////
        }

        private void Update()
        {
            // バトルループ
            // フェーズステートの更新処理中は自分自身を指し続け、
            // フェーズ遷移の際に遷移先のフェーズステートを返して
            // 次のフレームからは前のフレームで渡されたフェーズステートの更新処理を実行する。
            // 返されるフェーズステートがnullになったらループを終了する。（このコード記載時はEndBattlePhaseのみ）
            if (currentBattlePhase != null)
            {
                currentBattlePhase = currentBattlePhase.UpdatePhase();
            }

            // セーブデータエンティティの更新
            saveDataHolder?.SetMaxHealth(player.MaxHealth);
            saveDataHolder?.SetCurrentHealth(player.Hp);
        }
    }
}
