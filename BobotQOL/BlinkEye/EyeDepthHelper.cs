using UnityEngine;

namespace BobotQOL.BlinkEye;

public class EyeDepthHelper : MonoBehaviour
{
    public ParticleSystem orig;
    public ParticleSystem depth;
    public LayerMask mask;
    
    
    void LateUpdate()
    {
        if (orig.isPlaying && Physics.SphereCast(orig.transform.position, ENT_Player.playerObject.cCon.radius, Vector3.down, out var hit, 50, mask))
        {
            if (!depth.isPlaying)
                depth.Play();

            var velocity = depth.velocityOverLifetime;
            velocity.speedModifierMultiplier = hit.distance / 2;
            
            var shape = depth.shape;
            //shape.length = hit.distance;
            shape.radius = Mathf.Lerp(0.5f, 1f, Mathf.Clamp(hit.distance, 0, 15) / 15f);
            shape.position = new Vector3(0, -hit.distance, 0);

            //var emission = depth.emission;
            //emission.rateOverTime = hit.distance * 100;
        }
        else
        {
            if (depth.isPlaying)
                depth.Stop();
        }
    }
}
