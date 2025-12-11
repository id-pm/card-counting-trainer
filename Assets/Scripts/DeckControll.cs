using Assets.Scripts;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DeckControll : MonoBehaviour
{
    [SerializeField] GameObject Plane;
    [SerializeField] GameObject Card;
    [SerializeField] TextMeshProUGUI countCard;

    private static DeckControll dc;
    static List<CardItem> TheDeck = new();
    public static float moveSpeed = 9f;

    private void Start()
    {
        dc = GameController.GetSingleTone(dc, this);
        GenerateDeck();
    }
    
    public static void GenerateDeck() 
    {
        TheDeck = GenerateRandomList();
        dc.countCard.text = TheDeck.Count.ToString();
        foreach (Transform child in dc.transform)
        {
            Destroy(child.gameObject);
        }
        Audio.PlaySound(0);
        for (int i = 4; i >= 0; i--)
        {
            GameObject duplicatedObject = Instantiate(dc.Card);
            duplicatedObject.transform.SetParent(dc.transform);
            duplicatedObject.transform.localPosition = new Vector3(0, 10 * i);
        }
        dc.countCard.text = TheDeck.Count.ToString();
    }
    
    
    public void TakeCard()
    {
        if (TheDeck.Count == 0)
        {
            GenerateDeck();
        }
        CardItem card = TheDeck[0];
        TheDeck.RemoveAt(0);
        CountingController.Counting(card);
        countCard.text = TheDeck.Count.ToString(); 
        Transform lastCard;
        if(TheDeck.Count >= 5 )
        {
            lastCard = DuplicateLastChildObject();
        }
        else
        {
            lastCard = transform.GetChild(transform.childCount - 1);
            lastCard.transform.parent = Plane.transform;
        }
        int index = card.Value * 4 - 3 + card.Suit;
        lastCard.GetComponent<CardController>().index = index;
        Audio.PlaySound(1, .8f, 1.5f);
        StartCoroutine(MoveToTarget(lastCard));
        lastCard.GetComponent<Animator>().Play("Rotate");
    }
    private Transform DuplicateLastChildObject()
    {
        Transform lastChild = transform.GetChild(transform.childCount - 1);
        GameObject duplicatedObject = Instantiate(lastChild.gameObject);
        duplicatedObject.transform.SetParent(Plane.transform);
        duplicatedObject.transform.position = lastChild.position;
        return duplicatedObject.transform;
    }
    static List<CardItem> GenerateRandomList()
    {
        int count = UICounter.Value;
        if(count < 1) count = 1;
        List<CardItem> resultList = new();
        for (int g  = 0; g < count; g++)
        {
            for (int i = 1; i <= 13; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    resultList.Add(new CardItem(i,j));
                }
            }
        }
        ShuffleList(resultList);
        return resultList;
    }
    static void ShuffleList<T>(List<T> list)
    {
        int n = list.Count;
        System.Random rng = new System.Random();

        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            (list[n], list[k]) = (list[k], list[n]);
        }
    }

    public IEnumerator MoveToTarget(Transform transform)
    {
        Vector3 localTargetPosition = GetPosition();
        while (transform != null && Vector3.Distance(transform.localPosition, localTargetPosition) > 0.01f)
        {
            try
            {
                transform.localPosition = Vector3.Lerp(transform.localPosition, localTargetPosition, moveSpeed * Time.deltaTime);
            }
            catch { }

            yield return null;
        }
        if (transform != null)
        {
            transform.localPosition = localTargetPosition;
        }
    }
    private Vector3 GetPosition()
    {
        int childCount = Plane.transform.childCount;
        int row = (childCount - 1) / 3;
        int col = (childCount - 1) % 3;

        if(row < 5)
        {
            Plane.transform.localPosition = new Vector3(-25.0f * row, -500f);
        }

        float x = -150.0f + 50.0f * row, 
            y = 100.0f - 100.0f * row;
        return new Vector3(x + 150.0f * col, y + 100.0f * col);
    }
}
