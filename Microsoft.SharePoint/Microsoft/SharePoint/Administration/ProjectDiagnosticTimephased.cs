using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200004E RID: 78
	public class ProjectDiagnosticTimephased : SPSimpleUsageEvent
	{
		// Token: 0x0600033B RID: 827 RVA: 0x00076418 File Offset: 0x00074618
		public ProjectDiagnosticTimephased(Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, Guid pProjectUid, Guid pAssignmentUid, string pSourceComparison, string pWorkField, DateTime pDate, string pResult, double pValue1, double pValue2)
		{
			this.SiteId = pSiteId;
			this.SiteUrl = pSiteUrl;
			this.SiteSubscriptionId2 = pSiteSubscriptionId2;
			this.ProjectUid = pProjectUid;
			this.AssignmentUid = pAssignmentUid;
			this.SourceComparison = pSourceComparison;
			this.WorkField = pWorkField;
			this.Date = pDate;
			this.Result = pResult;
			this.Value1 = pValue1;
			this.Value2 = pValue2;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00076480 File Offset: 0x00074680
		internal ProjectDiagnosticTimephased()
		{
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600033D RID: 829 RVA: 0x00076488 File Offset: 0x00074688
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "SiteId", this.SiteId },
					{ "SiteUrl", this.SiteUrl },
					{ "SiteSubscriptionId2", this.SiteSubscriptionId2 },
					{ "ProjectUid", this.ProjectUid },
					{ "AssignmentUid", this.AssignmentUid },
					{ "SourceComparison", this.SourceComparison },
					{ "WorkField", this.WorkField },
					{ "Date", this.Date },
					{ "Result", this.Result },
					{ "Value1", this.Value1 },
					{ "Value2", this.Value2 }
				};
			}
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0007657A File Offset: 0x0007477A
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ProjectDiagnosticTimephased", this.PropertyDictionary);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0007658C File Offset: 0x0007478C
		public static void WriteLog(Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, Guid pProjectUid, Guid pAssignmentUid, string pSourceComparison, string pWorkField, DateTime pDate, string pResult, double pValue1, double pValue2)
		{
			SPSimpleUsageEventLog.WriteLog("ProjectDiagnosticTimephased", new Dictionary<string, object>
			{
				{ "SiteId", pSiteId },
				{ "SiteUrl", pSiteUrl },
				{ "SiteSubscriptionId2", pSiteSubscriptionId2 },
				{ "ProjectUid", pProjectUid },
				{ "AssignmentUid", pAssignmentUid },
				{ "SourceComparison", pSourceComparison },
				{ "WorkField", pWorkField },
				{ "Date", pDate },
				{ "Result", pResult },
				{ "Value1", pValue1 },
				{ "Value2", pValue2 }
			});
		}

		// Token: 0x0400014B RID: 331
		internal Guid SiteId;

		// Token: 0x0400014C RID: 332
		internal string SiteUrl;

		// Token: 0x0400014D RID: 333
		internal Guid SiteSubscriptionId2;

		// Token: 0x0400014E RID: 334
		internal Guid ProjectUid;

		// Token: 0x0400014F RID: 335
		internal Guid AssignmentUid;

		// Token: 0x04000150 RID: 336
		internal string SourceComparison;

		// Token: 0x04000151 RID: 337
		internal string WorkField;

		// Token: 0x04000152 RID: 338
		internal DateTime Date;

		// Token: 0x04000153 RID: 339
		internal string Result;

		// Token: 0x04000154 RID: 340
		internal double Value1;

		// Token: 0x04000155 RID: 341
		internal double Value2;
	}
}
