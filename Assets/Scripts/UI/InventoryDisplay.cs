using System.Collections;
using TMPro;
using UnityEngine;

public class InventoryDisplay : MonoBehaviour
{
	[Header("UI Slots")]
	[SerializeField] private TextMeshProUGUI headText;
	[SerializeField] private TextMeshProUGUI chestText;
	[SerializeField] private TextMeshProUGUI legsText;
	[SerializeField] private TextMeshProUGUI weaponText;
	[SerializeField] private TextMeshProUGUI accessoryText;

	[Header("Refresh Settings")]
	[SerializeField] private float refreshIntervalSeconds = 1f;

	private PlayerInventory _inventory;
	private Coroutine _refreshRoutine;

	private void Awake()
	{
		_inventory = PlayerInventory.Instance;
	}

	private void OnEnable()
	{
		StartRefreshing();
	}

	private void OnDisable()
	{
		StopRefreshing();
	}

	private void StartRefreshing()
	{
		if (_refreshRoutine == null)
		{
			_refreshRoutine = StartCoroutine(RefreshLoop());
		}
	}

	private void StopRefreshing()
	{
		if (_refreshRoutine != null)
		{
			StopCoroutine(_refreshRoutine);
			_refreshRoutine = null;
		}
	}

	private IEnumerator RefreshLoop()
	{
		var wait = new WaitForSeconds(refreshIntervalSeconds);
		while (true)
		{
			UpdateDisplay();
			yield return wait;
		}
	}

	public void UpdateDisplay()
	{
		if (_inventory == null)
		{
			_inventory = PlayerInventory.Instance;
			if (_inventory == null)
			{
				return; // inventory not ready yet
			}
		}

		SetText(headText, Slot.Head);
		SetText(chestText, Slot.Chest);
		SetText(legsText, Slot.Legs);
		SetText(weaponText, Slot.Weapon);
		SetText(accessoryText, Slot.Accessory);
	}

	private void SetText(TextMeshProUGUI text, Slot slot)
	{
		if (text == null) return;

		ItemBase item = _inventory.GetItemOnSlot(slot);
		string slotLabel = slot.ToString();
		text.text = item != null ? $"{slotLabel}: {item.itemName}" : $"{slotLabel}: Empty";
	}
}
