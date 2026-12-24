using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Cameras")]
    public GameObject mainCamera;
    public GameObject zackWinCamera;
    public GameObject sephiWinCamera;

    public CameraController cameraController;
    void Start()
    {
        MainCamera();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void MainCamera()
    {
        TurnOffAllCameras();
        mainCamera.SetActive(true);
    }
    public void ZackCamera()
    {
        TurnOffAllCameras();
        zackWinCamera.SetActive(true);
    }
    public void SephiCamera()
    {
        TurnOffAllCameras();
        sephiWinCamera.SetActive(true);
    }
    public void TurnOffAllCameras()
    {
        mainCamera.SetActive(false);
        zackWinCamera.SetActive(false);
        sephiWinCamera.SetActive(false);
    }
}
