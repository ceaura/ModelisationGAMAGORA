using UnityEngine;

    public class Sphere : MonoBehaviour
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
            DrawSphere(1, 10, 20);
        }
        
        private void DrawSphere(float radius, int nb_par, int nb_meridiens)
        {
            vertices = new Vector3[nb_par * nb_meridiens + 2];
            vertices[0] = new Vector3(0, radius, 0);
            vertices[1] = new Vector3(0, -radius, 0);

            for (int i = 0; i < nb_par; i++)
            {
                float phi = Mathf.PI * (i + 1) / (nb_par + 1);
                for (int j = 0; j < nb_meridiens; j++)
                {
                    float theta = 2f * Mathf.PI * j / nb_meridiens;
                    vertices[2 + i * nb_meridiens + j] = new Vector3(
                        radius * Mathf.Sin(phi) * Mathf.Cos(theta),
                        radius * Mathf.Cos(phi),
                        radius * Mathf.Sin(phi) * Mathf.Sin(theta));
                }
            }

            triangles = new int[(2 * nb_meridiens + (nb_par - 1) * nb_meridiens * 2) * 3];
            int t = 0;

            for (int i = 0; i < nb_meridiens; i++)
            {
                int n = (i + 1) % nb_meridiens;
                triangles[t++] = 0;
                triangles[t++] = 2 + n;
                triangles[t++] = 2 + i;
            
                int last = 2+ (nb_par - 1) * nb_meridiens;
                triangles[t++] = 1;
                triangles[t++] = last + i;
                triangles[t++] = last + n;

                for (int j = 0; j < nb_par-1; j++)
                {
                    int a = 2+ j * nb_meridiens + i;
                    int b = 2 + j * nb_meridiens + n;
                    int c = 2 + (j+1) * nb_meridiens + i;
                    int d = 2 + (j + 1) * nb_meridiens + n;
                
                    triangles[t++] = c;
                    triangles[t++] = a;
                    triangles[t++] = b;
                    
                    triangles[t++] = c;
                    triangles[t++] = b;
                    triangles[t++] = d;
                }
            }
            mesh.Clear();
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
        }
    }
