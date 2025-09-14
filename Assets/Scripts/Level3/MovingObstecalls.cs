using UnityEngine;

public class MovingObstecalls : MonoBehaviour
{


    public Transform[] obstacles;

    public float moveRange = 3f;

    public float moveSpeedmin = 1f;
    public float moveSpeedMax = 5f;


 private ObstacleData[] obstacleDataArray;
    private void Awake()
    {
        obstacleDataArray = new ObstacleData[obstacles.Length];

        for (int i = 0; i < obstacles.Length; i++)
        {
            obstacleDataArray[i] = new ObstacleData()
            {
                startPos = obstacles[i].position,
                targetOffset = Random.Range(-moveRange, moveRange),
                speed = Random.Range(moveSpeedmin, moveSpeedMax)
            };
        }
    }
    private void Update()
    {
        for (int i = 0; i < obstacles.Length; i++)
        {
            if (obstacles[i] == null) continue;

            var data = obstacleDataArray[i];
            float x = Mathf.PingPong(Time.time * data.speed, Mathf.Abs(data.targetOffset) * 2) - Mathf.Abs(data.targetOffset);
            obstacles[i].position = new Vector3(data.startPos.x + x, data.startPos.y, data.startPos.z);
        }


    }
    struct ObstacleData
    {
        public Vector3 startPos;
        public float targetOffset;
        public float speed;



    }
}
