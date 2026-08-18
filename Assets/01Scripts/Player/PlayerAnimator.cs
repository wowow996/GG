using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    private static readonly int Run = Animator.StringToHash("Run");
    public static   PlayerAnimator Instance;
    private Animator _anim;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        _anim = GetComponent<Animator>();
    }
    
    public void PlRun()
    {
        _anim.SetBool(Run, true);
    }

    public void PlIdle()
    {
        _anim.SetBool(Run, false);
    }
}
