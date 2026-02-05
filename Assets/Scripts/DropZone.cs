// DropZone.cs
// =============================
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class DropZone : MonoBehaviour, IDropHandler
{
    public enum ZoneType { Player, Enemy }
    public ZoneType zoneType;

    public void OnDrop(PointerEventData eventData)
    {
        CardDragHandler draggedCard = eventData.pointerDrag.GetComponent<CardDragHandler>();
        if (draggedCard == null) return;

        CardData card = draggedCard.cardData;

        bool isEnemyZone = (this.tag == "EnemyZone");
        bool isPlayerZone = (this.tag == "PlayerZone");

        if (card.cardType == CardType.Attack)
        {
            if (isEnemyZone)
            {
                GameManager.Instance.ApplyCardToEnemy(card);
                Destroy(draggedCard.gameObject);
                StartCoroutine(DelayedCheck());
            }
            else
            {
                Debug.Log("Attack kartý sadece düþmana atýlabilir!");
            }
        }
        else if (card.cardType == CardType.Defense || card.cardType == CardType.Heal)
        {
            if (isPlayerZone)
            {
                GameManager.Instance.ApplyCardToPlayer(card);
                Destroy(draggedCard.gameObject);
                StartCoroutine(DelayedCheck());
            }
            else
            {
                Debug.Log("Heal ve Defense kartlarý sadece kendi bölgenize atýlabilir!");
            }
        }
    }

    IEnumerator DelayedCheck()
    {
        yield return new WaitForEndOfFrame();
        GameManager.Instance.CheckForExtraCards();
    }


}