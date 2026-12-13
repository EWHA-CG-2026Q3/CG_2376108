using UnityEngine;

public class Lantern : MonoBehaviour
{
    [Header("회전 및 부유 속도")]
    [SerializeField] private float rotateSpeed = 20f;
    [SerializeField] private float floatSpeed = 1.5f;
    [SerializeField] private float floatAmount = 0.15f;
    [SerializeField] private float phaseOffset = 0f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;

        if (Mathf.Approximately(phaseOffset, 0f))
            phaseOffset = transform.position.x + transform.position.z;
    }

    void Update()
    {
        float newY = startPos.y + Mathf.Sin((Time.time + phaseOffset) * floatSpeed) * floatAmount;
        Vector3 pos = new Vector3(startPos.x, newY, startPos.z);
        Quaternion rot = Quaternion.Euler(0f, rotateSpeed * Time.time, 0f);
        float s = 1f + Mathf.Sin((Time.time + phaseOffset) * floatSpeed) * 0.05f;
        Vector3 scale = new Vector3(s, s, s);

        Matrix4x4 m = Matrix4x4.TRS(pos, rot, scale);
        transform.position = m.GetPosition();
        transform.rotation = m.rotation;
        transform.localScale = m.lossyScale;
    }
}