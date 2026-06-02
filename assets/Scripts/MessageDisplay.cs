using UnityEngine;
using TMPro;
using System.Collections;
using System;

public class MessageDisplay : MonoBehaviour
{
    public TMP_Text text;
    public GameObject box;
    public float typeSpeed = 10f;

    private Queue messages = new();
    private bool typing = false;

    void Update()
    {
        if (messages.Count != 0 && !typing)
        {
            typing = true;
            Display(messages.Dequeue().ToString());
        }
    }

    public void Add(string message)
    {
        messages.Enqueue(message);
    }

    private void Display(string message)
    {
        box.SetActive(true);
        text.gameObject.SetActive(true);
        StartCoroutine(Type(message));
    }

    IEnumerator Type(string message)
    {
        string displayed = "";
        foreach (char c in message)
        {
            displayed += c;
            text.text = displayed;
            if (c != ' ')
            {
                yield return new WaitForSeconds(1/typeSpeed);
            }
        }
        yield return new WaitForSeconds(2);
        box.SetActive(false);
        text.gameObject.SetActive(false);
        typing = false;
    }
}
