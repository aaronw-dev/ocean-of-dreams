using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;
using UnityEngine.UI;
using System.Linq;
public class CannonCoordination : MonoBehaviour
{
    public LayerMask groundLayer;
    public float salvoInterval = 0.2f;
    private bool facingLeft;
    public List<CannonController> rightCannons;
    public List<CannonController> leftCannons;
    public AudioClip[] cannonSFX;
    public AudioClip cannonEmpty;
    public Image[] cannonSprites;
    public bool isPlayer;

    void FixedUpdate()
    {
        if (!isPlayer)
            return;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundLayer))
        {
            Vector3 toMouse = (hit.point - transform.position).normalized;
            float signedAngle = Vector3.SignedAngle(transform.forward, toMouse, Vector3.up);

            facingLeft = signedAngle < 0f;

            Color lineColor = facingLeft ? Color.red : Color.green;
            Debug.DrawLine(transform.position + Vector3.up * 3, hit.point + Vector3.up * 3, lineColor);
        }

        List<CannonController> cannons = facingLeft ? leftCannons : rightCannons;
        if (Physics.Raycast(ray, out RaycastHit hit2, 100f, groundLayer))
        {
            foreach (CannonController cannon in cannons)
            {
                Transform firer = cannon.cannonFirer;
                // Calculate distance in the boat's local XZ plane
                Vector3 localFirer = transform.InverseTransformPoint(firer.position);
                Vector3 localHit = transform.InverseTransformPoint(hit2.point);
                localFirer.y = 0;
                localHit.y = 0;
                float distance = Vector3.Distance(localFirer, localHit);
                float force = cannon.cannonForce;
                float gravity = Mathf.Abs(Physics.gravity.y);

                // Calculate angle in radians using projectile motion formula
                float angleRad = 0f;
                if (force > 0.01f)
                {
                    float v2 = force * force;
                    float underSqrt = v2 * v2 - gravity * (gravity * distance * distance);
                    if (underSqrt >= 0)
                    {
                        angleRad = Mathf.Atan((v2 - Mathf.Sqrt(underSqrt)) / (gravity * distance));
                    }
                }
                float angleDeg = angleRad * Mathf.Rad2Deg;
                if (angleDeg > 0f && angleDeg <= 45f)
                {
                    cannon.cannonAngle = angleDeg;
                }
            }
        }

        int i = 0;
        foreach (CannonController cannon in leftCannons.Concat(rightCannons))
        {
            cannonSprites[i].fillAmount = 1 - (cannon.fireTimer / cannon.fireCooldown);
            i++;
        }
    }

    public void Salvo()
    {
        List<CannonController> cannons = facingLeft ? leftCannons : rightCannons;
        StartCoroutine(SalvoCannons(cannons.ToArray()));
    }
    IEnumerator SalvoCannons(CannonController[] cannons)
    {
        for (int i = 0; i < cannons.Length; i++)
        {
            if (cannons[i].fireTimer < cannons[i].fireCooldown)
            {
                AudioManager.global.PlayAudioOneShot(cannonEmpty, 0.3f);
                continue;
            }
            else
            {
                cannons[i].Fire();
                AudioClip clip = cannonSFX[Random.Range(0, cannonSFX.Length)];
                AudioManager.global.PlayAudioOneShot(clip);
            }
            if (i < cannons.Length - 1)
                yield return new WaitForSeconds(salvoInterval);
        }
    }
    [Button]
    void SalvoRight()
    {
        StartCoroutine(SalvoCannons(rightCannons.ToArray()));
    }
    [Button]
    void SalvoLeft()
    {
        StartCoroutine(SalvoCannons(leftCannons.ToArray()));
    }
}
