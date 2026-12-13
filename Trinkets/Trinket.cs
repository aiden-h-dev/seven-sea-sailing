using UnityEngine;

[CreateAssetMenu(fileName = "Trinket", menuName = "Scriptable Objects/Trinket")]
public class Trinket : ScriptableObject
{
    public Sprite image;
    public string name;
    public string description;
    public int id;
}
