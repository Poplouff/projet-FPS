using UnityEngine;
using TMPro;

public class AddScore : MonoBehaviour
{
    public TextMeshProUGUI score;
    int value = 0;
    public void AddScoreTxt()
    {
        value += 100;
        score.text = $"vous avez touché : {value}";
    }
}
