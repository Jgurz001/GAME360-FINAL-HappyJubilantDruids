using UnityEngine;

// REFERENCE: https://www.youtube.com/watch?v=7fdSYc8WElo
public class SpinningPlatforms : MonoBehaviour
{

    public float rotationSpeed;
    public GameObject pivotObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.RotateAround(pivotObject.transform.position, new Vector3(0, 1, 0), rotationSpeed * Time.deltaTime);
    }
}
