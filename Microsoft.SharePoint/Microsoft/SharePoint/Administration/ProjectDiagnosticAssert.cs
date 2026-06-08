using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200004C RID: 76
	public class ProjectDiagnosticAssert : SPSimpleUsageEvent
	{
		// Token: 0x06000331 RID: 817 RVA: 0x00075FFB File Offset: 0x000741FB
		public ProjectDiagnosticAssert(Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, Guid pProjectUid, Guid pAssignmentUid, long pErrorTag, string pErrorText)
		{
			this.SiteId = pSiteId;
			this.SiteUrl = pSiteUrl;
			this.SiteSubscriptionId2 = pSiteSubscriptionId2;
			this.ProjectUid = pProjectUid;
			this.AssignmentUid = pAssignmentUid;
			this.ErrorTag = pErrorTag;
			this.ErrorText = pErrorText;
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00076038 File Offset: 0x00074238
		internal ProjectDiagnosticAssert()
		{
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000333 RID: 819 RVA: 0x00076040 File Offset: 0x00074240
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
					{ "ErrorTag", this.ErrorTag },
					{ "ErrorText", this.ErrorText }
				};
			}
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000760E4 File Offset: 0x000742E4
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ProjectDiagnosticAssert", this.PropertyDictionary);
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000760F8 File Offset: 0x000742F8
		public static void WriteLog(Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, Guid pProjectUid, Guid pAssignmentUid, long pErrorTag, string pErrorText)
		{
			SPSimpleUsageEventLog.WriteLog("ProjectDiagnosticAssert", new Dictionary<string, object>
			{
				{ "SiteId", pSiteId },
				{ "SiteUrl", pSiteUrl },
				{ "SiteSubscriptionId2", pSiteSubscriptionId2 },
				{ "ProjectUid", pProjectUid },
				{ "AssignmentUid", pAssignmentUid },
				{ "ErrorTag", pErrorTag },
				{ "ErrorText", pErrorText }
			});
		}

		// Token: 0x04000137 RID: 311
		internal Guid SiteId;

		// Token: 0x04000138 RID: 312
		internal string SiteUrl;

		// Token: 0x04000139 RID: 313
		internal Guid SiteSubscriptionId2;

		// Token: 0x0400013A RID: 314
		internal Guid ProjectUid;

		// Token: 0x0400013B RID: 315
		internal Guid AssignmentUid;

		// Token: 0x0400013C RID: 316
		internal long ErrorTag;

		// Token: 0x0400013D RID: 317
		internal string ErrorText;
	}
}
