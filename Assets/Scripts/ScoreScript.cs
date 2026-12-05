using UnityEngine;
using TMPro;

public class ScoreScript : MonoBehaviour
{
	private int score = 0;
	public TMP_Text scoreText;

	public void AddScore()
	{
		score++;
		scoreText.text = score.ToString();
	}
}