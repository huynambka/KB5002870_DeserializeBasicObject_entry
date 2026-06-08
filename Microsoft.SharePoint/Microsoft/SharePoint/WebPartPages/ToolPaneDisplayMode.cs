using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F70 RID: 12144
	internal class ToolPaneDisplayMode : WebPartDisplayMode
	{
		// Token: 0x0601D72D RID: 120621 RVA: 0x00A231FD File Offset: 0x00A213FD
		protected ToolPaneDisplayMode(string name)
			: base(name)
		{
		}

		// Token: 0x170097B3 RID: 38835
		// (get) Token: 0x0601D72E RID: 120622 RVA: 0x00A23206 File Offset: 0x00A21406
		public override bool AssociatedWithToolZone
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170097B4 RID: 38836
		// (get) Token: 0x0601D72F RID: 120623 RVA: 0x00A23209 File Offset: 0x00A21409
		public override bool AllowPageDesign
		{
			get
			{
				return true;
			}
		}
	}
}
