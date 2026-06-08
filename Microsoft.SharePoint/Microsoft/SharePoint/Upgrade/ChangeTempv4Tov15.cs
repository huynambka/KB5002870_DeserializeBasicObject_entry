using System;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200330D RID: 13069
	[TargetSchemaVersion("15.0.16.0")]
	internal class ChangeTempv4Tov15 : SPWebWssAction
	{
		// Token: 0x17009EA9 RID: 40617
		// (get) Token: 0x0601EB48 RID: 125768 RVA: 0x00A8BFC6 File Offset: 0x00A8A1C6
		public override string Description
		{
			get
			{
				return "Update tempv4 to seattle.master.";
			}
		}

		// Token: 0x0601EB49 RID: 125769 RVA: 0x00A8BFD0 File Offset: 0x00A8A1D0
		public override void Upgrade()
		{
			SPWeb web = this.Web;
			string text = web.MasterUrl;
			string text2 = web.CustomMasterUrl;
			if (text.IndexOf("tempv4.master", StringComparison.OrdinalIgnoreCase) != -1)
			{
				text = Regex.Replace(text, "old/tempv4.master", "seattle.master", RegexOptions.IgnoreCase);
				text = Regex.Replace(text, "tempv4.master", "seattle.master", RegexOptions.IgnoreCase);
				web.MasterUrl = text;
				base.Log.InfoTag(2458651U, "Setting site: {0} with tempv4.master as MasterUrl to seattle.master.", new object[] { web.Url });
			}
			if (text2.IndexOf("tempv4.master", StringComparison.OrdinalIgnoreCase) != -1)
			{
				text2 = Regex.Replace(text2, "old/tempv4.master", "seattle.master", RegexOptions.IgnoreCase);
				text2 = Regex.Replace(text2, "tempv4.master", "seattle.master", RegexOptions.IgnoreCase);
				web.CustomMasterUrl = text2;
				base.Log.InfoTag(2458652U, "Setting site: {0} with tempv4.master as CustomMasterUrl to seattle.master.", new object[] { web.Url });
			}
			try
			{
				web.Update();
			}
			catch (SPException ex)
			{
				base.Log.InfoTag(2458653U, "Updating the web failed.", ex);
			}
		}
	}
}
