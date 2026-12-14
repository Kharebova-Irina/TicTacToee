using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class TicTacToee : MonoBehaviour
{
    public Button[] cells;
    public TMP_Text statusText;

    private string[] board = Enumerable.Repeat("", 9).ToArray();
    private bool isXTurn = true;
    private bool gameOver = false;

    void Start()
    {
        for (int i = 0; i < cells.Length; i++)
        {
            int index = i;
            cells[i].onClick.AddListener(() => MakeMove(index));
        }
        statusText.text = "Ход: X";
    }

    void MakeMove(int index)
{
    Debug.Log("=== НАЧАЛО MakeMove, индекс: " + index + " ===");
    
    // Проверяем, не окончена ли игра
    if (gameOver)
    {
        Debug.Log("Выход: игра уже окончена");
        return;
    }
    
    // Проверяем, не занята ли клетка
    if (board[index] != "")
    {
        Debug.Log("Выход: клетка " + index + " уже занята (" + board[index] + ")");
        return;
    }
    
    Debug.Log("Клетка свободна, ставим фигуру");
    
    // Ставим X или O
    board[index] = isXTurn ? "X" : "O";
    Debug.Log("В массив board[" + index + "] записали: " + board[index]);
    
    // Ищем текст внутри кнопки
    Debug.Log("Ищем TextMeshPro в кнопке " + index + "...");
    var textComponent = cells[index].GetComponentInChildren<TMP_Text>();
    
    if (textComponent == null)
    {
        Debug.LogError("❌ НЕ НАЙДЕН TextMeshPro в клетке " + index + "!");
        Debug.LogError("Проверь, что внутри кнопки " + cells[index].name + " есть дочерний объект Text (TMP)");
        return;
    }
    
    Debug.Log("✅ TextMeshPro найден: " + textComponent.name);
    Debug.Log("Текущий текст: '" + textComponent.text + "'");
    
    // Меняем текст
    textComponent.text = board[index];
    Debug.Log("✅ Текст изменён на: '" + textComponent.text + "'");
    
    // Проверяем победу
    if (CheckWin(board[index]))
    {
        statusText.text = "Победили " + board[index] + "!";
        gameOver = true;
        Debug.Log("🏆 Победа: " + board[index]);
    }
    else if (!board.Contains(""))
    {
        statusText.text = "Ничья!";
        gameOver = true;
        Debug.Log("🤝 Ничья");
    }
    else
    {
        isXTurn = !isXTurn;
        statusText.text = "Ход: " + (isXTurn ? "X" : "O");
        Debug.Log("➡️ Следующий ход: " + (isXTurn ? "X" : "O"));
    }
    
    Debug.Log("=== КОНЕЦ MakeMove ===");
}

    bool CheckWin(string player)
    {
        int[][] wins = {
            new[]{0,1,2}, new[]{3,4,5}, new[]{6,7,8},
            new[]{0,3,6}, new[]{1,4,7}, new[]{2,5,8},
            new[]{0,4,8}, new[]{2,4,6}
        };
        foreach (var w in wins)
            if (board[w[0]] == player && board[w[1]] == player && board[w[2]] == player)
                return true;
        return false;
    }

    public void ResetGame()
    {
        board = Enumerable.Repeat("", 9).ToArray();
        isXTurn = true;
        gameOver = false;
        statusText.text = "Ход: X";
        foreach (var c in cells)
            c.GetComponentInChildren<TMP_Text>().text = "";
    }
}