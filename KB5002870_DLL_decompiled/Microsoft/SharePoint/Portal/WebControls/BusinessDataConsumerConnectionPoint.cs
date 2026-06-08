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
public sealed class BusinessDataConsumerConnectionPoint : ConsumerConnectionPoint
{
	public BusinessDataConsumerConnectionPoint(MethodInfo callbackMethod, Type interfaceType, Type controlType, string displayName, string id, bool allowsMultipleConnections)
		: base(callbackMethod, interfaceType, controlType, displayName, id, allowsMultipleConnections)
	{
	}

	public override bool GetEnabled(Control control)
	{
		BusinessDataActionsWebPart businessDataActionsWebPart = null;
		BusinessDataWebPart businessDataWebPart = control as BusinessDataWebPart;
		bool result = false;
		try
		{
			if (businessDataWebPart != null)
			{
				result = businessDataWebPart.CanConnect(isProvider: false);
			}
			else if (control is BusinessDataActionsWebPart businessDataActionsWebPart2)
			{
				result = businessDataActionsWebPart2.CanConnect();
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}
}
