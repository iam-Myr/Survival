using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private GameObject weapon;

    InputAction attackAction;
    void Start()
    {
        attackAction = InputSystem.actions.FindAction("Attack");
        weapon.SetActive(false);
    }


    void Update()
    {
        // Πατάμε κλικ: εμφανίζεται
        if (attackAction.WasPressedThisFrame())
        {
            Debug.Log("Attack!");
            weapon.SetActive(true);
        }

        // Αφήνουμε το κλικ: εξαφανίζεται
        if (attackAction.WasReleasedThisFrame())
        {
            weapon.SetActive(false);
        }
    }
}
