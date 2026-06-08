using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WebPartContextualInfo
{
	private List<WebPartRibbonContextualGroup> m_contextualGroups;

	private List<WebPartRibbonTab> m_tabs;

	public IList<WebPartRibbonContextualGroup> ContextualGroups => m_contextualGroups;

	public IList<WebPartRibbonTab> Tabs => m_tabs;

	public string InitPageComponentScript { get; set; }

	public bool ConvertableToNormalTab { get; set; }

	public string PageComponentId { get; set; }

	public bool AllowFirstTabOverride { get; set; }

	internal string StorageId { get; set; }

	public WebPartContextualInfo()
	{
		m_contextualGroups = new List<WebPartRibbonContextualGroup>();
		m_tabs = new List<WebPartRibbonTab>();
		AllowFirstTabOverride = false;
	}
}
