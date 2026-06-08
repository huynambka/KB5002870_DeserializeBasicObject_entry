using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI.Design;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public sealed class SPVersionedPlaceHolderDesigner : ContainerControlDesigner
{
	public override string FrameCaption
	{
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		get
		{
			return "";
		}
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public override void Initialize(IComponent component)
	{
		base.Initialize(component);
		FrameStyle.Reset();
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public override string GetDesignTimeHtml(DesignerRegionCollection regions)
	{
		if (base.Component is VersionedPlaceHolder { Visible: false })
		{
			return string.Empty;
		}
		return base.GetDesignTimeHtml(regions);
	}
}
