using UnityEngine;

namespace GridEngine.Tiles {
	[CreateAssetMenu(menuName = "Grid/Tile Data")]
	public class TileData : ScriptableObject {
		public bool fullyBlocked;
		public bool blockFlying;
		public Directions blockedMoveDir;
		public Directions blockedProjectileDir;
		public int apCost;
	}
}
