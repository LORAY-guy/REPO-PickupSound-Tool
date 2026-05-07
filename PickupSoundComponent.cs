using UnityEngine;

namespace PickupSound;

public class PickupSoundComponent : MonoBehaviour
{
    private PhysGrabObject? physGrabObject;
    public Sound? sound;
    private bool hasPlayed = false;

    void Start()
    {
        physGrabObject = GetComponent<PhysGrabObject>();
    }

    void Update()
    {
        if (physGrabObject == null || sound == null) return;

        if (physGrabObject.grabbed && !hasPlayed)
        {
            sound.Play(physGrabObject.centerPoint);
            hasPlayed = true;
        }
        else if (!physGrabObject.grabbed)
        {
            hasPlayed = false;
        }
    }
}
