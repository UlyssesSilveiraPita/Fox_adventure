using UnityEngine;

public class Core : MonoBehaviour
{
    public static Core Instance; // armazena o core Instance static
    [Header("Game State")]
    public IGameStateManager GameStateManager { get; private set; } // armazena o script IGameStateManager
    [SerializeField] private GameStateManager gameStateManager; // armazena o script GameStatemanager

    [Header("Game Manger")]
    public IGameManager GameManager { get; private set; } // armazena o script IGameManager
    [SerializeField] private GameManager gameManager; // armazena o script GameManager

    [Header("FX Manager")]
    public IFXManager FXManager { get; private set; }
    [SerializeField] FXManager fxManager;

    [Header("Scene Controller")]
    public ISceneController SceneController { get; private set; } // armazena o script do ISceneController
    [SerializeField] private SceneController sceneController;

    [Header("Fade System")]
    public IFadeSystem fadeSysteme;

    [Header("UI Manager")]
    public IUIManager UIManager;

    [Header("Audio System")]
    public IAudioManager AudioManager;

    [Header("Enemy Manager")]
    public IEnemiesManager EnemyManager; // armazena o script do IEnemiesManager


    private void Awake() // inicializacao recomendada ser no Awake
    {
        if (Instance != null && Instance != this) // instance e diferente de nulo? e instance é diferente dele mesmo?
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            Instance = this;
        }

        GameStateManager = gameStateManager; // GameStateManager recebe gameStateManager; recebe inicializacao para pegar a interface
        GameManager = gameManager;
        FXManager = fxManager;
        SceneController = sceneController;

        DontDestroyOnLoad(this.gameObject); // Nao destroi entre as cenas
    }
    private void OnDisable()
    {
        Destroy(this.gameObject);
    }

    public void FadeRegister(IFadeSystem fadeSystem) // metodo para poder acessar o fadeSystem pois nao teve como declarar ele automatico pois ele nao era relamente para ser integrado ao Core de forma nativa
    {

        fadeSysteme = fadeSystem;

    }
    public void UIRegister(IUIManager uIManager) // metodo para poder acessar o UIManager atravez da interface
    {
        UIManager = uIManager;
    }

    public void AudioRegister(IAudioManager audioManager)
    {
        AudioManager = audioManager;
    }

    public void EnemyManagerRegister(IEnemiesManager enemiesManager)
    {
        EnemyManager = enemiesManager;
    }

   /* public void ISceneControllerRegister(ISceneController sceneController)
    {
        SceneController = sceneController;
    }*/
}
 