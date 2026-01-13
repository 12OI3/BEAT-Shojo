using UnityEngine;
using static UnityEngine.InputSystem.InputAction;

public class PlayerController : MonoBehaviour
{

    public void OnMove(CallbackContext _context)
    {

        int id = PlayerManager.Instance.Controllers.FindIndex((int x) => x == _context.control.device.deviceId);
        if (id == -1)
            return;

        if (MenuManager.Instance != null && MenuManager.Instance.MoveInput(id, _context))
            return;

        PlayerManager.Instance.Players[id].TriggerInput(InputType.Move, _context);
    }

    public void OnJump(CallbackContext _context)
    {

        int id = PlayerManager.Instance.Controllers.FindIndex((int x) => x == _context.control.device.deviceId);
        if (id == -1)
            return;

        if (MenuManager.Instance != null && MenuManager.Instance.Confirm(id, _context))
            return;

        PlayerManager.Instance.Players[id].TriggerInput(InputType.Jump, _context);
    }
    
    public void OnSpecial(CallbackContext _context)
    {

        int id = PlayerManager.Instance.Controllers.FindIndex((int x) => x == _context.control.device.deviceId);
        if (id == -1)
            return;
            
        if (MenuManager.Instance != null && MenuManager.Instance.Confirm(id, _context))
            return;

        PlayerManager.Instance.Players[id].TriggerInput(InputType.Special, _context);
    }

    public void OnDash(CallbackContext _context)
    {

        int id = PlayerManager.Instance.Controllers.FindIndex((int x) => x == _context.control.device.deviceId);
        if (id == -1)
            return;
            
        if (MenuManager.Instance != null && MenuManager.Instance.Cancel(id, _context))
            return;

        PlayerManager.Instance.Players[id].TriggerInput(InputType.Dash, _context);
    }
}
