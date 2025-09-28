using UnityEngine;

public class RandomBall : MonoBehaviour
{
    public Material[] ballMaterials;
    private Renderer ballRenderer;

    void Awake()
    {
        ballRenderer = GetComponent<Renderer>();
    }

    void Start()
    {
        SetRandomMaterial();
    }

    public void SetRandomMaterial()
    {
        int index = Random.Range(0, ballMaterials.Length);
        ballRenderer.material = ballMaterials[index];
    }
}
