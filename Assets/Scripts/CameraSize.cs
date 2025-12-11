using UnityEngine;

public class CameraSize : MonoBehaviour
{
    private const float TargetSizeX = 2280.0f;
    private const float TargetSizeY = 2280.0f;
    private void Awake()
    {
        CameraResize();
    }
    private void CameraResize()
    {
        float screenRatio = (float)Screen.width / (float)Screen.height;
        float targetRatio = TargetSizeX / TargetSizeY;

        if(screenRatio >= targetRatio)
        {
            Camera.main.orthographicSize = TargetSizeY / 200f;
        }
        else
        {
            float differentSize = targetRatio / screenRatio;
            Resize(differentSize);
        }
    }

    private void Resize(float differentSize = 1.0f)
    {
        Camera.main.orthographicSize = TargetSizeY / 200f * differentSize;
    }

}
