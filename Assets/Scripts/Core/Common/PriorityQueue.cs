using UnityEngine;
using System.Collections.Generic;

namespace GridEngine.Core {
	using System;
	using System.Collections.Generic;

	public class PriorityQueue<T>
	{
		private readonly List<(T item, int priority)> heap = new();

		public int Count => heap.Count;

		public void Enqueue(T item, int priority)
		{
			heap.Add((item, priority));
			HeapifyUp(heap.Count - 1);
		}

		public T Dequeue()
		{
			if (heap.Count == 0)
				throw new InvalidOperationException("Queue is empty");

			// Debug.Log($"Dequeue item with priority: {heap[0].priority}");
			T result = heap[0].item;

			var last = heap[^1];
			heap.RemoveAt(heap.Count - 1);

			if (heap.Count > 0)
			{
				heap[0] = last;
				HeapifyDown(0);
			}

			return result;
		}

		public T Peek()
		{
			if (heap.Count == 0)
				throw new InvalidOperationException("Queue is empty");

			return heap[0].item;
		}

		private void HeapifyUp(int index)
		{
			while (index > 0)
			{
				int parent = (index - 1) / 2;

				if (heap[index].priority >= heap[parent].priority)
					break;

				(heap[index], heap[parent]) = (heap[parent], heap[index]);
				index = parent;
			}
		}

		private void HeapifyDown(int index)
		{
			int lastIndex = heap.Count - 1;

			while (true)
			{
				int left = index * 2 + 1;
				int right = index * 2 + 2;
				int smallest = index;

				if (left <= lastIndex && heap[left].priority < heap[smallest].priority)
					smallest = left;

				if (right <= lastIndex && heap[right].priority < heap[smallest].priority)
					smallest = right;

				if (smallest == index)
					break;

				(heap[index], heap[smallest]) = (heap[smallest], heap[index]);
				index = smallest;
			}
		}
	}
}

