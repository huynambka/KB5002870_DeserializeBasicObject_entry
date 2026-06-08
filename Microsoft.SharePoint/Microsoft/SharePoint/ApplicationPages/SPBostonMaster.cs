using System;
using System.Web.UI;

namespace Microsoft.SharePoint.ApplicationPages
{
	// Token: 0x02000F92 RID: 3986
	public class SPBostonMaster : SPMasterBase
	{
		// Token: 0x0600A25C RID: 41564 RVA: 0x0041AFA5 File Offset: 0x004191A5
		protected override void OnPreRender(EventArgs e)
		{
			if (SPContext.Current != null && SPContext.Current.IsWebWelcomePage)
			{
				this.HideControl("PageTitleInTitleArea");
			}
			base.OnPreRender(e);
		}

		// Token: 0x0600A25D RID: 41565 RVA: 0x0041AFCC File Offset: 0x004191CC
		private void HideControl(string id)
		{
			Control control = this.FindControl(id);
			if (control != null)
			{
				control.Visible = false;
			}
		}
	}
}
