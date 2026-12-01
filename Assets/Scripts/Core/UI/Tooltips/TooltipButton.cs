using GridEngine.UI.Tooltips;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GridEngine.Core.UI.Tooltips
{
    /// <summary>
    /// A button which triggers a callback when mouse enters or exits it 
    /// </summary>
    public class TooltipButton : Button
    {
        private TooltipData tooltipData;
        private RectTransform rectTransform;
        [SerializeField]
        public Vector3 TooltipOffset;

        protected override void Awake()
        {
            base.Awake();
            rectTransform = GetComponent<RectTransform>();
            TooltipOffset = new Vector3(10, 20, 0);
        }
        
        public override void OnPointerEnter(PointerEventData eventData)
        {
            TooltipController.Instance.SetTooltip(tooltipData, rectTransform, TooltipPosition.TopCenter, TooltipOffset);
            base.OnPointerEnter(eventData);
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            TooltipController.Instance.HideTooltip();
            base.OnPointerExit(eventData);
        }
        
        public void SetTooltipData(TooltipData data)
        {
            tooltipData = data;
        }
    }
}