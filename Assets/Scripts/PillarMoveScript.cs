using UnityEngine;

public class PillarMoveScript : MonoBehaviour
{

    int moveSpeed = 5;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
 
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.left * (moveSpeed * Time.deltaTime);
		if (transform.position.x < -8.5)
		{
			Destroy(gameObject);
		}
	}
}
