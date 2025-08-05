using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class Cell : MonoBehaviour, IPointerDownHandler
{

    public int Index;
    public GameObject Imag;
    public bool Selectable = false;
    public Board board;
    public Piece piece;
    public Piece OwnPiece;
    public Piece SecondPiece;
    public GameHandler Handler;
    public int availByTp;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        AddPhysics2DRaycaster();
        board = FindAnyObjectByType<Board>();
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        if (Selectable)
        {
            for (int i = 0; i < board.Cells.Length; i++)
            {
                board.Cells[i].GetComponent<Cell>().Imag.SetActive(false);
                board.Cells[i].GetComponent<Cell>().Selectable = false;
            }
            for (int i = 0; i < board.Homes.Length; i++)
            {
                board.Homes[i].GetComponent<Cell>().Imag.SetActive(false);
                board.Homes[i].GetComponent<Cell>().Selectable = false;
            }
            if (Handler.a == (Index - piece.CurCell.GetComponent<Cell>().Index+72)%72)
            {
                Handler.a = 0;
            }
            else if (Handler.b == (Index - piece.CurCell.GetComponent<Cell>().Index+72)%72)
            {
                Handler.b = 0;
            }
            else if (Handler.b + Handler.a == (Index - piece.CurCell.GetComponent<Cell>().Index + 72) % 72)
            {
                Handler.a = 0;
                Handler.b = 0;
            }
            else if (availByTp != 0)
            {
                if (Handler.a == availByTp)
                {
                    Handler.a = 0;
                }
                else
                {
                    Handler.b = 0;
                }
            }
                int t = piece.CurCell.GetComponent<Cell>().Index;
            if (piece.CurCell.GetComponent<Cell>().SecondPiece == null)

            piece.CurCell.GetComponent<Cell>().OwnPiece = null;
            else
                piece.CurCell.GetComponent<Cell>().SecondPiece = null;
            piece.CurCell.GetComponent<Cell>().piece = null;
            piece.CurCell = gameObject;
            if (GetComponent<Dom>() != null)
            {
                piece.Homed = true;
            }
            if (piece.MaxStep -
                piece.Corrector - Index < 58) piece.MaxStep = Mathf.Max(piece.MaxStep, (Index - piece.Corrector + 72) % 72);
            if (GetComponent<Gaol>() != null && GetComponent<Gaol>().Penitentiary.GetComponent<Cell>().OwnPiece == null)
            {
                piece.imprisoned = true;
                piece.CurCell = GetComponent<Gaol>().Penitentiary;
            }
            if (GetComponent<Reroll>() != null)
            {
                Handler.ReRoll += 1;
            }
            if (!piece.Nested)
            {
                int a = 0;
                if (t > Index)
                {
                    a = Index + board.Cells.Length;
                }

                else
                {
                    a = Index;
                }
                    for (int j = t; j < a; j++)
                    {
                        if (board.Cells[j % board.Cells.Length].GetComponent<Cell>().OwnPiece != null && board.Cells[j % board.Cells.Length].GetComponent<Cell>().OwnPiece.PlayerIndex != piece.PlayerIndex && availByTp == 0)
                        {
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
                if (OwnPiece !=  null && OwnPiece.PlayerIndex == piece.PlayerIndex)
                {
                    SecondPiece = piece;
                }
                else if (OwnPiece != null && OwnPiece.PlayerIndex != piece.PlayerIndex)
                {
                    for (int i = 0; i < board.Nests.Length; i++)
                    {
                        if (board.Nests[i].GetComponent<Nest>().Player == OwnPiece.PlayerIndex && board.Nests[i].GetComponent<Cell>().OwnPiece == null)
                        {
                            OwnPiece.CurCell = board.Nests[i];
                            OwnPiece.Nested = true;
                        }
                    }
                }
            }
            OwnPiece = piece;
            if (piece.Nested && SecondPiece == null)
            {
                if (Handler.a > Handler.b)
                {
                    Handler.a = 0;
                }
                else
                {
                    Handler.b = 0;
                }
                piece.Nested = false;
            }
            availByTp = 0;
        }
    }
    private void AddPhysics2DRaycaster()
    {
        Physics2DRaycaster physicsRaycaster = FindObjectOfType<Physics2DRaycaster>();
        if (physicsRaycaster == null)
        {
            Camera.main.gameObject.AddComponent<Physics2DRaycaster>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
