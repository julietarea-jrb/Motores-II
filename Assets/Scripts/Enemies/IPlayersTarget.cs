using System.Collections.Generic;
using UnityEngine;

public interface IPlayersTarget
{
    List<Entity> GetPlayersInRange(Transform origin);
}
