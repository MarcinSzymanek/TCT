using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;

public class RotatingBuffer<T> where T : class
{
	private List<T> buffer;
	private int index = 0;
	private int iterations = 0;
	private IComparer<T> compareMethod;
	
	private T? tempElement = null;
	public int Iterations {get => iterations;}

	public RotatingBuffer(IComparer<T> compareMethod_) {
		compareMethod = compareMethod_;
		buffer = new List<T>();
	}
	
	public RotatingBuffer(IComparer<T> compareMethod_, ICollection<T> items) {
		compareMethod = compareMethod_;
		buffer = items.ToList();
		InitialSort();
	}
	
	public void Fill(ICollection<T> items) {
		buffer = items.ToList();
		InitialSort();
	}
	
	public void AddTemp(T element) {
		if(tempElement != null) Debug.LogWarning("Multiple extra elements are not supported");
		tempElement = element;
	}
	
	private void InitialSort() {
		buffer.Sort(compareMethod);
	}
	
	private void Sort() {
		T selected = buffer[index];
		buffer.Sort(compareMethod);
		index = buffer.IndexOf(selected);
	}
	
	private void ThrowOnBufferEmpty() {
		if(buffer.Count == 0) {
			Debug.LogWarning("Buffer is empty");
			throw new InvalidOperationException();
		}
	}
	
	public void AddItem(T item) {
		buffer.Add(item);
		Sort();
	} 
	
	public T? Current() => buffer.Count > 0? buffer[index] : null;
	
	public T Next() {
		if(tempElement != null) {
			T item = tempElement;
			tempElement = null;
			return item;
		}
	
		ThrowOnBufferEmpty();
	
		index++;
		if(index >= buffer.Count) {
			index = 0;
			iterations++;
		}
		return buffer[index];
	}
	
	public void Override(T item) {
		if(!buffer.Contains(item)) {
			Debug.LogError($"Item {item} does not exist in the buffer");
			return;
		}
		index = buffer.IndexOf(item);
	}
	
}
