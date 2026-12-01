using System.Collections.Generic;
using System.Text;
using GridEngine.UI.Tooltips;
using UnityEngine;
using UnityEngine.UI;

public class TooltipPopulator : MonoBehaviour
{
    public TMPro.TextMeshProUGUI stats;
    public TMPro.TextMeshProUGUI header;
    public TMPro.TextMeshProUGUI subheader;
    public TMPro.TextMeshProUGUI mainContent;
    
    public void SetContent(TooltipData data)
    {
        header.text = data.Header;
        subheader.text = data.SubHeader;
        mainContent.text = data.MainContent;
        stats.text = DeserializeDictionary(data.Stats);
    }

    public string DeserializeDictionary(Dictionary<string, string> dict)
    {
        StringBuilder sb = new();
        foreach (var kvpair in dict)
        {
            sb.AppendLine($"{kvpair.Key}:  {kvpair.Value}");
        }

        return sb.ToString();
    }
}
