using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web.UI.Design;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002261 RID: 8801
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class SPVersionedPlaceHolderDesigner : ContainerControlDesigner
	{
		// Token: 0x060158AE RID: 88238 RVA: 0x0084527A File Offset: 0x0084347A
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			this.FrameStyle.Reset();
		}

		// Token: 0x1700664B RID: 26187
		// (get) Token: 0x060158AF RID: 88239 RVA: 0x0084528E File Offset: 0x0084348E
		public override string FrameCaption
		{
			[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
			get
			{
				return "";
			}
		}

		// Token: 0x060158B0 RID: 88240 RVA: 0x00845298 File Offset: 0x00843498
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		public override string GetDesignTimeHtml(DesignerRegionCollection regions)
		{
			VersionedPlaceHolder versionedPlaceHolder = base.Component as VersionedPlaceHolder;
			if (versionedPlaceHolder != null && !versionedPlaceHolder.Visible)
			{
				return string.Empty;
			}
			return base.GetDesignTimeHtml(regions);
		}
	}
}
