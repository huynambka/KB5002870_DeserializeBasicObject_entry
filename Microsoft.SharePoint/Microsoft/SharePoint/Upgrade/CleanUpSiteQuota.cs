using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030F2 RID: 12530
	[TargetSchemaVersion(BreaksSerialization = false, Schema = "15.0.139.0")]
	internal class CleanUpSiteQuota : SPContentDatabaseAction
	{
		// Token: 0x17009BA4 RID: 39844
		// (get) Token: 0x0601E479 RID: 124025 RVA: 0x00A78A4B File Offset: 0x00A76C4B
		public override string Description
		{
			get
			{
				return "Clean up orphan rows in the SiteQuota table.";
			}
		}

		// Token: 0x0601E47A RID: 124026 RVA: 0x00A78A52 File Offset: 0x00A76C52
		public override void Upgrade()
		{
			base.ExecuteDataDefinitionMethod(this.SqlSession, "DELETE SQ FROM SiteQuota AS SQ LEFT OUTER JOIN AllSites AS S ON SQ.SiteId = S.Id WHERE S.Id IS NULL");
		}
	}
}
