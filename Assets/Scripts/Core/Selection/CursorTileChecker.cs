using UnityEngine;
using GridEngine.Core;
			

namespace GridEngine.Core {
	using Input = UnityEngine.Input;
	using NodeCallback = System.Action<Pos2, Node2?>;
	using UnitCallback = System.Action<Pos2, Unit?>;
	/// <summary>
	/// Follows cursor around and emits events when the tile under cursor changes
	/// </summary>
	public class CursorTileChecker : USingleton<CursorTileChecker>
	{
		public Grid Grid;
		[SerializeField]
		private Node2? trackedNode = null;
		[SerializeField]
		private Unit? trackedUnit = null;
		
		public event NodeCallback NodeChangedEvent;
		public event UnitCallback UnitChangedEvent;

		public int trackedX;
		public int trackedY;
		
		private Pos2 GetCurrentCellPos() {
			Vector3 worldPos = Camera.main.ScreenToWorldPoint(UnityEngine.Input.mousePosition);
			Vector3Int cellPos = Grid.WorldToCell(worldPos);
			return new Pos2(cellPos.x, cellPos.y);
		}
		
		public void Subscribe(NodeCallback cb) {
			NodeChangedEvent += cb;
		}
		
		public void Subscribe(UnitCallback cb) {
			UnitChangedEvent += cb;
		}
		
		public void Unsubscribe(NodeCallback cb) {
			NodeChangedEvent -= cb;
		}

		public void Unsubscribe(UnitCallback cb) {
			UnitChangedEvent -= cb;
		}
		
		public void FixedUpdate()
		{
			bool updateNode = false;
			bool updateUnit = false;
			Pos2 pos = GetCurrentCellPos();
			Node2? node = GridMap.Instance.TryGetNode(in pos);
			if(trackedNode != node) {
				trackedNode = node;
				trackedX = pos.x;
				trackedY = pos.y;
				updateNode = true;
			}
			
			Unit? unit = UnitMap.Instance.CheckPosition(pos);
			if(unit != trackedUnit) {
				trackedUnit = unit;
				updateUnit = true;
			}
			
			if (updateUnit)
			{
				UnitChangedEvent?.Invoke(new Pos2(in pos), unit);
			}

			if (updateNode)
			{
				NodeChangedEvent?.Invoke(new Pos2(in pos), node);
			}

		}
		
		protected override void OnDestroy() {
			NodeChangedEvent = null;
			UnitChangedEvent = null;
		}
	}
}