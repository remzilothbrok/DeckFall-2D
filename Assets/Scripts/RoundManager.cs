// RoundManager.cs
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class RoundManager : MonoBehaviour
{
    public static RoundManager Instance;
    public bool SkipNextEnemyTurn = false;

    private void Awake()
    {
        Instance = this;
    }

    public IEnumerator StartNewRound()
    {
        GameManager.Instance.ClearCards(); 
        GameManager.Instance.GiveRandomCards(3);
        yield return new WaitForSeconds(1f);

        bool playerStarts = Random.value > 0.5f;
        GameManager.Instance.SetTurn(playerStarts ? Turn.Player : Turn.Enemy);
    }


    public void EndTurn()
    {
        GameManager.Instance.CheckForExtraCards();
        GameManager.Instance.player.TickShieldTurn();
        GameManager.Instance.enemy.TickShieldTurn();

        if (GameManager.Instance.CurrentTurn == Turn.Player)
        {
            if (SkipNextEnemyTurn)
            {
                SkipNextEnemyTurn = false;
                Debug.Log("Enemy turn skipped due to Mute!");
                GameManager.Instance.SetTurn(Turn.Player);
            }
            else
            {
                GameManager.Instance.SetTurn(Turn.Player);
            }
        }
        else
        {
            GameManager.Instance.SetTurn(Turn.Player);
        }
    }

    public void EndRound()
    {
        StartCoroutine(StartNewRound());
    }
}
