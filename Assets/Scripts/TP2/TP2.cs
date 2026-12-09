using System.IO;
using UnityEngine;

public class TP2 : MonoBehaviour
{
    private MeshData meshData;
    private Mesh mesh;
    
    [SerializeField] private string path;
    [SerializeField] private Material material;
    
    void Start()
    {
        meshData = getMeshData(path);
        getCenterGravity(meshData);
        Normalize(meshData);
        AfficherMesh(meshData);
        
    }

    public static MeshData getMeshData(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] header = lines[1].Split(' ');
        int countVertices = int.Parse(header[0]);
        int countTriangles = int.Parse(header[1]);
        
        MeshData meshData = new MeshData();
        for (int i = 0; i < countVertices; i++)
        {
            string[] line = lines[2+i].Split(' ');
            meshData.vertices.Add(new Vector3(float.Parse(line[0]), float.Parse(line[1]), float.Parse(line[2])));
        }

        for (int i = 0; i < countTriangles; i++)
        {
            string[] line = lines[2 + countVertices + i].Split(' ');
            meshData.triangles.Add(int.Parse(line[1]));
            meshData.triangles.Add(int.Parse(line[2]));
            meshData.triangles.Add(int.Parse(line[3]));
        }
        
        Debug.Log(meshData.vertices.Count);
        Debug.Log(meshData.triangles.Count);
        return meshData;
    }

    public void getCenterGravity(MeshData meshData)
    {
        Vector3 center = Vector3.zero;
        foreach (Vector3 vertice in meshData.vertices)
        {
            center += vertice;
        }
        
        center /= meshData.vertices.Count;
        for (int i = 0; i < meshData.vertices.Count; i++)
        {
            meshData.vertices[i] -= center;
        }
    }

    public void Normalize(MeshData meshData)
    {
        float max = 0f;

        foreach (Vector3 vertice in meshData.vertices)
        {
            max = Mathf.Max(max, Mathf.Abs(vertice.x), Mathf.Abs(vertice.y), Mathf.Abs(vertice.z));
        }

        for (int i = 0; i < meshData.vertices.Count; i++)
        {
            meshData.vertices[i]  /= max;
        }
    }

    private void AfficherMesh(MeshData meshData)
    {

        mesh = new Mesh();
        gameObject.AddComponent<MeshFilter>().mesh = mesh;
        gameObject.AddComponent<MeshRenderer>().material = material;

        mesh.Clear();
        mesh.vertices = meshData.vertices.ToArray();
        mesh.triangles = meshData.triangles.ToArray();
        mesh.RecalculateNormals();
    }
}
