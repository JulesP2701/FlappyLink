using UnityEngine;

public class PillarScoreScript : MonoBehaviour
{
	private bool scored = false;

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.CompareTag("Player") && !scored)
		{
			GameObject.FindAnyObjectByType<ScoreScript>().AddScore();
			scored = true;
		}
	}
}