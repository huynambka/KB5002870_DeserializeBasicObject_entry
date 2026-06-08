using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003312 RID: 13074
	[TargetSchemaVersion("15.0.27.0")]
	internal class UnthemeSite : SPWebWssAction
	{
		// Token: 0x17009EAE RID: 40622
		// (get) Token: 0x0601EB57 RID: 125783 RVA: 0x00A8C54C File Offset: 0x00A8A74C
		public override string Description
		{
			get
			{
				return "Removes the applied theme.";
			}
		}

		// Token: 0x0601EB58 RID: 125784 RVA: 0x00A8C554 File Offset: 0x00A8A754
		public override void Upgrade()
		{
			try
			{
				ThmxTheme.SetThemeUrlForWeb(this.Web, null);
			}
			catch (SPException ex)
			{
				base.Log.ErrorTag(2458702U, string.Format(CultureInfo.InvariantCulture, "Failed to untheme site with URL \"{0}\". Error was: {1}", new object[]
				{
					this.Web.Url,
					ex.ToString()
				}));
			}
			this.Web.Invalidate();
		}
	}
}
