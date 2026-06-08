using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000061 RID: 97
	public class ProjectLicenseCheckLog : SPSimpleUsageEvent
	{
		// Token: 0x0600039A RID: 922 RVA: 0x000783EC File Offset: 0x000765EC
		public ProjectLicenseCheckLog(string pMethod, string pLicenseName, Guid pSiteId)
		{
			this.Method = pMethod;
			this.LicenseName = pLicenseName;
			this.SiteId = pSiteId;
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00078409 File Offset: 0x00076609
		internal ProjectLicenseCheckLog()
		{
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00078414 File Offset: 0x00076614
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "Method", this.Method },
					{ "LicenseName", this.LicenseName },
					{ "SiteId", this.SiteId }
				};
			}
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00078460 File Offset: 0x00076660
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ProjectLicenseCheckLog", this.PropertyDictionary);
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00078474 File Offset: 0x00076674
		public static void WriteLog(string pMethod, string pLicenseName, Guid pSiteId)
		{
			SPSimpleUsageEventLog.WriteLog("ProjectLicenseCheckLog", new Dictionary<string, object>
			{
				{ "Method", pMethod },
				{ "LicenseName", pLicenseName },
				{ "SiteId", pSiteId }
			});
		}

		// Token: 0x040001DF RID: 479
		internal string Method;

		// Token: 0x040001E0 RID: 480
		internal string LicenseName;

		// Token: 0x040001E1 RID: 481
		internal Guid SiteId;
	}
}
