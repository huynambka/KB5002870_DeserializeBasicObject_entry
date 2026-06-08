using System;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TableProviderConnectionPoint : ProviderConnectionPoint
{
	public TableProviderConnectionPoint(MethodInfo callbackMethod, Type interfaceType, Type controlType, string name, string id, bool allowsMultipleConnections)
		: base(callbackMethod, interfaceType, controlType, name, id, allowsMultipleConnections)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool GetEnabled(Control control)
	{
		Verify.ArgumentNotNull(control, "control", 0u, ULSCat.msoulscat_mosschart);
		return ((ChartWebPart)control).ConnectionPointEnabled;
	}
}
