using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI.Design;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class DesignTimeHtmlProviderDesigner : ControlDesigner
{
	public override string GetDesignTimeHtml()
	{
		IComponent obj = base.Component;
		IDesignTimeHtmlProvider val = (IDesignTimeHtmlProvider)((obj is IDesignTimeHtmlProvider) ? obj : null);
		if (val != null)
		{
			return val.GetDesignTimeHtml();
		}
		return base.GetDesignTimeHtml();
	}
}
