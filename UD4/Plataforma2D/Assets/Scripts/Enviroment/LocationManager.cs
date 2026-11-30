using System.Collections;
using UnityEngine;

public class LocationManager : MonoBehaviour
{
    [SerializeField]
    GameObject[] locationPoints;

    [SerializeField]
    GameObject currentPoint;

    [SerializeField]
    float dotBlinkSpeed = .75f;

    void Start() {
        StartCoroutine(DotAnimator());
    }

    void Update()
    {
        currentPoint.transform.position = locationPoints[GameManager.Instance.GetCurrentLevel() - 1].transform.position;
    }

    private IEnumerator DotAnimator() {
        while(true){
            currentPoint.SetActive(false);
            yield return new WaitForSeconds(dotBlinkSpeed);
            currentPoint.SetActive(true);
            yield return new WaitForSeconds(dotBlinkSpeed);
        }
    } 
}
