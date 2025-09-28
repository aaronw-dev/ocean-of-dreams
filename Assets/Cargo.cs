using UnityEngine;

[CreateAssetMenu(fileName = "New Cargo", menuName = "Cargo")]
public class Cargo : ScriptableObject
{
    [Header("Cargo Properties")]
    public GameObject prefab;
    public Sprite sprite;
    public int pointsOnCollect = 10;
}