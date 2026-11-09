using UnityEngine;

public class Triangle : MonoBehaviour
{
    [SerializeField] private float nb_lignes;
    [SerializeField] private float nb_colones;
    [SerializeField] private Material material;
    
    
    void Start()
    {
        DrawTriangle();
        //DrawPlan(nb_lignes,nb_colones);
    }

    private void DrawPlan(float nb_lignes, float nb_colones)
    {
        for (int i = 0; i < nb_lignes; i++)
        {
            for (int j = 0; j < nb_colones; j++)
            {
                DrawTriangle();
            }
        }
    }

    private void DrawTriangle()
    {
        Mesh mesh = new Mesh();
        MeshRenderer meshRenderer;
        Vector3[] vertices;
        int[] triangles;
        
        gameObject.AddComponent<MeshFilter>().mesh = mesh;
        meshRenderer = gameObject.AddComponent<MeshRenderer>();
        
        meshRenderer.material = material;
        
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
