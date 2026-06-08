using System;
using System.Security.Permissions;
using System.Web.UI.Design;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F65 RID: 12133
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal sealed class ToolPaneWebZoneDesigner : ControlDesigner
	{
		// Token: 0x17009792 RID: 38802
		// (get) Token: 0x0601D69A RID: 120474 RVA: 0x00A1DD9C File Offset: 0x00A1BF9C
		protected override bool UsePreviewControl
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601D69B RID: 120475 RVA: 0x00A1DD9F File Offset: 0x00A1BF9F
		public override string GetDesignTimeHtml()
		{
			return base.CreatePlaceHolderDesignTimeHtml();
		}
	}
}
