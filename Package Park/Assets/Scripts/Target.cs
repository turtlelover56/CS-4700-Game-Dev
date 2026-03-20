using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField]
    private int _targetIndex;
    public int TargetIndex => _targetIndex;

    public bool Deliver(int packageIndex)
    {
        if (packageIndex == _targetIndex)
        {
            // Success animation
            return true;
        } else
        {
            // Die
            return false;
        }
    }
}
