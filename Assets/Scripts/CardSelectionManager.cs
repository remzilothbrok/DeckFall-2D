using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardSelectionManager : MonoBehaviour
{
    public static CardSelectionManager Instance;

    public GameObject cardPrefab;
    public Transform selectionParent;
    public GameObject selectionPanel;
    public Button confirmButton;

    public List<CardData> allCards;
    private List<CardData> selectedCards = new List<CardData>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        GameManager.Instance.backgroundImage.sprite = GameManager.Instance.cardSelectionBackground;
        
        confirmButton.interactable = false;
        confirmButton.onClick.AddListener(OnConfirmPressed);
        GameManager.Instance.SetCharactersVisible(false);

        ShowCardOptions();
    }

    void ShowCardOptions()
    {
        selectedCards.Clear();
        confirmButton.interactable = false;

        foreach (Transform child in selectionParent)
            Destroy(child.gameObject);

        List<CardData> pool = new List<CardData>(allCards);
        for (int i = 0; i < 10; i++)
        {
            int index = Random.Range(0, pool.Count);
            CardData card = pool[index];
            pool.RemoveAt(index);

            GameObject cardObj = Instantiate(cardPrefab, selectionParent);
            CardUI cardUI = cardObj.GetComponent<CardUI>();
            cardUI.Setup(card);

            Button cardButton = cardObj.GetComponent<Button>();
            cardButton.onClick.AddListener(() => OnCardSelected(card, cardObj));
        }
    }

    void OnCardSelected(CardData card, GameObject cardObj)
    {
        if (selectedCards.Contains(card)) return;
        if (selectedCards.Count >= 5) return;

        selectedCards.Add(card);
        cardObj.GetComponent<Image>().color = Color.green;

        if (selectedCards.Count == 5)
        {
            confirmButton.gameObject.SetActive(true); 
            confirmButton.interactable = true;
        }
    }

    void OnConfirmPressed()
    {
        GameManager.Instance.SetBackgroundForLevel(GameManager.Instance.currentLevel);
        GameManager.Instance.SetInitialDeck(selectedCards);

        selectionPanel.SetActive(false);
        GameManager.Instance.SetCharactersVisible(true);
        GameUIManager.Instance.ShowRoundText("ROUND " + GameManager.Instance.currentLevel);

        StartCoroutine(DelayedBattleStart());
    }

    IEnumerator DelayedBattleStart()
    {
        yield return new WaitForSeconds(2f);

        GameUIManager.Instance.ShowBattleUI(true); // savaþ ekraný açýlýr
        GameManager.Instance.GiveRandomCards(5);   // oyuncuya 5 kart ver

        yield return new WaitForSeconds(0.5f);

        bool playerStarts = Random.value > 0.5f;
        GameManager.Instance.SetTurn(playerStarts ? Turn.Player : Turn.Enemy);

    }

}

