using System;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class KpiListFilterConsumerConnectionPoint : ConsumerConnectionPoint
{
	public KpiListFilterConsumerConnectionPoint(MethodInfo callbackMethod, Type interfaceType, Type controlType, string displayName, string id, bool allowsMultipleConnections)
		: base(callbackMethod, interfaceType, controlType, displayName, id, allowsMultipleConnections)
	{
	}

	public override bool GetEnabled(Control control)
	{
		bool result = false;
		if (control is KPIListWebPart kPIListWebPart)
		{
			result = kPIListWebPart.CanConnectFilter;
		}
		else if (control is IndicatorWebpart indicatorWebpart)
		{
			result = indicatorWebpart.CanConnectFilter;
		}
		return result;
	}
}
