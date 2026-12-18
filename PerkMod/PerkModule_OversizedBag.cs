using System.Collections.Generic;
using UnityEngine;

namespace BobotsPerkMod;

public class PerkModule_OversizedBag : PerkModule
{
    public override void Initialize(Perk p, bool firstTime)
	{
		base.Initialize(p, firstTime);
		ViewSway.RecieveGlobalImpulse += ReceiveGlobalImpulse;
	}

	public override void OnDestroy(Perk p)
	{
		base.OnDestroy(p);
		ViewSway.RecieveGlobalImpulse -= ReceiveGlobalImpulse;
	}

	readonly List<Item_Object> itemObjectsCached = new List<Item_Object>();
	
	void ReceiveGlobalImpulse(Vector3 obj)
	{
		impulse += obj;
	}
    
	public override void Update()
	{
		base.Update();
		var inv = perk.player.inventory;
		
		itemObjectsCached.Clear();
		foreach (var t in inv.bagItems)
		{
			var dropObject = t.GetDropObject();
			if (dropObject && dropObject.gameObject.activeSelf)
			{
				itemObjectsCached.Add(dropObject);
			}
		}
		foreach (var t in itemObjectsCached)
		{
			var itemTransform = t.transform;
			
			MoveItemAwayFromPoint(itemTransform.localPosition.normalized * 1.6f, 3, 1f, false);
			/*foreach (Inventory.Pouch pouch in inv.pouches)
			{
				Vector3 correctedPosition = pouch.GetCorrectedPosition();
				if (Vector3.Distance(correctedPosition, itemTransform.localPosition) < minDistance * 0.6f)
				{
					if (pouch.CanAddItemToPouch(list[j].itemData) && list[j].gameObject.activeSelf)
					{
						pouch.AddItemToPouch(list[j].itemData);
					}
					else if (pouch.pouchItems.Contains(list[j].itemData))
					{
						itemTransform.localPosition = correctedPosition;
						num = Mathf.Min(num, 0.8f);
					}
					else if (list[j].gameObject.activeSelf)
					{
						bagCurrentColor = Color.red;
						MoveItemAwayFromPoint(correctedPosition, minDistance, moveSpeed * 0.25f);
						num = Mathf.Min(num, 1.3f);
						itemTransform.localPosition = Vector3.Normalize(itemTransform.localPosition) * 1.6f;
					}
				}
			}
			foreach (Inventory.Pocket pocket in pockets)
			{
				float f = 1f + player.curBuffs.GetBuff("addPocketCapacity");
				float buff = player.curBuffs.GetBuff("addPocketBigItemCapacity");
				pocket.pouch.maxCapacity = Mathf.CeilToInt(f);
				pocket.pouch.maxLargeCapacity = Mathf.CeilToInt(buff);
				Vector3 vector2 = pocket.transform.localPosition.normalized * 1.6f;
				if (Vector3.Distance(vector2, itemTransform.localPosition) < minDistance * 1f)
				{
					if (pocket.pouch.pouchItems.Contains(list[j].itemData))
					{
						Mathf.Min(Vector3.Distance(itemTransform.localPosition, vector2) * 3f, 1f);
						MoveItemAwayFromPoint(vector2, minDistance, (0f - moveSpeed) * 8f, multiplyByDistance: true);
						num = Mathf.Min(num, 0.8f);
					}
					else
					{
						num = Mathf.Min(num, 1.3f);
						MoveItemAwayFromPoint(vector2, minDistance, moveSpeed * 1f);
					}
				}
			}*/
			//itemTransform.localScale = Vector3.Lerp(itemTransform.localScale, Vector3.one * 1.3f * t.itemData.inventoryScale, Time.deltaTime * 6f);
			//inv.NormalizeItemPositions();
			void MoveItemAwayFromPoint(Vector3 point, float radius, float moveSpeed, bool multiplyByDistance)
			{
				itemTransform.localPosition += impulse * moveSpeed * Time.deltaTime;
				
				var vector = (inv.inventoryCenterLocator.localPosition - itemTransform.localPosition).normalized * moveSpeed * Time.deltaTime;
				vector.z = 0f;
				itemTransform.localPosition += vector * 0.5f;
				
				itemTransform.localPosition = Vector3.Normalize(itemTransform.localPosition) * 1.6f;
			}
		}
		itemObjectsCached.Clear();
		impulse = Vector3.Lerp(impulse, Vector3.zero, Time.deltaTime * impulseRecoveryRate);
	}

	public float impulseRecoveryRate;
	Vector3 impulse;
}
