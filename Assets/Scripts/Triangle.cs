using UnityEngine;

public class Triangle : MonoBehaviour
{
    [SerializeField] private int nb_lignes;
    [SerializeField] private int nb_colones;
    [SerializeField] private Material material;

    private Mesh mesh;
    Vector3[] vertices;
    int[] triangles;
    
    void Start()
    {
        mesh = new Mesh();
        gameObject.AddComponent<MeshFilter>().mesh = mesh;
        gameObject.AddComponent<MeshRenderer>().material = material;
        DrawPlan(nb_lignes,nb_colones);
    }
    
    private void DrawPlan(int nb_lignes, int nb_colones)
    {
        vertices = new Vector3[(nb_lignes + 1) * (nb_colones + 1)];
        for (int i = 0; i < nb_lignes; i++)
        {
            for (int j = 0; j < nb_colones; j++)
            {
                int index = i * (nb_colones + 1) + j;
                vertices[index] = new Vector3(j, i, 0);
            }
        }
        
        triangles = new int[nb_lignes * nb_colones * 6];
        int t = 0;
        
        for (int i = 0; i < nb_lignes; i++)
        {
            for (int j = 0; j < nb_colones; j++)
            {
                int a = i * (nb_colones + 1) + j;
                int b = a + nb_colones + 1;
                int c = b + 1;
                int d = a + 1;
                
                triangles[t++] = a;
                triangles[t++] = b;
                triangles[t++] = c;
                
                triangles[t++] = a;
                triangles[t++] = c;
                triangles[t++] = d;
            }
        }
        
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        
    }

    private void DrawTriangle()
    {
        vertices = new[]
        {
            new Vector3(0, 0, 0),
            new Vector3(0, 1, 0),
            new Vector3(1, 1, 0),
            new Vector3(1, 0, 0),
        };
        
        mesh.vertices = vertices;
        triangles = new[]
        {
            0, 1, 2,
            0, 2, 3
        };
        mesh.triangles = triangles;
    }
}
