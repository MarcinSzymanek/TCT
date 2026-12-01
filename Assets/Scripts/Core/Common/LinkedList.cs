using UnityEngine;

namespace GridEngine.Core{
using System;
	public class LinkedList<T> where T: class {
		public Node<T> start;
		public Node<T> end;
		public int size;
		
		public LinkedList(){
			size = 0;
			start = null;
			end = null;
		}
		
		public void Add(T data_){
			if(start == null) {
				start = new Node<T>(data_);
				end = start;
				return;
			}
			
			Node<T> newNode = new Node<T>(data_);
			end.next = newNode;
			newNode.prev = end;
			end = newNode;
		}
	}
	
	public class Node<T> where T: class {
		public T data;
		public Node<T> next;
		public Node<T> prev;
		public Node(T data_){
			data = data_;
			next = null;
			prev = null;
		}
	}
}
