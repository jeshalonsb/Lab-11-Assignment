using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class LoginQueue : MonoBehaviour
{
    private static readonly string[] firstnames =
    {
        "Carol", "Adam", "Maria", "John", "Leila", "Chris", "Nina", "David",
        "Sophia", "Liam", "Olivia", "Noah", "Emma", "Ava", "Ethan", "Mason",
        "Isabella", "Lucas", "Mia", "Logan", "Amelia", "Elijah", "Harper",
        "James", "Evelyn"
    };

    private static readonly string[] lastinitial =
    {
         "A","B","C","D","E","F","G","H","I","J","K","L","M",
        "N","O","P","Q","R","S","T","U","V","W","X","Y","Z"
    };

    private Queue<string> loginQueue = new Queue<string>();

    private void Start()
    {
        int initialcount = Random.Range(4, 7);

        for (int i = 0; i < initialcount; i++)
        {
            loginQueue.Enqueue(GetRandomPlayerName());
        }

        List<string> queueList = loginQueue.ToList();
        Debug.Log($"Initial login queue created. There are {queueList.Count} players in the queue: {string.Join(", ", queueList)}");

        StartCoroutine(AddPlayerRoutine());
        StartCoroutine(LoginPlayerRoutine());
    }

    string GetRandomPlayerName()
    {
        string first = firstnames[Random.Range(0, firstnames.Length)];
        string initial = lastinitial[Random.Range(0, lastinitial.Length)];

        return $"{first} {initial}";
    }
    
    IEnumerator AddPlayerRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(2.5f, 2.5f));

            string newPlayer = GetRandomPlayerName();
            loginQueue.Enqueue(newPlayer);

            Debug.Log($"{newPlayer} is trying to login and added to the login queue.");
        }
    }

    IEnumerator LoginPlayerRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(4f, 6f));

            if(loginQueue.Count > 0)
            {
                string player = loginQueue.Dequeue();
                Debug.Log($"{player} is now inside the game.");
            }
            else
            {
                Debug.Log("Login server is idle. No players are waiting.");
            }
        }
    }
}
