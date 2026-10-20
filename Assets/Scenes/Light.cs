using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    public Light roomLight;

    public void ToggleLight()
    {
        if (roomLight != null)
        {
            roomLight.enabled = !roomLight.enabled;
        }
    }
}