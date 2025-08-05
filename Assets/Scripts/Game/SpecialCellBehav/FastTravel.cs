using UnityEngine;

public class FastTravel : MonoBehaviour
{
    public Cell[] Neighbours;
    public int DieReq;
    //private Board board;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //board = GetComponent<Cell>().board;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LightUp()
    {
        for (int i = 0; i < Neighbours.Length; i++)
        {
            Neighbours[i].Imag.SetActive(true);
            Neighbours[i].Selectable = true;
            Neighbours[i].availByTp = DieReq;
        }
    }
}
