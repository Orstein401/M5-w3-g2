using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(menuName = "ItemGame/Teleport/teleportRing")]
public class TeleportItem : SoItem
{
    public override void UseItem(GameObject player)
    {
        player.transform.position = new Vector3(0, player.transform.position.y, 0);
    }
}
