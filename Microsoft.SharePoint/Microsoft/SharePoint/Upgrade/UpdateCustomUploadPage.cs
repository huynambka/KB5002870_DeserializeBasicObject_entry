using System;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003309 RID: 13065
	[TargetSchemaVersion("15.0.6.0")]
	internal class UpdateCustomUploadPage : SPWebWssAction
	{
		// Token: 0x17009EA5 RID: 40613
		// (get) Token: 0x0601EB3C RID: 125756 RVA: 0x00A8BD65 File Offset: 0x00A89F65
		public override string Description
		{
			get
			{
				return "Update CustomUploadPage for all webs.";
			}
		}

		// Token: 0x0601EB3D RID: 125757 RVA: 0x00A8BD6C File Offset: 0x00A89F6C
		public override void Upgrade()
		{
			Regex regex = new Regex("^/_layouts/(\\d{2}/)?", RegexOptions.IgnoreCase | RegexOptions.Compiled);
			base.Log.InfoTag(2458646U, "Updating CustomUploadPage in site: {0}\r\nSite Url: {1}", new object[]
			{
				this.Web.Name,
				this.Web.Url
			});
			string customUploadPage = this.Web.CustomUploadPage;
			if (!string.IsNullOrEmpty(customUploadPage))
			{
				this.Web.CustomUploadPage = regex.Replace(customUploadPage, "/_layouts/15/");
				this.Web.Update();
			}
		}
	}
}
