using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;

public class Test : MonoBehaviour
{
	[SerializeField]
	private Transform cameraTarget;

	public Vector3 joystickDirection = Vector3.zero;

	private void Update()
	{
		RefreshJoystickDirection();
		base.transform.position = cameraTarget.position + joystickDirection * 10f;
    }

	public void RefreshJoystickDirection()
	{
        joystickDirection = new Vector3(CrossPlatformInputManager.GetAxis("Horizontal"), 0f, CrossPlatformInputManager.GetAxis("Vertical"));

#if UNITY_STANDALONE || UNITY_EDITOR
        if(Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
        {
            joystickDirection = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
        }
#endif
    }
}
