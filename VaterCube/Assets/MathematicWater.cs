using UnityEngine;

public class NaturalWobble : MonoBehaviour
{
    [Header("Настройки")]
    public float maxTiltAngle = 4f;
    public float maxVerticalOffset = 0.08f;
    public float cycleDuration = 3.2f;
    public float transitionDuration = 1.2f;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private float time;
    private int currentAxis;
    private int currentSign;
    private int prevAxis = -1;
    private int prevSign;
    private float switchTime;

    void Start()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
        currentAxis = Random.Range(0, 2);
        currentSign = Random.Range(0, 2) * 2 - 1;
        switchTime = 0f;
        time = 0f;
    }

    void Update()
    {
        time += Time.deltaTime;
        float phase = (time - switchTime) / cycleDuration;
        if (phase >= 1f)
        {
            prevAxis = currentAxis;
            prevSign = currentSign;

            switchTime = time;

            do
            {
                currentAxis = Random.Range(0, 2);
            } while (currentAxis == prevAxis);

            currentSign = Random.Range(0, 2) * 2 - 1;
        }
        float t = phase;
        float strength = SmoothTransition(t);
        float angle = maxTiltAngle * strength * Mathf.Sin(t * Mathf.PI * 2f);
        float vertOffset = maxVerticalOffset * strength * Mathf.Sin(t * Mathf.PI * 2f + Mathf.PI * 0.3f);

        Quaternion tilt = GetTiltQuaternion(currentAxis, currentSign, angle);
        if (prevAxis >= 0)
        {
            float pStrength = 1f - SmoothTransition(t);
            if (pStrength > 0.01f)
            {
                float pAngle = maxTiltAngle * pStrength * Mathf.Sin(t * Mathf.PI * 2f);
                Quaternion prevTilt = GetTiltQuaternion(prevAxis, prevSign, pAngle);
                tilt = Quaternion.Slerp(tilt, prevTilt, pStrength * 0.5f);
            }
        }
        transform.localRotation = originalRotation * tilt;
        transform.localPosition = originalPosition + Vector3.up * vertOffset;
    }

    private float SmoothTransition(float t)
    {
        float norm = transitionDuration / cycleDuration;
        float trans = Mathf.Clamp01(t / norm);
        return Mathf.SmoothStep(0f, 1f, trans);
    }

    private Quaternion GetTiltQuaternion(int axis, int sign, float degrees)
    {
        Vector3 axisVec;
        if (axis == 0)
            axisVec = new Vector3(1, 0, 1).normalized * sign;
        else
            axisVec = new Vector3(1, 0, -1).normalized * sign;
        return Quaternion.AngleAxis(degrees, axisVec);
    }
}