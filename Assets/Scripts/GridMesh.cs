using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof (MeshFilter), typeof(MeshRenderer))]
public class GridMesh : MonoBehaviour
{
    // Info of Mesh
    private Mesh _mesh;

    private Vector3[] _vertices;

    private int[] _triangles;

    private Color[] _colors;
    
    // Grid Setting
    public float cellSize;

    public Vector3 gridOffset;

    public int gridSize;
    
    // Use Awake for initialisation
    void Awake()
    {
        _mesh = GetComponent<MeshFilter>().mesh;
    }
    
    // Start is called before the first frame update
    void Start()
    {
        CreateContinuousGrid();
        // CreateProceduralGrid();
        UpdateMesh();
    }

    void CreateContinuousGrid()
    {
        // Set the array size
        _vertices = new Vector3[4 * gridSize * gridSize];
        _triangles = new int[6 * gridSize * gridSize];

        // Set vertex offset
        float vertexOffset = cellSize * 0.5f;

        // Set tracker integers
        int v = 0, t = 0; // indices for vertex and triangles

        for (int x = 0; x < gridSize + 1; x++)
        {
            for (int z = 0; z < gridSize + 1; z++)
            {
                _vertices[v] = new Vector3(x * cellSize - vertexOffset, 0, z * cellSize - vertexOffset);
                v++;
            }
        }

        // Set triangle indices
        v = 0;
        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                _triangles[t + 0] = v;
                _triangles[t + 1] = _triangles[t + 4] = v + 1;
                _triangles[t + 2] = _triangles[t + 3] = v + (gridSize + 1);
                _triangles[t + 5] = v + (gridSize + 1) + 1;
                v++;
                t += 6;
            }

            v++;
        }
    }

    void CreateProceduralGrid()
    {
        // Set the array size
        _vertices = new Vector3[4 * gridSize * gridSize];
        _triangles = new int[6 * gridSize * gridSize];
        _colors = new colors[gridSize * gridSize];
        
        // Set vertex offset
        float vertexOffset = cellSize * 0.5f;

        // Set tracker integers
        int v = 0, t = 0; // indices for vertex and triangles
        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                Vector3 cellOffset = new Vector3(x * cellSize, 0, z * cellSize);
                
                _vertices[v + 0] = new Vector3(-vertexOffset, 0, -vertexOffset) + cellOffset + gridOffset;
                _vertices[v + 1] = new Vector3(-vertexOffset, 0, vertexOffset) + cellOffset + gridOffset;
                _vertices[v + 2] = new Vector3(vertexOffset, 0, -vertexOffset) + cellOffset + gridOffset;
                _vertices[v + 3] = new Vector3(vertexOffset, 0, vertexOffset) + cellOffset + gridOffset;

                _triangles[t + 0] = v;
                _triangles[t + 1] = _triangles[t + 4] = v + 1;
                _triangles[t + 2] = _triangles[t + 3] = v + 2;
                _triangles[t + 5] = v + 3;
                                    
                v += 4;
                t += 6;
            }
        }
    }
    void UpdateMesh()
    {
        // Clear all vertex data and triangle indices
        _mesh.Clear();
        
        // Assign the vertices and triangles to the mesh
        _mesh.vertices = _vertices;
        _mesh.triangles = _triangles;
        _mesh.colors = _colors;

        _mesh.RecalculateNormals();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
