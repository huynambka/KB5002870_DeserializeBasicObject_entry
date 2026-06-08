using System.Collections.Generic;

namespace Microsoft.SharePoint.WebControls;

internal class ListViewRibbonTabInfo
{
	private List<string> m_contextualGroupIds = new List<string>();

	private List<string> m_tabIds = new List<string>();

	private List<string> m_contextualGroupCommands = new List<string>();

	public List<string> ContextualGroupIds => m_contextualGroupIds;

	public List<string> ContextualGroupCommands => m_contextualGroupCommands;

	public List<string> TabIds => m_tabIds;

	public string InitialTabId { get; set; }
}
