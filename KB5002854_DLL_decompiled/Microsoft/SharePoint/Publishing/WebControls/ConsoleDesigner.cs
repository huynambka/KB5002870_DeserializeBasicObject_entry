using System.Security.Permissions;
using System.Web.UI.Design;

namespace Microsoft.SharePoint.Publishing.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class ConsoleDesigner : ControlDesigner
{
	public override string GetDesignTimeHtml()
	{
		return "";
	}
}
