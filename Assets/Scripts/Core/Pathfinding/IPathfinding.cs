using UnityEngine;
using System.Collections.Generic;

namespace Pathfinding{
	public interface IPathfinding<T>
	{
		public List<T> GetPath(T start, T target);
	}
}
