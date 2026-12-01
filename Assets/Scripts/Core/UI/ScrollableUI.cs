using UnityEngine;
using UnityEngine.UI;

public class ScrollableUI : MonoBehaviour, IScrollableUI
{
	[SerializeField]
	private Scrollbar scrollbar;
	
	public void OnUIScrollUp() {
		scrollbar.value += 0.1f;		
	}
	
	public void OnUIScrollDown() {
		scrollbar.value -= 0.1f;		
	}
}
