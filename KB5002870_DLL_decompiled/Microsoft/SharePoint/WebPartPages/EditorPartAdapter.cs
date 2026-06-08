using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public abstract class EditorPartAdapter : EditorPart
{
	public sealed override bool ApplyChanges()
	{
		return ApplyChangesInternal();
	}

	protected abstract bool ApplyChangesInternal();
}
