using System;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class BusinessDataProviderConnectionPoint : ProviderConnectionPoint
{
	public BusinessDataProviderConnectionPoint(MethodInfo callbackMethod, Type interfaceType, Type controlType, string displayName, string id, bool allowsMultipleConnections)
		: base(callbackMethod, interfaceType, controlType, displayName, id, allowsMultipleConnections)
	{
	}

	public override bool GetEnabled(Control control)
	{
		bool result = false;
		if (control is BusinessDataWebPart businessDataWebPart)
		{
			try
			{
				result = businessDataWebPart.CanConnect(isProvider: true);
			}
			catch
			{
				result = false;
			}
		}
		else if (control is BusinessDataItemBuilder)
		{
			result = true;
		}
		return result;
	}
}
