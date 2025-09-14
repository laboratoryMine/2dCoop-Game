using System.Collections;
using UnityEngine;

public class AppleManager : MonoBehaviour
{
    public Transform[] appleSpawnP;

    public GameObject[] apple;

    public float minTime;
    public float maxTime;

    private void Start()
    {
        StartCoroutine(AppleSPawner());
    }
    IEnumerator AppleSPawner()
    {
        while (true)
        {
            Transform spawnPoint = appleSpawnP[Random.Range(0, appleSpawnP.Length)];

            GameObject fruitpre = apple[ Random.Range(0, apple.Length)];
            GameObject fruitClone = Instantiate(fruitpre, spawnPoint.position, Quaternion.identity);

       

            Destroy(fruitClone, 8f);
            float waitTime = Random.Range(minTime, maxTime);
            yield return new WaitForSeconds(waitTime);

        }

    }



}
