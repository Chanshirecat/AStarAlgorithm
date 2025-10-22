using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DDA : MonoBehaviour
{
    private GameObject _source;
    private GameObject _target;
    private GameObject _gridMesh;
    
    private Mesh _mesh;
    private int _gridSize;
    private float _cellSize;
    
    // Use Awake for initialisation
    void Awake()
    {
        // Get the GameObject information
        _source = GameObject.Find("Source");
        _target = GameObject.Find("Target");
        _gridMesh = GameObject.Find("GridMesh");

        _mesh = _gridMesh.GetComponent<MeshFilter>().mesh;
        _gridSize = _gridMesh.GetComponent<GridMesh>().gridSize;
        _cellSize = _gridMesh.GetComponent<GridMesh>().cellSize;
        
        // Reset grid position
        Vector3 gridPosition = _gridMesh.transform.position = new Vector3(0, 0, 0);
        
        // Reset source and target position
        Vector3 sourcePos = new Vector3(gridPosition.x, gridPosition.y, gridPosition.z);
        Vector3 targetPos = new Vector3((_gridSize - 1) * _cellSize, gridPosition.y, (_gridSize - 1) * _cellSize);
        
        // Initialise position
        _source.transform.position = sourcePos;
        _target.transform.position = targetPos;
    }
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 gridPosition = _gridMesh.transform.position;
        
        // Update position
        Vector3 sourcePos = _source.transform.position;
        sourcePos.y = gridPosition.y;
        Vector3 targetPos = _target.transform.position;
        targetPos.y = gridPosition.y;

        _source.transform.position = sourcePos;
        _target.transform.position = targetPos;
        
        ComputeDDA();
    }

    void ComputeDDA()
    {
        Vector3 sourcePos = _source.transform.position;
        Vector3 targetPos = _target.transform.position;

        Color[] colors = _mesh.colors;
        // Reset the colors of the mesh to white
        for (int i = 0; i < colors.Length; i++)
        {
            colors[i].r = colors[i].g = colors[i].b = colors[i].a = 1;
        }

        float dx = (targetPos.x - sourcePos.x);
        float dz = (targetPos.z - sourcePos.z);
        float m = dz / dx;

        float x = sourcePos.x;
        float z = sourcePos.z;
        DrawPixel(colors, (int)Math.Round(x), (int)Math.Round(z));

        for (int i = 0; i < (int)dx; i++)
        {
            x += 1;
            z += m;
            DrawPixel(colors, (int)Math.Round(x), (int)Math.Round(z));
        }
        
        // Update the gridMesh colors
        _mesh.colors = colors;
    }

    void DrawPixel(Color[] colors, int x, int z)
    {
        // valid x and z or return
        if((x >= _gridSize ) || (z >= _gridSize)) return;

        int v = 4 * (x * _gridSize + z);

        colors[v] = new Color(0, 0, 0, 1);
        colors[v+1] = new Color(0, 0, 0, 1);
        colors[v+2] = new Color(0, 0, 0, 1);
        colors[v+3] = new Color(0, 0, 0, 1);
    }
}
