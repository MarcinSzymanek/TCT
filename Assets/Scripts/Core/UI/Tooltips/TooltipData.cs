using System.Collections.Generic;

namespace GridEngine.UI.Tooltips
{
    /// <summary>
    /// Data class for storing tooltip information
    /// </summary>
    public class TooltipData
    {
        public string Header { get; private set; }
        public string SubHeader { get; private set; }
        public string MainContent { get; private set; }
        public Dictionary<string, string> Stats { get; set; }
        public TooltipData(string header, string subheader, string maincontent, Dictionary<string, string> stats)
        {
            Header = header;
            SubHeader = subheader;
            MainContent = maincontent;
            Stats = stats;
        }
    }
}