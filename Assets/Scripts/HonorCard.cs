using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AutoCardGame : MonoBehaviour
{
    private List<string> deck = new List<string>();
    private List<string> hand = new List<string>();

    
    private string[] suits = { "\u2660", "\u2663", "\u2665", "\u2666" };
    private string[] ranks = { "K", "Q", "J", "A" };

    void Start()
    {
        CreateAndShuffleDeck();
        DealOpeningHand();
        PlayGame();
    }

    void CreateAndShuffleDeck()
    {
        foreach (string suit in suits)
        {
            foreach (string rank in ranks)
            {
                deck.Add(rank + suit);
            }
        }

       deck = deck.OrderBy(x => Random.value).ToList();
    }

    void DealOpeningHand()
    {
        for (int i = 0; i < 4; i++)
        {
            hand.Add(DrawCard());
        }

        Debug.Log("My hand is: " + string.Join(", ", hand) + ".");
    }

    void PlayGame()
    {
        while (true)
        {
            
            if (IsWinningHand())
            {
                Debug.Log("My hand is: " + string.Join(", ", hand) + ". I won");
                break;
            }

            if (deck.Count == 0)
            {
                Debug.Log("The deck is empty. The game is lost.");
                break;
            }

            
            int discardIndex = Random.Range(0, hand.Count);
            string discardedCard = hand[discardIndex];
            hand.RemoveAt(discardIndex);

            
            string drawnCard = DrawCard();
            hand.Add(drawnCard);

            
            if (IsWinningHand())
            {
                Debug.Log($"I discarded {discardedCard} and drew {drawnCard}. My hand is: {string.Join(", ", hand)}. I won :).");
                break;
            }
            else
            {
                Debug.Log($"I discarded {discardedCard} and drew {drawnCard}. My hand is: {string.Join(", ", hand)}. I lost :( and ill try again");
            }
        }
    }

    string DrawCard()
    {
        string card = deck[0];
        deck.RemoveAt(0);
        return card;
    }

    bool IsWinningHand()
    {
        
        var suitGroups = hand
            .Select(card => card.Substring(card.Length - 1))
            .GroupBy(suit => suit);

        
        return suitGroups.Any(group => group.Count() >= 3);
    }
}