using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SwipeHandlerOnUI : MonoBehaviour
{
    [SerializeField] GameObject TouchPlane;
    [SerializeField] GameObject DiscardPile;
    [SerializeField] GameObject CardPrefab;
    [SerializeField] Button ButtonCards;
    [SerializeField] float delta = 90f;

    private Vector2 fingerDownPosition;
    private Vector2 fingerUpPosition;

    public float swipeThreshold = 50f;

    public delegate void SwipeAction();
    public static event SwipeAction OnSwipeLeft;
    private static SwipeHandlerOnUI sh;
    private static bool isCanSwipe = true;
    private void Start()
    {
        sh = GameController.GetSingleTone(sh, this);
        GenerateDiscardPile();
    }
    public void GetSwipe()
    {
        OnSwipeLeft += PutOut;
    }
    public void PutOut()
    {
        CountingController.ZeroTable();
        GetOffButton();
        StopAllCoroutines();
        Audio.PlaySound(2, .7f, 1.5f);
        StartCoroutine(MoveToTarget(TouchPlane.transform));
        CountingController.DiscardInAllMethods();
    }
    public static void PutTheCards()
    {
        sh.PutOut();
    }
    public static void GetOffButton()
    {
        sh.ButtonCards.enabled = false;
        isCanSwipe = false;
    }
    public IEnumerator MoveToTarget(Transform transform)
    {
        Vector3 vector2 = transform.localPosition;
        Vector3 vector = new(-1000.0f, 200.0f);
        while (Vector3.Distance(transform.localPosition, vector) > 0.01f)
        {
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, vector, delta * Time.deltaTime);
            yield return null;
        }
        foreach (Transform child in TouchPlane.transform)
        {
            InDiscard(child.GetComponent<Image>().sprite);
            Destroy(child.gameObject);
        }
        transform.localPosition = vector2;
        ButtonCards.enabled = true;
        isCanSwipe = true;
    }
    private void InDiscard(Sprite sprite)
    {
        string input = sprite.name;

        if (!string.IsNullOrEmpty(input))
        {
            string withoutLastChar = input.Remove(input.Length - 1);
            char lastChar = input[input.Length - 1];
            int index2 = -1;
            if(withoutLastChar == "T")
                withoutLastChar = "1";
            if(withoutLastChar == "J")
                withoutLastChar = "11";
            if (withoutLastChar == "Q")
                withoutLastChar = "12";
            if (withoutLastChar == "K")
                withoutLastChar = "13";
            if (!int.TryParse(withoutLastChar, out int index)) Debug.LogError("GG");
            index -= 1; 
            if (lastChar == 'B')
                index2 = 8;
            if(lastChar == 'C')
                index2 = 6;
            if (lastChar == 'K')
                index2 = 7;
            if (lastChar == 'P')
                index2 = 5;
            DiscardPile.transform.GetChild(index).GetChild(0).GetComponent<Image>().sprite = sprite;
            TextMeshProUGUI meshText = DiscardPile.transform.GetChild(index).GetChild(index2).GetComponent<TextMeshProUGUI>();
            int gg = int.Parse(meshText.text);
            meshText.text = (++gg).ToString();
        }
        
        //GameObject duplicatedObject = Instantiate(CardPrefab);
        //duplicatedObject.transform.SetParent(DiscardPile.transform);
        //duplicatedObject.GetComponent<Image>().sprite = sprite;
        //duplicatedObject.transform.localPosition = new Vector3(-60.0f, 900);
        //return duplicatedObject.transform;
    }
    void GenerateDiscardPile()
    {
        for(int i = 0; i < 13; i++)
        {
            GameObject duplicatedObject = Instantiate(CardPrefab);
            duplicatedObject.transform.localPosition = new Vector3(-280.0f, 2000.0f - 300f * i, 0.0f);
            duplicatedObject.transform.SetParent(DiscardPile.transform);
            string value = (i+1).ToString();
            if(i+1 == 1)
            {
                value = "T";
            }
            if(i+1 == 11)
            {
                value = "J";
            }
            if(i+1 == 12)
            {
                value = "Q";
            }
            if( i+1 == 13)
            {
                value = "K";
            }
            duplicatedObject.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = $"{value}♠";
            duplicatedObject.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = $"{value}♥";
            duplicatedObject.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = $"{value}♣";
            duplicatedObject.transform.GetChild(4).GetComponent<TextMeshProUGUI>().text = $"{value}♦";
        }
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        fingerDownPosition = eventData.position;
        fingerUpPosition = eventData.position;
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        fingerUpPosition = eventData.position;
        CheckSwipe();
    }

    void Update()
    {
        if (!isCanSwipe) return;
        // Добавим проверку свайпа также в Update, чтобы поддерживать мышь в редакторе Unity
        if (Input.GetMouseButtonDown(0))
        {
            fingerDownPosition = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            fingerUpPosition = Input.mousePosition;
            CheckSwipe();
        }
    }

    void CheckSwipe()
    {
        // Определение направления свайпа по горизонтали
        float swipeDeltaX = fingerUpPosition.x - fingerDownPosition.x;
        float swipeDeltaY = fingerUpPosition.y - fingerDownPosition.y;

        // Если свайп был достаточно длинным
        if (Mathf.Abs(swipeDeltaX) > swipeThreshold)
        {
            if (swipeDeltaX < 0) // Свайп влево
            {
                OnSwipeLeft?.Invoke();
                OnSwipeLeft = null;
            }
        }
    }
}