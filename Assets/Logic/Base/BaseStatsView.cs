using TMPro;
using UnityEngine;

public class BaseStatsView : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;

    public void ShowValue(int value)
    {
        _text.text = value.ToString();
    }
}