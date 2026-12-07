using Unity.VisualScripting;
using UnityEngine;

public class CollectEffect : MonoBehaviour
{
    public ParticleSystem collectParticles;
    public void PlayEffect(Vector3 newPosition)
    {
        collectParticles.transform.position = newPosition;
        collectParticles.Play();
    }
}
