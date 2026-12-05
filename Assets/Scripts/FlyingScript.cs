using UnityEngine;

public class FlyingScript : MonoBehaviour
{
	public float Speed = 2f;
    private Rigidbody2D FlyingLink;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
        FlyingLink = GetComponent<Rigidbody2D>();
	}

    // Update is called once per frame
    void FixedUpdate()
    {
		if(Input.GetKey(KeyCode.Space))
		{
			FlyingLink.linearVelocityY += Speed;
			

		}

	}
}
