using System.Collections;
using UnityEngine;

public class OpenDiscardPine : MonoBehaviour
{
    private Vector3 lastMousePosition;
    private bool isDragging = false;
    [SerializeField] float moveSpeed = 3f;

    void Update()
    {
        if (isDragging)
        {
            Vector3 delta = Camera.main.ScreenToWorldPoint(Input.mousePosition) - lastMousePosition;
            if((transform.position.x + delta.x * moveSpeed) < 200.0f)
                transform.position += new Vector3(delta.x * moveSpeed, 0, 0);
        }

        lastMousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }

    public void OnDown()
    {
        lastMousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        isDragging = true;
    }

    public void OnUp()
    {
        StartCoroutine(MoveToTarget(transform.position.x > 0f));
        isDragging = false;
    }
    public void Open()
    {
        StartCoroutine(MoveToTarget(true));
    }
    public IEnumerator MoveToTarget(bool open)
    {
        Vector3 targetPosition = new Vector3(open ? 200f : -200f, transform.position.y, transform.position.z);
        while (transform != null && Vector3.Distance(transform.position, targetPosition) > 0.01f)
        {
            try
            {
                transform.position = Vector3.Lerp(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            }
            catch { }

            yield return null;
        }

        if (transform != null)
        {
            transform.position = targetPosition;
        }
    }
}
