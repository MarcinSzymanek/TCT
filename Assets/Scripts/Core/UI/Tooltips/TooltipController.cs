using System.Collections.Generic;
using GridEngine.Core;
using UnityEngine;

namespace GridEngine.UI.Tooltips
{
    public class TooltipController : USingleton<TooltipController>
    {
        public TooltipPopulator populator;
        private CanvasGroup canvasGroup;
        
        private Vector3 defaultOffset;
        
        void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            
            Dictionary<string, string> stats = new Dictionary<string, string>()
            {
                { "Damage", "10 - 14" },
                { "To hit", "+0" },
            };
            var data = new TooltipData("Test Tooltip", "subheader", "This is a test of a tooltip\n \n This is it.", stats);
            defaultOffset = new Vector3(10, 10, 0);
            
            populator.SetContent(data);
        }

        public void SetTooltip(TooltipData data, RectTransform targetUiElement, TooltipPosition tooltipPosition = TooltipPosition.TopCenter, Vector3? offset = null)
        {
            Debug.Log($"SetTooltip for data {data.Header}");
            populator.SetContent(data);
            Vector3 customOffset = offset ?? Vector3.zero;
            transform.position = new Vector3(targetUiElement.position.x + customOffset.x,  targetUiElement.position.y + customOffset.y, 0);
            Canvas.ForceUpdateCanvases();
            canvasGroup.alpha = 1;
        }

        public void HideTooltip()
        {
            canvasGroup.alpha = 0;
        }
    }
    
    public enum TooltipPosition 
    {
        TopCenter,
        BottomCenter
    }
}
