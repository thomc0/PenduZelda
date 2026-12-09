using System.Collections.Generic;
using UnityEngine;

public class WordToFind : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame

    public string secretWord = "Link";
    public string wordSeen = new string('_', secretWord.Length);
    void Update()
    {
        
    }
}
