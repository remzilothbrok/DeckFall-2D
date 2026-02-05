// GameManager.cs
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using static CardData;

public enum Turn { Player, Enemy }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Character player;
    public Character enemy;

    public GameObject cardPrefab;
    public Transform cardParent;

    public GameObject resultPanel;
    public Text resultText;
    public Button mainMenuButton;
    public Button retryButton;
    public Button nextRoundButton;

    [Header("Pause Menu")]
    public GameObject pausePanel;
    public Button inGameMenuButton;
    public Button returnGameButton;
    public Button restartGameButton;
    public Button goToMainMenuButton;


    [Header("Enemies by Level")]
    public GameObject[] enemyPrefabs;
    public Transform enemySpawnPoint;


    [Header("Backgrounds")]
    public Sprite[] backgroundSprites;
    public Sprite cardSelectionBackground;   
    public Image backgroundImage;

    public bool reverseCardEffect = false;
    public bool SkipNextEnemyTurn = false;
    public float enemyDamageMultiplier = 1f;

    public Turn CurrentTurn;
    public int currentLevel = 1;


    public Queue<CardData> cardDeck = new Queue<CardData>();
    public List<CardData> allCards = new List<CardData>();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;


        currentLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
    }


    private void Start()
    {
        SetupUI();

        SetBackgroundForLevel(currentLevel);
        SetLevelStats(currentLevel);

        player.SetLevelStats(currentLevel);
        
        SpawnEnemyByLevel(currentLevel);

        RoundManager.Instance.StartCoroutine(RoundManager.Instance.StartNewRound());
    }

    void SetupUI()
    {
        resultPanel.SetActive(false);
        pausePanel.SetActive(false);

        inGameMenuButton.onClick.AddListener(() =>
        {
            pausePanel.SetActive(true);
            SetCharactersVisible(false);
        });

        returnGameButton.onClick.AddListener(() =>
        {
            pausePanel.SetActive(false);
            SetCharactersVisible(true);
        });

        restartGameButton.onClick.AddListener(() =>
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        });

        goToMainMenuButton.onClick.AddListener(() =>
        {
            PlayerPrefs.SetInt("CurrentLevel", 1);
            SceneManager.LoadScene(0);
        });

        mainMenuButton.onClick.AddListener(() =>
        {
            PlayerPrefs.SetInt("CurrentLevel", 1);
            SceneManager.LoadScene(0);
        });

        retryButton.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));
        
        nextRoundButton.onClick.AddListener(() =>
        {
            PlayerPrefs.SetInt("CurrentLevel", currentLevel + 1);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        });
    }

    public void SetTurn(Turn turn)
    {
        CurrentTurn = turn;

        if (turn == Turn.Player)
            StartCoroutine(PlayerTurn());
        else
            StartCoroutine(EnemyTurn());
    }

    IEnumerator PlayerTurn()
    {
        Debug.Log("Player's Turn");
        yield return null;
    }

    IEnumerator EnemyTurn()
    {
        Debug.Log("Enemy's Turn");
        yield return new WaitForSeconds(1.5f);

        if (allCards == null || allCards.Count == 0)
        {
            Debug.LogWarning("No cards available for enemy.");
            RoundManager.Instance.EndTurn();
            yield break;
        }

        int index = Random.Range(0, allCards.Count);
        CardData chosenCard = allCards[index];

        GameUIManager.Instance.ShowEnemyCard(chosenCard);
        
        yield return new WaitForSeconds(1f);

        switch (chosenCard.cardType)
        {
            case CardType.Attack:
                int finalDamage = Mathf.RoundToInt(chosenCard.amount * enemyDamageMultiplier);
                player.TakeDamage(finalDamage);
                enemyDamageMultiplier = 1f;
                break;


            case CardType.Defense:
                enemy.AddShield(chosenCard.amount, chosenCard.shieldDuration, chosenCard.isOneRoundShield);
                enemy.PlayDefenseAnimation();
                break;

            case CardType.Heal:
                enemy.Heal(chosenCard.amount);
                break;
        }

        yield return new WaitForSeconds(1f);
        RoundManager.Instance.EndTurn();
    }


    public void ApplyCardToEnemy(CardData card)
    {
        switch (card.specialEffect)
        {
            case SpecialEffect.IgnoreShield:
                enemy.TakeDamage(card.amount, ignoreShield: true);
                break;

            case SpecialEffect.DamageReflection:         
                player.TakeDamage(card.amount);
                enemy.TakeDamage(card.amount); 
                break;

            case SpecialEffect.InfiniteShield1Turn:
                player.AddShield(9999, 1, true); 
                break;

            case SpecialEffect.MultiplyDamageByHandCount:
                int handCount = cardParent.childCount;
                enemy.TakeDamage(10 * handCount);
                break;

            case SpecialEffect.DOT3x10:
                StartCoroutine(ApplyDOT(enemy, 10, 3));
                break;

            case SpecialEffect.RageAttack:
                enemy.TakeDamage(30);
                player.TakeDamage(10);
                break;

            case SpecialEffect.LifeSteal:
                enemy.TakeDamage(20);
                player.Heal(20);
                break;

            case SpecialEffect.ChaosEffect:
                player.currentShield = 0;
                enemy.currentShield = 0;
                player.currentHealth = 50;
                enemy.currentHealth = 50;
                player.UpdateHealthBar();
                enemy.UpdateHealthBar();
                break;

            case SpecialEffect.WeakenNextTurnDamage:
                enemyDamageMultiplier = 0.75f;
            
                break;

            case SpecialEffect.ReverseCardsEffect:
                StartCoroutine(ReverseCardTypesForOneTurn());
                break;


            case SpecialEffect.None:
            default:
                if (card.cardType == CardType.Attack)
                    enemy.TakeDamage(card.amount);
                else if (card.cardType == CardType.Defense)
                    player.AddShield(card.amount, card.shieldDuration, card.isOneRoundShield);
                else if (card.cardType == CardType.Heal)
                    player.Heal(card.amount);
                break;
        }

        player.PlayAttackAnimation();
        CheckWinLose();
        RoundManager.Instance.EndTurn();
    }

    public void ApplyCardToPlayer(CardData card)
    {
        switch (card.specialEffect)
        {
            case SpecialEffect.SkipEnemyTurn:
                player.Heal(15);
                RoundManager.Instance.SkipNextEnemyTurn = true;
                break;

            case SpecialEffect.None:
            default:
                if (card.cardType == CardType.Attack)
                    player.TakeDamage(card.amount);
                else if (card.cardType == CardType.Defense)
                    enemy.AddShield(card.amount, card.shieldDuration, card.isOneRoundShield);
                else if (card.cardType == CardType.Heal)
                    enemy.Heal(card.amount);
                break;
        }

        enemy.PlayAttackAnimation();
        CheckWinLose();
    }


    void CheckWinLose()
    {
        if (player.currentHealth <= 0)
        {
            ShowResult(false);
        }
        else if (enemy.currentHealth <= 0)
        {
            ShowResult(true);
        }
    }

    void ShowResult(bool playerWon)
    {
        SetCharactersVisible(false);
        resultPanel.SetActive(true);
        resultText.text = playerWon ? "Victory!" : "Defeat";

        retryButton.gameObject.SetActive(true);
        mainMenuButton.gameObject.SetActive(true);
        nextRoundButton.gameObject.SetActive(playerWon);
    }

    public void ClearCards()
    {
        foreach (Transform child in cardParent)
        {
            Destroy(child.gameObject);
        }
    }


    public void OnCharacterDefeated(Character defeated)
    {
        resultPanel.SetActive(true);

        bool playerWon = (defeated == enemy);
        resultText.text = playerWon ? "Victory!" : "Defeat";

        retryButton.gameObject.SetActive(true);
        mainMenuButton.gameObject.SetActive(true);
        nextRoundButton.gameObject.SetActive(playerWon);
    }

    
    public void SetInitialDeck(List<CardData> selectedCards)
    {
        if (selectedCards.Count < 5)
        {
            Debug.LogError("Baþlangýç için en az 5 kart gerekiyor! Þu anda: " + selectedCards.Count);
            return;
        }

        allCards = new List<CardData>(selectedCards);
        cardDeck.Clear();

        List<CardData> shuffled = new List<CardData>(selectedCards);
        for (int i = 0; i < shuffled.Count; i++)
        {
            var temp = shuffled[i];
            int rand = Random.Range(i, shuffled.Count);
            shuffled[i] = shuffled[rand];
            shuffled[rand] = temp;
        }

        foreach (var card in shuffled)
        {    
                cardDeck.Enqueue(card);
        }

        Debug.Log("Deste hazýrlandý. Toplam kart sayýsý: " + cardDeck.Count);
    }

    
    public void GiveRandomCards(int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (cardDeck.Count == 0)
            {
                Debug.Log(" Kart kalmadý!");
                break;
            }

            CardData card = cardDeck.Dequeue();
            Debug.Log("Kart oluþturuluyor: " + card.cardName);

            GameObject cardObj = Instantiate(cardPrefab, cardParent);
            cardObj.GetComponent<CardUI>().Setup(card);
            cardObj.GetComponent<CardDragHandler>().cardData = card;
        }
    }


    public void CheckForExtraCards()
    {
        if (cardParent.childCount == 0 && cardDeck.Count > 0)
        {
            int count = Mathf.Min(3, cardDeck.Count);
            Debug.Log(" Yeni kartlar veriliyor: " + count + " adet");
            GiveRandomCards(3);
        }
        else
        {
            Debug.Log("Yeni kart verilmedi: Þart saðlanmadý.");
        }
    }

    public void SetBackgroundForLevel(int level)
    {
        if (backgroundSprites.Length == 0 || backgroundImage == null) return;

        int index = Mathf.Clamp(level - 1, 0, backgroundSprites.Length - 1);
        backgroundImage.sprite = backgroundSprites[index];
    }

    public void SetCharactersVisible(bool visible)
    {
        if (player != null) player.gameObject.SetActive(visible);
        if (enemy != null) enemy.gameObject.SetActive(visible);
    }

    public void SetLevelStats(int level)
    {
        player.SetLevelStats(level);
        enemy.SetLevelStats(level);
    }

    void SpawnEnemyByLevel(int level)
    {
        if (enemy != null)
            Destroy(enemy.gameObject);

        int index = Mathf.Clamp(level - 1, 0, enemyPrefabs.Length - 1);

        Vector3 spawnPos = enemySpawnPoint.position;
        spawnPos.z = 0f;

        GameObject enemyObj = Instantiate(enemyPrefabs[index], spawnPos, Quaternion.identity);
        enemyObj.transform.rotation = Quaternion.Euler(0, 180, 0); 

        enemy = enemyObj.GetComponent<Character>();
        if (enemy == null)
        {
            Debug.LogError("Character script enemy prefabýna eklenmemiþ!");
            return;
        }
        GameUIManager ui = GameUIManager.Instance;

        enemy.healthBar = ui.enemyHealthBar;
        enemy.shieldBar = ui.enemyShieldBar;
        enemy.healthText = ui.enemyHealthText;
        enemy.shieldText = ui.enemyShieldText;

        enemy.SetLevelStats(level);
    }

    public IEnumerator ApplyDOT(Character target, int damagePerTurn, int turns)
    {
        for (int i = 0; i < turns; i++)
        {
            yield return new WaitForSeconds(1f);
            target.TakeDamage(damagePerTurn);
        }
    }

    public IEnumerator ReverseCardTypesForOneTurn()
    {
        reverseCardEffect = true;
        Debug.Log("Kart etkileri ters çevrildi! (Heal  Attack)");

        yield return new WaitForSeconds(1f);
        reverseCardEffect = false;

        Debug.Log("Kart etkileri normale döndü.");
    }


}
