using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DocumentConversionsLoadBalancerPicker : DropDownList
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs eventArgs)
	{
		base.OnInit(eventArgs);
		Items.Clear();
		Items.Add(new ListItem(SPResource.GetString("DocConvLoadBalancerPickerNoneSelected"), Guid.Empty.ToString().ToLower(CultureInfo.InvariantCulture)));
		foreach (SPServer server in SPFarm.Local.Servers)
		{
			foreach (SPServiceInstance serviceInstance in server.ServiceInstances)
			{
				SPLoadBalancerServiceInstance sPLoadBalancerServiceInstance = serviceInstance as SPLoadBalancerServiceInstance;
				if (sPLoadBalancerServiceInstance != null && sPLoadBalancerServiceInstance.Status == SPObjectStatus.Online)
				{
					Items.Add(new ListItem(server.Name, server.Id.ToString().ToLower(CultureInfo.InvariantCulture)));
				}
			}
		}
	}

	public void SelectCurrentLoadBalancer(Guid idServer)
	{
		string text = idServer.ToString().ToLower(CultureInfo.InvariantCulture);
		for (int i = 0; i < Items.Count; i++)
		{
			if (Items[i].Value == text)
			{
				SelectedIndex = i;
				break;
			}
		}
	}
}
