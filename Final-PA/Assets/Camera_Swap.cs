using UnityEngine;

public class Camera_Swap : MonoBehaviour
{
    public Camera Cinematic;
    public Camera Normal;

    
    public void CinematicView()
    {
        Cinematic.enabled = true;
        Normal.enabled = false;
    }

    public void NormalView()
    {
        Normal.enabled = true;
        Cinematic.enabled = false;
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void SuperMove()
    {
        CinematicView();
    }
    void SuperMoveDone()
    {
        NormalView();
    }
}
