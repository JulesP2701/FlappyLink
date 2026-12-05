using UnityEngine;

public class GameOverScript : MonoBehaviour
{
	public GameObject gameOverPanel;

	void Start()
	{
		gameOverPanel.SetActive(false);
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.gameObject.CompareTag("Pillar"))
		{
			gameOverPanel.SetActive(true);
			Time.timeScale = 0f;
		}
	}
}