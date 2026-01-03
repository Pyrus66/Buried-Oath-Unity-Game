using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UsePotion : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] Sprite fullPotion;
    [SerializeField] Sprite emptyPotion;
    [SerializeField] TextMeshProUGUI text;   
    public void UpdateCount(int count)
    {
        text.text = $"x {count}";
        if (count <= 0)
        {
            image.sprite = emptyPotion;
        }
        else
        {
            image.sprite = fullPotion;
        }
    }
}
