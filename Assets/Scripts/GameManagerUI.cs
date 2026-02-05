using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance;

    public GameObject battleUI;     
    public Text roundText;       

    public Transform enemyCardDisplayPanel;
    public GameObject cardPrefab;

    public Slider enemyHealthBar;
    public Slider enemyShieldBar;
    public Text enemyHealthText;
    public Text enemyShieldText;

    private void Awake()
    {
        Instance = this;
    }

    public void ShowRoundText(string text)
    {
        roundText.gameObject.SetActive(true);
        roundText.text = text;

        StartCoroutine(HideRoundTextAfterSeconds(2f));
    }

    IEnumerator HideRoundTextAfterSeconds(float time)
    {
        yield return new WaitForSeconds(time);
        roundText.gameObject.SetActive(false);
    }

    public void ShowBattleUI(bool state)
    {
        battleUI.SetActive(state);
    }

    public void ShowEnemyCard(CardData cardData)
    {
        GameObject cardObj = Instantiate(cardPrefab, enemyCardDisplayPanel);
        cardObj.GetComponent<CardUI>().Setup(cardData);

        Text effectText = cardObj.transform.Find("EffectText").GetComponent<Text>();

        switch (cardData.cardType)
        {
            case CardType.Attack:
                effectText.text = "-" + cardData.amount + " Attack";
                effectText.color = Color.red;
                break;
            case CardType.Defense:
                effectText.text = "+" + cardData.amount + " Shield";
                effectText.color = Color.gray;
                break;
            case CardType.Heal:
                effectText.text = "+" + cardData.amount + " HP";
                effectText.color = Color.green;
                break;
        }

        Destroy(cardObj, 2f);
    }
}
