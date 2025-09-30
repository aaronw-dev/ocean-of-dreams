using UnityEngine;

[CreateAssetMenu(fileName = "New Cargo", menuName = "Cargo")]
public class Cargo : ScriptableObject
{
    public GameObject prefab;
    public GameObject boatPrefab;
    public float boatOffset;
    public Sprite sprite;
    public int pointsOnCollect = 10;
}