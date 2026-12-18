using System.Collections.Generic;
using UnityEngine;

public class VeritasOrbShaderUpdater : MonoBehaviour
{
    [SerializeField]
    MeshRenderer otherRenderer;
    Material veritasMaterial;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector3 camToOrb = transform.position - Camera.main.transform.position;
        Gizmos.DrawLine(Camera.main.transform.position, transform.position);
        Vector3 camToRenderer = otherRenderer.transform.position - Camera.main.transform.position;
        Gizmos.color = Color.purple;
        Gizmos.DrawLine(Camera.main.transform.position, Camera.main.transform.position + camToRenderer.normalized);
        Gizmos.DrawLine(Camera.main.transform.position, Camera.main.transform.position + camToOrb.normalized);
    }

#endif


    void Start()
    {
        List<Material> mats = new();
        otherRenderer.GetMaterials(mats);
        veritasMaterial = mats[0];
        veritasMaterial.SetFloat("_OrbRadius", GetComponentInChildren<SphereCollider>().radius);
    }

    // Update is called once per frame
    void Update()
    {
        veritasMaterial.SetVector("_OrbPos",transform.position);
    }
}
