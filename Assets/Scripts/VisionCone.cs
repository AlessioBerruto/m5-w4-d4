using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class VisionCone : MonoBehaviour
{
    [SerializeField] private int segments = 30;
    [SerializeField] private Color coneColor = new Color(1, 0, 0, 0.25f);
    [SerializeField] private LayerMask obstructionMask; 

    private Mesh mesh;
    private MeshRenderer meshRenderer;

    [HideInInspector] public float viewDistance = 6f;
    [HideInInspector] public float viewAngle = 40f;

    void Awake()
    {
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;

        meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.material = new Material(Shader.Find("Sprites/Default"));
        meshRenderer.material.color = coneColor;
    }

    void Update()
    {
        DrawCone();
    }

    public void SetView(float distance, float angle)
    {
        viewDistance = distance;
        viewAngle = angle;
    }

    private void DrawCone()
    {
        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 3];

        vertices[0] = Vector3.zero;

        float angleStep = viewAngle / segments;
        float startAngle = -viewAngle / 2f;

        for (int i = 0; i <= segments; i++)
        {
            float currentAngle = startAngle + i * angleStep;
            Vector3 dir = Quaternion.Euler(0, currentAngle, 0) * Vector3.forward;

            if (Physics.Raycast(transform.position, transform.TransformDirection(dir), out RaycastHit hit, viewDistance, obstructionMask))
            {
                vertices[i + 1] = transform.InverseTransformPoint(hit.point);
            }
            else
            {
                vertices[i + 1] = dir * viewDistance;
            }
        }

        for (int i = 0; i < segments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
    }
}
