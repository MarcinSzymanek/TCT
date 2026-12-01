using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

namespace GridEngine.UI {
	using Core;
	using System.Collections.Generic;
	/// <summary>
	/// TODO: Only Create Cards at combat starts (and maybe if new units are placed), instead of turn start
	/// </summary>
	public class UnitSelectionPanel : USingleton<UnitSelectionPanel>
	{
		[FormerlySerializedAs("UnitCardPrefab")] [SerializeField]
		private GameObject unitCardPrefab;
		
		private List<UnitCard> cardCache;
		private Dictionary<UnitCard, Unit> unitCardMapping;
		private UnitCard selectedUnitCard;

		void Awake()
		{
			cardCache = new List<UnitCard>(3);
			unitCardMapping = new Dictionary<UnitCard, Unit>();
		}

		void Start()
		{
			PlayerUnitSelector.Instance.PlayerTurnStart += OnPlayerTurnStart;
			PlayerUnitSelector.Instance.PlayerTurnEnd += OnPlayerTurnEnd;
			PlayerUnitSelector.Instance.UnitSelectedEvent += OnUnitSelected;
			PlayerUnitSelector.Instance.UnitDeselectedEvent += OnUnitDeselected;
		}
		
		private void OnPlayerTurnStart(UnitSegment selectable) {
			if(cardCache.Count < selectable.Count) {
				int iterations = selectable.Count - cardCache.Count;
				Debug.Log($"creating {iterations} unit cards");
				for(int i = 0; i < iterations; i++) {
					UnitCard newCard = Instantiate(unitCardPrefab, transform).GetComponent<UnitCard>();
					cardCache.Add(newCard);
				}
			}
			
			for (int i = 0; i < selectable.Count; i++)
			{
				var unit = selectable.Units[i];
				var unitCard = cardCache[i];
				unitCardMapping[unitCard] = unit;
				unitCard.AddClickCallback(() => OnCardClick(unitCard));
				unitCard.SetCardData(unit);
				unitCard.Show();
			}
			
			for(int i = selectable.Count; i < cardCache.Count; i++) {
				cardCache[i].Hide();
			}
		}

		private void OnCardClick(UnitCard card)
		{
			var unit = unitCardMapping[card];
			Debug.Log($"Trying to select unit: {unit.name}");
			PlayerUnitSelector.Instance.SelectUnit(unit);
		}

		private void OnUnitSelected(Unit unit)
		{
			if(selectedUnitCard != null)
				selectedUnitCard.ResetOutline();
			
			var card = unitCardMapping.First(x => x.Value == unit).Key;
			card.SetOutline();
			selectedUnitCard = card;
		}

		private void OnUnitDeselected()
		{
			if (selectedUnitCard == null) return;
			selectedUnitCard.ResetOutline();
		}
		
		private void OnPlayerTurnEnd() {
			foreach(var card in cardCache) {
				card.Hide();
			}
		}

	}
}
