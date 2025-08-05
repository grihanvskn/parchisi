using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Arrow : MonoBehaviour
{
    public bool SendsBackwards;
    private Piece Piece;
    public TMP_Text SpecDie;
    float t = 0;
    public float textUptime;
    int Die;
    public Board board;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (GetComponent<Cell>().OwnPiece != null)
        {
            Piece = GetComponent<Cell>().OwnPiece;
            board = GetComponent<Cell>().board;
            GetComponent<Cell>().OwnPiece = null;
            Die = Random.Range(1, 7);
            if (SendsBackwards) Die *= -1;
            int d = Piece.CurCell.GetComponent<Cell>().Index;
            Piece.CurCell = board.Cells[(Piece.CurCell.GetComponent<Cell>().Index + board.Cells.Length + Die - 1) % board.Cells.Length];
            if (Piece.CurCell.GetComponent<Gaol>() != null)
            {
                Piece.imprisoned = true;
                Piece.CurCell = Piece.CurCell.GetComponent<Gaol>().Penitentiary;
            }
            if (Piece.CurCell.GetComponent<Reroll>() != null)
            {
                Piece.CurCell.GetComponent<Cell>().Handler.ReRoll += 1;
            }
            
            if (SendsBackwards)
            {
                //Debug.Log("Started");
                if (d < Piece.CurCell.GetComponent<Cell>().Index)
                {
                    d += 72;
                }
                for (int j = d; j >= Piece.CurCell.GetComponent<Cell>().Index; j--)
                {
                    //Debug.Log(j.ToString());
                    if (board.Cells[(j + 72) % board.Cells.Length].GetComponent<Cell>().OwnPiece != null && board.Cells[(j + 72) % board.Cells.Length].GetComponent<Cell>().OwnPiece.PlayerIndex != Piece.PlayerIndex)
                    {
                        //Debug.Log("Heureka");
                        for (int i = 0; i < board.Nests.Length; i++)
                        {
                            if (board.Nests[i].GetComponent<Nest>().Player == board.Cells[j % board.Cells.Length].GetComponent<Cell>().OwnPiece.PlayerIndex && board.Nests[i].GetComponent<Cell>().OwnPiece == null)
                            {
                                board.Cells[j % board.Cells.Length].GetComponent<Cell>().OwnPiece.CurCell = board.Nests[i];
                                board.Cells[j % board.Cells.Length].GetComponent<Cell>().OwnPiece.Nested = true;
                                board.Nests[i].GetComponent<Cell>().OwnPiece = board.Cells[j % board.Cells.Length].GetComponent<Cell>().OwnPiece;
                            }
                        }
                    }
                }
            }
            else
            {

                for (int j = d; j <= Piece.CurCell.GetComponent<Cell>().Index; j++)
                {
                    //Debug.Log(j.ToString());
                    if (board.Cells[(j + 72) % board.Cells.Length].GetComponent<Cell>().OwnPiece != null && board.Cells[(j + 72) % board.Cells.Length].GetComponent<Cell>().OwnPiece.PlayerIndex != Piece.PlayerIndex)
                    {
                        //Debug.Log("Heureka");
                        for (int i = 0; i < board.Nests.Length; i++)
                        {
                            if (board.Nests[i].GetComponent<Nest>().Player == board.Cells[j % board.Cells.Length].GetComponent<Cell>().OwnPiece.PlayerIndex && board.Nests[i].GetComponent<Cell>().OwnPiece == null)
                            {
                                board.Cells[j % board.Cells.Length].GetComponent<Cell>().OwnPiece.CurCell = board.Nests[i];
                                board.Cells[j % board.Cells.Length].GetComponent<Cell>().OwnPiece.Nested = true;
                                board.Nests[i].GetComponent<Cell>().OwnPiece = board.Cells[j % board.Cells.Length].GetComponent<Cell>().OwnPiece;
                            }
                        }
                    }
                }
            }

                Piece = null;
            t = Time.time;
            SpecDie.enabled = true;
            SpecDie.text = "Special die: " + Mathf.Abs(Die).ToString();
            
        }
        
    }
}
