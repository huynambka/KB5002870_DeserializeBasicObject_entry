using System.Security.Permissions;
using System.Web.UI;

namespace Microsoft.Office.Server.Search.Extended.Administration.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal sealed class ControlTemplate : ITemplate
{
	private Control parentControl;

	public ControlTemplate(Control parentControl)
	{
		this.parentControl = parentControl;
	}

	public void InstantiateIn(Control container)
	{
		if (container != null && container.Controls != null && parentControl != null)
		{
			container.Controls.Add(parentControl);
		}
	}
}
