// CardUI.cs
// =============================
using UnityEngine;
using UnityEngine.UI;

public class CardUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Image cardImage;
    public Text cardNameText;
    public Text amountText;

    private CardData cardData;

    public void Setup(CardData data)
    {
        cardData = data;

        if (cardImage != null)
            cardImage.sprite = data.cardImage;

        if (cardNameText != null)
            cardNameText.text = data.cardName;

        if (amountText != null)
            amountText.text = data.amount.ToString();
    }

    public CardData GetCardData()
    {
        return cardData;
    }
}
