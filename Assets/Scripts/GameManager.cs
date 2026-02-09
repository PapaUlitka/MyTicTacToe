using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Button[] buttons;
    private string m_currentPlayer = "X";
    private string[] m_board = new string[9];
    private bool m_gameOver = false;

    private void Start()
    {
        for (int i = 0; i < m_board.Length; i++)
        {
            m_board[i] = "";
        }
    }

    private void OnButtonClick(int index)
    {
        if (m_gameOver || m_board[index] != "") return;

        m_board[index] = m_currentPlayer;

        TMP_Text text = buttons[index].GetComponentInChildren<TMP_Text>();
        if (text != null)
            text.text = m_currentPlayer;

        if (CheckWinner())
        {
            Debug.Log(m_currentPlayer + " wins!");
            m_gameOver = true;
            return;
        }

        if (IsDraw())
        {
            Debug.Log("Draw!");
            m_gameOver = true;
            return;
        }

        m_currentPlayer = m_currentPlayer == "X" ? "O" : "X";
    }

    private bool CheckWinner()
    {
        int[,] winPatterns = new int[,]
        {
            {0,1,2}, {3,4,5}, {6,7,8},
            {0,3,6}, {1,4,7}, {2,5,8},
            {0,4,8}, {2,4,6}
        };

        for (int i = 0; i < 8; i++)
        {
            if (m_board[winPatterns[i, 0]] != "" && m_board[winPatterns[i, 0]] == m_board[winPatterns[i, 1]] && m_board[winPatterns[i, 1]] == m_board[winPatterns[i, 2]])
            {
                return true;
            }
        }

        return false;
    }

    private bool IsDraw()
    {
        foreach (string cell in m_board)
            if (cell == "") return false;

        return true;
    }
}
