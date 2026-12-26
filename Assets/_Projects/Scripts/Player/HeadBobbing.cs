using UnityEngine;

public class HeadBobbing : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController playerController;

    [Header("Bobbing Settings")]
    [SerializeField] private float bobFrequency = 10f;
    [SerializeField] private float bobAmplitude = 0.04f;
    [SerializeField] private float resetSmoothSpeed = 8f;

    private float defaultPosY;
    private float timer;

    private void Start()
    {
        defaultPosY = transform.localPosition.y;
    }

    private void Update()
    {
        Vector3 pos = transform.localPosition;

        if (playerController != null && playerController.IsMoving)
        {
            timer += Time.deltaTime * bobFrequency;
            pos.y = defaultPosY + Mathf.Sin(timer) * bobAmplitude;
        }
        else
        {
            timer = 0f;
            pos.y = Mathf.Lerp(pos.y, defaultPosY, Time.deltaTime * resetSmoothSpeed);
        }

        transform.localPosition = pos;
    }
}