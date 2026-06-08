using System;
using System.Globalization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001DCD RID: 7629
	internal struct SPSiteMigrationFailureEntry
	{
		// Token: 0x06012DBA RID: 77242 RVA: 0x00740534 File Offset: 0x0073E734
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "SPSiteMigrationFailureEntry. Time: '{0}', URL: '{1}', ID: '{2}', Exception: '{3}'.", new object[]
			{
				this.TimeStamp.ToString(),
				this.SiteUrl,
				this.SiteId.ToString(),
				this.MigrationException
			});
		}

		// Token: 0x0400C5ED RID: 50669
		public string MigrationException;

		// Token: 0x0400C5EE RID: 50670
		public Guid SiteId;

		// Token: 0x0400C5EF RID: 50671
		public string SiteUrl;

		// Token: 0x0400C5F0 RID: 50672
		public DateTime TimeStamp;
	}
}
