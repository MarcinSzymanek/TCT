using UnityEngine;
using UnityEngine.UI;

namespace GridEngine.UI {
	using Core;
	public class UnitCard : MonoBehaviour
	{
		private int ap;
		private int initiative;
		private CanvasGroup group;
		private Outline outline;
		private Button button;
		
		// UI components
		[SerializeField]
		private Image spriteImage;
		[SerializeField]
		private TMPro.TextMeshProUGUI nameTextField;
		[SerializeField]
		private TMPro.TextMeshProUGUI apTextField;
		[SerializeField]
		private TMPro.TextMeshProUGUI initiativeTextField;

		void Awake() {
			group = GetComponent<CanvasGroup>();
			outline = GetComponent<Outline>();
			button = GetComponent<Button>();
		}

		public void SetCardData(IUnitView unitData) {
			nameTextField.text = unitData.Name;
			spriteImage.sprite = unitData.Sprite;
			
			initiative = unitData.Initiative;
			initiativeTextField.text = initiative.ToString();
			ap = unitData.Ap;
		}

		public void SetOutline()
		{
			outline.enabled = true;
		}
		
		public void ResetOutline()
		{
			outline.enabled = false;
		}
		
		public void Hide() {
			group.alpha = 0;
		}
		
		public void Show() {
			group.alpha = 1;
		}

		public void AddClickCallback(System.Action callback)
		{
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(() =>
			{
				Debug.Log($"{nameTextField.text} Card Clicked");
				callback();
			});
		}
	}
}