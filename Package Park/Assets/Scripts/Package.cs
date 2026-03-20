using UnityEngine;

public class Package : MonoBehaviour
{
    [SerializeField]
    private int _packageIndex;
    public int PackageIndex => _packageIndex;
    /* Same as:
    [field:SerializeField]
    public int PackageIndex
    {
        get;
        private set;
    } */
}
