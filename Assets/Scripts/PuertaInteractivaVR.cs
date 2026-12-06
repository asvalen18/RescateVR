
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class PuertaInteractivaVR : MonoBehaviour
{
    [Header("Configuracion de la puerta")]
    [SerializeField] private HingeJoint bisagra;
    [SerializeField] private float anguloAbierta = 90f;
    [SerializeField] private float velocidadMotor = 100f;
    [SerializeField] private float fuerzaMotor = 100f;

    private XRGrabInteractable agarrable;
    private bool abierta = false;
    private bool enMovimiento = false;

    private void Awake()
    {
        agarrable = GetComponent<XRGrabInteractable>();

        if (bisagra == null)
        {
            Debug.LogError(
                "PuertaInteractivaVR: asigna el Hinge Joint de Puerta01.",
                this
            );
            enabled = false;
            return;
        }

        bisagra.useMotor = false;
        bisagra.useLimits = true;

        JointLimits limites = bisagra.limits;
        limites.min = 0f;
        limites.max = anguloAbierta;
        bisagra.limits = limites;
    }

    private void OnEnable()
    {
        if (agarrable == null)
            agarrable = GetComponent<XRGrabInteractable>();

        if (agarrable != null)
            agarrable.selectEntered.AddListener(AlAgarrar);
    }

    private void OnDisable()
    {
        if (agarrable != null)
            agarrable.selectEntered.RemoveListener(AlAgarrar);
    }

    private void AlAgarrar(SelectEnterEventArgs args)
    {
        if (enMovimiento)
            return;

        abierta = !abierta;
        enMovimiento = true;

        JointMotor motor = bisagra.motor;
        motor.force = fuerzaMotor;
        motor.freeSpin = false;
        motor.targetVelocity = abierta
            ? velocidadMotor
            : -velocidadMotor;

        bisagra.motor = motor;
        bisagra.useMotor = true;
    }

    private void FixedUpdate()
    {
        if (!enMovimiento)
            return;

        float objetivo = abierta ? anguloAbierta : 0f;

        if (Mathf.Abs(bisagra.angle - objetivo) < 3f)
        {
            bisagra.useMotor = false;
            enMovimiento = false;
        }
    }
}
