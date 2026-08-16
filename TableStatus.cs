// TableStatus.cs
// Har bir stolga qo'yiladigan kichik komponent — band yoki bo'sh ekanini bildiradi.

using UnityEngine;

public class TableStatus : MonoBehaviour
{
    public bool IsOccupied { get; private set; }

    public void SetOccupied(bool occupied)
    {
        IsOccupied = occupied;
    }
}
