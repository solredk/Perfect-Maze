using TMPro;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    [SerializeField] TMP_InputField inputField;
    [SerializeField] private int minValue = 10;
    [SerializeField] private int maxValue = 250;
    [SerializeField] MazeUIController mazeUIController;

    private void Start()
    {
        inputField.onEndEdit.AddListener(ClampInput);
    }

    private void ClampInput(string input)
    {
        if (int.TryParse(input, out int value))
        {
            value = Mathf.Clamp(value, minValue, maxValue);
            inputField.text = value.ToString();
        }
        else
        {
            inputField.text = minValue.ToString();
        }
        int clampedValue = int.Parse(inputField.text);
        mazeUIController.GenerateNewMaze(clampedValue);
    }

}
