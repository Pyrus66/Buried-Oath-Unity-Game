using System;
using UnityEngine;

[Serializable]
public class Item : MonoBehaviour
{
    [Header("Item info")]
    [SerializeField] protected string nameItem;
    [SerializeField] protected float weight; 
    public float Weight
    {
        get
        {
            return weight;
        }
        set
        {
            if (value >= 0)
            {
                weight = value;
            }
        }
    }
    [SerializeField] protected string description;
    [SerializeField] protected float value;

    public virtual string Opis()
    {
        return $"{nameItem}\nWaga: {weight},\nWartoœæ: {value}";
    }
}

