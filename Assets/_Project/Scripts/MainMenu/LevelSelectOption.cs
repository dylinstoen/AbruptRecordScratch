using UnityEngine;
using UnityEngine.UI;

public class LevelSelectOption : MonoBehaviour
{
    [SerializeField] private int levelNumber;
    [SerializeField] private Button button;

    public int LevelNumber => levelNumber;

    public void SetPlayable(bool playable) {
        button.interactable = playable;
    }
}
