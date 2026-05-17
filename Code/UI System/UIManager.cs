using UnityEngine;
using TMPro;
using System.Collections;
public class UIManager : MonoBehaviour, IUIManager
{
    [SerializeField] private TMP_Text txtPlayerLives; // armazenando o texto da quantidade de vida do player
    [SerializeField] private TMP_Text txtGems; // armazenando o texto da quantidade de gems do player
    [SerializeField] private TMP_Text txtScore; // armazenando o texto da quantidade de score do player

    [Header("Heart")]
    [SerializeField] private GameObject[] hearts;

    [Header("CutSene")]
    [SerializeField] private GameObject cutScenePanel;

    [Header("Stage Name")]
    [SerializeField] private GameObject stageNamePanel;
    [SerializeField] private TMP_Text txtStageName;
    [SerializeField] private float timeToShow;

    [Header("Action")]
    [SerializeField] private Transform actionButton;
    private bool isShowActionButton;

    void Start()
    {
        Core.Instance.UIRegister(this);
        Core.Instance.GameStateManager.OnGameStateChanged += OnGameStateChanged;
    }

    void LateUpdate()
    {
        if(isShowActionButton ==  true) // se o botao esta aparecendo
        {
            Vector3 playerPostion = Core.Instance.GameManager.GetPlayerPosition(); // armazena a posicao do player atravez de um vector 3
            actionButton.position = Camera.main.WorldToScreenPoint(playerPostion) + Vector3.up * 150; // posicao do botao recebe a camera do mundo ( com a posicao do player)
        }
    }
    private void OnDisable()
    {
        Core.Instance.GameStateManager.OnGameStateChanged -= OnGameStateChanged;
    }

    public void updateGems(int value)
    {
        //txtGems.text = value.ToString();
    }

    public void updateHP(int value) // metodo para atualizar o HP do player
    {
        foreach(GameObject heart in hearts)
        {
            heart.SetActive(false);
        }

        int heartAmount = Mathf.Clamp(value, 0 , hearts.Length); // metodo Mathf.Clamp garante que nao vai passar de um numero maior que foi ofertado ( valor, minimo, maximo )

        for (int i = 0; i < heartAmount; i++) 
        {
            hearts[i].SetActive(true);
        }
    }

    public void updateLives(int value)
    {
        int lives = value < 0 ? 0 : value; // validacao ternaria
        txtPlayerLives.text = "x " + lives.ToString();
    }

    public void updateScore(int value)
    {
        //txtScore.text = value.ToString();   
    }

    private void OnGameStateChanged(GameState gameState)
    {
        if(gameState == GameState.CUTSCENE)
        {
            cutScenePanel.SetActive(true);
        }
        else
        {
            cutScenePanel.SetActive(false);
        }
    }

    public void ShowAreaName(string name)
    {
        txtStageName.text = name;
        StartCoroutine(nameof(ShowAreaNameCorroutine));
    }

    IEnumerator ShowAreaNameCorroutine()
    {
        stageNamePanel.SetActive(true);
        yield return new WaitForSeconds(timeToShow);
        stageNamePanel.SetActive(false);
        txtStageName.text = "";

    }

    public void ShowActionButton(bool showButton)
    {
        isShowActionButton = showButton;
        actionButton.gameObject.SetActive(showButton);
    }

}
