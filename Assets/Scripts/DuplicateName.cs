using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DuplicateName : MonoBehaviour
{
    private static readonly string[] firstnames =
    {
        "Carol", "Adam", "Maria", "John", "Leila", "Chris", "Nina", "David",
        "Sophia", "Liam", "Olivia", "Noah", "Emma", "Ava", "Ethan", "Mason",
        "Isabella", "Lucas", "Mia", "Logan", "Amelia", "Elijah", "Harper",
        "James", "Evelyn"
    };

    private void Start()
    {
        List<string> nameList = new List<string>();

        for (int i = 0; i < 15; i++)
        {
            string randomName = firstnames[Random.Range(0, firstnames.Length)];
            nameList.Add(randomName);
        }
        Debug.Log("Created the name array: " + string.Join(", ", nameList));

        HashSet<string> seen = new HashSet<string>();
        HashSet<string> duplicates = new HashSet<string>();

        foreach (string name in nameList)
        {
            if (!seen.Add(name))
            {
                duplicates.Add(name);
            }
        }

        if(duplicates.Count > 0)
        {
            Debug.Log("The array has duplicate names: " + string.Join(", ", duplicates));
        }
        else
        {
            Debug.Log("The array has no duplicate names");
        }
    }
}
