using UnityEngine;
using TMPro;

public class GameHandler : MonoBehaviour
{
    //временное отражение кубика текстом
    public TMP_Text Die1;
    public TMP_Text Die2;
    public TMP_Text Rerolls;
    public TMP_Text TurnTx;
    public Board board;
    public int Turn = -1;
    public int PlayerNumber;
    public int ReRoll;
    void Start()
    {
        
    }

    void Update()
    {
        Die1.text = a.ToString();
        Die2.text = b.ToString();
        Rerolls.text = "Rerolls: " + ReRoll.ToString();
    }

    //функция которая вызывается по нажатию кнопки roll
    public int a, b;
    bool movable;
    public void Roll()
    {
        movable = false;
        for (int i = 0; i < board.Pieces.Length; i++)
        {
            if (board.Pieces[i].GetComponent<Piece>().PlayerIndex == Turn % PlayerNumber && !board.Pieces[i].GetComponent<Piece>().Nested && !board.Pieces[i].GetComponent<Piece>().imprisoned && !!board.Pieces[i].GetComponent<Piece>().Homed)
            {
                for (int j = board.Pieces[i].GetComponent<Piece>().CurCell.GetComponent<Cell>().Index; j < board.Pieces[i].GetComponent<Piece>().CurCell.GetComponent<Cell>().Index + Mathf.Min(Mathf.Max(a, 1), Mathf.Max(b, 1)); j++)
                {
                    if (board.Cells[j % board.Cells.Length].GetComponent<Cell>().SecondPiece != null)
                    {
                        movable = false;
                        break;
                    }
                    
                    else if (j == board.Pieces[i].GetComponent<Piece>().CurCell.GetComponent<Cell>().Index + Mathf.Min(Mathf.Max(a, 1), Mathf.Max(b, 1)) - 1)
                    {
                        movable = true;
                    }
                }
            }
            else if (board.Pieces[i].GetComponent<Piece>().PlayerIndex == Turn % PlayerNumber && board.Pieces[i].GetComponent<Piece>().Nested && (a == 6 || b == 6))
            {
                if (board.Pieces[i].GetComponent<Piece>().CurCell.GetComponent<Nest>().FirstCell.GetComponent<Cell>().SecondPiece == null)
                {
                    movable = true;
                }
            }
        }
        if (a == 0 && b == 0 || !movable)
        {
            if (ReRoll == 0)
            {
                Turn++;
            }
            else
            {
                ReRoll--;
                
            }
                for (int i = 0; i < board.Pieces.Length; i++)
                {
                    if (Turn % PlayerNumber == board.Pieces[i].GetComponent<Piece>().PlayerIndex)
                    {
                        board.Pieces[i].GetComponent<CircleCollider2D>().enabled = true;
                    }
                    else
                    {
                        board.Pieces[i].GetComponent<CircleCollider2D>().enabled = false;
                    }
                }
            //бросаем кости и меняем текст
            a = Random.Range(1, 7);
            b = Random.Range(1, 7);

            if (a == b)
            {
                for (int i = 0; i < board.Pieces.Length; i++)
                {
                    if (Turn % PlayerNumber == board.Pieces[i].GetComponent<Piece>().PlayerIndex)
                    {
                        board.Pieces[i].GetComponent<Piece>().imprisoned = false;
                    }
                }
            }

            board.a = a;
            board.b = b;

            
            TurnTx.text = "Turn: " + (Turn + 1).ToString();
        }
    }
}
