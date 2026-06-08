using System;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.ApplicationRuntime;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D14 RID: 11540
	public sealed class AllowFraming : WebPart
	{
		// Token: 0x0601BEEE RID: 114414 RVA: 0x0097CD58 File Offset: 0x0097AF58
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Context != null && !this.Context.Items.Contains(SPRequestModule.AllowFramingFlag))
			{
				this.Context.Items.Add(SPRequestModule.AllowFramingFlag, "1");
			}
			if (this.Visible)
			{
				this.Visible = false;
			}
		}
	}
}
