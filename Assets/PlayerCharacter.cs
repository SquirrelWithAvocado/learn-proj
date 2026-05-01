using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    private int health;
    
    void Start()
    {
        health = 5;    
    }

    public void Hurt()
    {
        health -= 1;
        Debug.Log($"Health: {health}");
    }
}
