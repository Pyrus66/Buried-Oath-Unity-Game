using UnityEngine;

public class ConsumableItem : Item
{
    [SerializeField]
    int maxCount;
    public int MaxCount
    {
        get
        {
            return maxCount;
        }
        set
        {
            if (value >= 1)
            {
                maxCount = value;
            }
        }
    }
    [SerializeField]
    int count;
    public int Count
    {
        get
        {
            return count;
        }
        set
        {
            count = Mathf.Clamp(value, 0, maxCount);
        }
    }

}
