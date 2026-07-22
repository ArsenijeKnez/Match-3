using UnityEngine;

public class Gem : MonoBehaviour
{
    public int x;
    public int y;
    public GemType type;

    private Vector3 targetPosition;
    private float moveSpeed = 8f;

    private bool isSelected = false;
    private Vector3 normalScale;
    private Vector3 selectedScale;

    private void Start()
    {
        normalScale = transform.localScale;
        selectedScale = normalScale * 1.2f;
    }

    public void SetTargetPosition(Vector3 target)
    {
        targetPosition = target;
    }

    void Update()
    {
        if ((transform.position - targetPosition).sqrMagnitude > 0.001f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        }
    }

    public void SetGridPosition(int newX, int newY)
    {
        x = newX;
        y = newY;
    }

    void OnMouseDown()
    {
        GridManager.Instance.SelectGem(this);
    }

    public void Select()
    {
        isSelected = true;
        transform.localScale = selectedScale;
    }

    public void Deselect()
    {
        isSelected = false;
        transform.localScale = normalScale;
    }

    public bool IsSelected()
    {
        return isSelected;
    }
}
