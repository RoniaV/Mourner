using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Hosts states that need access to Unity callbacks or coroutines and delegates transition rules to the derived machine.
/// </summary>
public abstract class FSM : MonoBehaviour
{
    public abstract void ChangeState(int state);
}
