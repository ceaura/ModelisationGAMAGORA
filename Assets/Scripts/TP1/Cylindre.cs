using UnityEngine;

public class Cylindre : MonoBehaviour
{
    [SerializeField] private Material material;

    private Mesh mesh;
    Vector3[] vertices;
    int[] triangles;
    
    void Start()
    {
        mesh = new Mesh();
        gameObject.AddComponent<MeshFilter>().mesh = mesh;
        gameObject.AddComponent<MeshRenderer>().material = material;
        
        DrawCylindre(1, 3, 20);
    }
    
    private void DrawCylindre(int rayon, int  hauteur, int nb_meridiens)
    {
        int m = nb_meridiens;
        float h2 = hauteur / 2f;

        int centreBas = 2 * m;
        int cercleBas = 2 * m + 1;
        int centreHaut = 3 * m + 1;
        int cercleHaut = 3 * m + 2;
        
        vertices = new Vector3[4 * m + 2];
        vertices[centreBas] = new Vector3(0, -h2, 0);
        vertices[centreHaut] = new Vector3(0, h2, 0);
        
        for (int i = 0; i < m; i++)
        {
            float theta = 2f * Mathf.PI * i/m;
            float x = rayon * Mathf.Cos(theta);
            float y = rayon * Mathf.Sin(theta);
            
            Vector3 bas = new Vector3(x, -h2, y);
            Vector3 haut = new Vector3(x, h2, y);
            
            vertices[2 * i] = bas;
            vertices[2 * i + 1] = haut;
            
            vertices[cercleBas + i] = bas;
            vertices[cercleHaut + i] = haut;
        }

        triangles = new int[12 * m];
        int t = 0;

        for (int i = 0; i < m; i++)
        {
            int suivant = (i + 1) % m;
            int basI = 2 * i;
            int hautI = 2 * i + 1;
            int basS = 2 * suivant;
            int hautS = 2 * suivant + 1;
            
            triangles[t++] = basI;
            triangles[t++] = hautS;
            triangles[t++] = basS;

            triangles[t++] = basI;
            triangles[t++] = hautI;
            triangles[t++] = hautS;
            
            triangles[t++] = centreBas;
            triangles[t++] = cercleBas + i;
            triangles[t++] = cercleBas + suivant;

            triangles[t++] = centreHaut;
            triangles[t++] = cercleHaut + suivant;
            triangles[t++] = cercleHaut + i;
        }
        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
    }
}
