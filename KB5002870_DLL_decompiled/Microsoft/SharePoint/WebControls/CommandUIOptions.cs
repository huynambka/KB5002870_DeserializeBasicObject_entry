using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CommandUIOptions : SPControl
{
	public string AddTabs { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current != null && !string.IsNullOrEmpty(AddTabs))
		{
			string[] array = AddTabs.Split(';');
			string[] array2 = array;
			foreach (string tabId in array2)
			{
				current.MakeTabAvailable(tabId);
			}
		}
	}
}
