using UnityEngine;

public class EnemyInfo : MonoBehaviour
{
    [SerializeField] private string enemyName = "NORMAL";

    public string EnemyName => enemyName;
}
