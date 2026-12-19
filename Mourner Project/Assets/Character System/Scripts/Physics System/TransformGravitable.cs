using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Applies the velocity accumulator directly to the transform position on each physics tick.
/// </summary>
public class TransformGravitable : GravitableObject
{
    protected override void FixedUpdate()
    {
        base.FixedUpdate();

        transform.position += velocity;
    }
}
