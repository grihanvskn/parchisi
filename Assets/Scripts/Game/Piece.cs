using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Piece : MonoBehaviour, IPointerDownHandler
{
    public GameObject CurCell;
    public Board board;
    public int PlayerIndex;
    public GameHandler Handler;
    public bool Nested;
    public bool Seconding;
    private int CellCount;
    public bool imprisoned;
    public int MaxStep;
    public int Corrector;
    public bool Homed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        AddPhysics2DRaycaster();
        CellCount = 72;
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        if (Handler.Turn % Handler.PlayerNumber == PlayerIndex && !Nested && !imprisoned && !Homed)
        {
            for (int i = 0; i < board.Cells.Length; i++)
            {
                board.Cells[i].GetComponent<Cell>().Imag.SetActive(false);
                board.Cells[i].GetComponent<Cell>().Selectable = false;
                if (board.Cells[i].GetComponent<Repose>() != null)
                {
                    board.Cells[i].GetComponent<Repose>().Asylum.GetComponent<Cell>().Imag.SetActive(false);
                    board.Cells[i].GetComponent<Repose>().Asylum.GetComponent<Cell>().Selectable = false;
                }
                board.Cells[i].GetComponent<Cell>().piece = this;
                if (board.Cells[i].GetComponent<Repose>() != null)
                {
                    board.Cells[i].GetComponent<Repose>().Asylum.GetComponent<Cell>().piece = this;
                }
            }
            for (int i = 0; i < board.Homes.Length; i++)
            {
                board.Homes[i].GetComponent<Cell>().Imag.SetActive(false);
                board.Homes[i].GetComponent<Cell>().Selectable = false;
                board.Homes[i].GetComponent<Cell>().piece = this;

            }
            board.Cells[(CurCell.GetComponent<Cell>().Index + Handler.a - 1) % CellCount].GetComponent<Cell>().Imag.SetActive(true);
            board.Cells[(CurCell.GetComponent<Cell>().Index + Handler.a - 1) % CellCount].GetComponent<Cell>().Selectable = true;
            board.Cells[(CurCell.GetComponent<Cell>().Index + Handler.b - 1) % CellCount].GetComponent<Cell>().Imag.SetActive(true);
            board.Cells[(CurCell.GetComponent<Cell>().Index + Handler.b - 1) % CellCount].GetComponent<Cell>().Selectable = true;
            board.Cells[(CurCell.GetComponent<Cell>().Index + Handler.a + Handler.b - 1) % CellCount].GetComponent<Cell>().Imag.SetActive(true);
            board.Cells[(CurCell.GetComponent<Cell>().Index + Handler.a + Handler.b - 1) % CellCount].GetComponent<Cell>().Selectable = true;

            for (int i = 0; i < board.Homes.Length; i++)
            {
                if (board.Homes[i].GetComponent<Dom>().PlayerTeam == PlayerIndex && board.Homes[i].GetComponent<Cell>().OwnPiece == null && MaxStep >= 62 && (board.Homes[i].GetComponent<Cell>().Index % 72 == CurCell.GetComponent<Cell>().Index + Handler.a - 1 || board.Homes[i].GetComponent<Cell>().Index == CurCell.GetComponent<Cell>().Index + Handler.b - 1 || board.Homes[i].GetComponent<Cell>().Index == CurCell.GetComponent<Cell>().Index + Handler.a + Handler.b - 1))
                {
                    board.Homes[i].GetComponent<Cell>().Imag.SetActive(true);
                    board.Homes[i].GetComponent<Cell>().Selectable = true;
                }
            }


            if (CurCell.GetComponent<FastTravel>() != null && (CurCell.GetComponent<FastTravel>().DieReq == Handler.a || CurCell.GetComponent<FastTravel>().DieReq == Handler.b || CurCell.GetComponent<FastTravel>().DieReq == Handler.b + Handler.a))
            {
                CurCell.GetComponent<FastTravel>().LightUp();
            }

            bool passable = true;
            for (int i = CurCell.GetComponent<Cell>().Index - 1; i < CurCell.GetComponent<Cell>().Index + Handler.a + Handler.b; i++)
            {
                if (board.Cells[i % board.Cells.Length].GetComponent<Cell>().SecondPiece != null)
                {
                    passable = false;
                }
                if (!passable)
                {
                    board.Cells[i % board.Cells.Length].GetComponent<Cell>().Imag.SetActive(false);
                    board.Cells[i % board.Cells.Length].GetComponent<Cell>().Selectable = false;
                }
            }
        }
        else if (Nested && Handler.Turn % Handler.PlayerNumber == PlayerIndex && (Handler.a == 6 || Handler.b == 6) && !imprisoned)
        {
            for (int i = 0; i < board.Cells.Length; i++)
            {
                board.Cells[i].GetComponent<Cell>().Imag.SetActive(false);
                board.Cells[i].GetComponent<Cell>().Selectable = false;
                board.Cells[i].GetComponent<Cell>().piece = this;
            }
            CurCell.GetComponent<Nest>().FirstCell.GetComponent<Cell>().Imag.SetActive(true);
            CurCell.GetComponent<Nest>().FirstCell.GetComponent<Cell>().Selectable = true;
        }
        if (CurCell.GetComponent<Repose>() != null)
        {
            CurCell.GetComponent<Repose>().Asylum.GetComponent<Cell>().Imag.SetActive(true);
         
            CurCell.GetComponent<Repose>().Asylum.GetComponent<Cell>().Selectable=true;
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
        transform.position = Vector3.Lerp(transform.position, new Vector3(CurCell.transform.position.x, CurCell.transform.position.y, transform.position.z), 5 * Time.deltaTime);
    }
}
