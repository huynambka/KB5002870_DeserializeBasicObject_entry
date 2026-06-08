using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ContentDBManagmentPage : ApplicationsManagementPage
{
	protected WebApplicationSelector Selector;

	protected ToolBarButton NewDbLink;

	public void OnContextChange(object sender, EventArgs e)
	{
		if ((SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem == (SPPersistedObject)null)
		{
			NewDbLink.NavigateUrl = string.Empty;
		}
		else
		{
			NewDbLink.NavigateUrl = Selector.AppendWebApplicationIdToUrl("/_admin/newcntdb.aspx");
		}
	}
}
