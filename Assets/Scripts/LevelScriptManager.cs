using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // 👈 this line is crucial!

public class LevelManagerScript : MonoBehaviour
{
    public int enemies = 5;          // number of enemies in the scene
    public Text enemiesText;         // reference to the UI Text label

    void Awake()
    {
        enemiesText.text = "Enemies Remaining: " + enemies.ToString();
        Enemy.OnEnemyKilled += EnemyKilled;  // subscribe to the event
    }

    void EnemyKilled()
    {
        enemies--;
        enemiesText.text = "Enemies Remaining: " + enemies.ToString();
    }
}
