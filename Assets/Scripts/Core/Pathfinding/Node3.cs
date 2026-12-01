using UnityEngine;

// 3D Node
public struct Node3
{
	public int x, y, z;
	
	public Node3(int x_, int y_, int z_) {
		x = x_;
		y = y_;
		z = z_;
	}
	public Node3(Vector3 vec) {
		x = Mathf.FloorToInt(vec.x);
		y = Mathf.FloorToInt(vec.y);
		z = Mathf.FloorToInt(vec.z);
	}
}
