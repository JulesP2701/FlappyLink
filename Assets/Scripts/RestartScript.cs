using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartScript : MonoBehaviour
{
	public void RestartGame()
	{
		Time.timeScale = 1f;

		SceneManager.LoadScene(
			SceneManager.GetActiveScene().buildIndex
		);
	}
}