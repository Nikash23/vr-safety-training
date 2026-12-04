using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class BeamCone : MonoBehaviour
{
    [SerializeField] float length = 5f;     // длина луча
    [SerializeField] float radius = 2f;     // радиус на конце
    [SerializeField] int segments = 24;
    [SerializeField] Color color = new Color(1f, 0.05f, 0.05f, 0.6f);

    void Awake()
    {
        var mesh = new Mesh { name = "BeamCone" };

        var verts = new Vector3[segments + 1];
        var cols = new Color[segments + 1];
        verts[0] = Vector3.zero;          // вершина конуса у лампы, яркая
        cols[0] = color;

        var fade = new Color(color.r, color.g, color.b, 0f); // на конце прозрачный
        for (int i = 0; i < segments; i++)
        {
            float a = i * Mathf.PI * 2f / segments;
            verts[i + 1] = new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, length);
            cols[i + 1] = fade;
        }

        var tris = new int[segments * 3];
        for (int i = 0; i < segments; i++)
        {
            tris[i * 3] = 0;
            tris[i * 3 + 1] = i + 1;
            tris[i * 3 + 2] = (i + 1) % segments + 1;
        }

        mesh.vertices = verts;
        mesh.colors = cols;
        mesh.triangles = tris;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = mesh;
    }
}