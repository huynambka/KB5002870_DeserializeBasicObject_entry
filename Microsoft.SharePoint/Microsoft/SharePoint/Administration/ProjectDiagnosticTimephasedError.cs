using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200004D RID: 77
	public class ProjectDiagnosticTimephasedError : SPSimpleUsageEvent
	{
		// Token: 0x06000336 RID: 822 RVA: 0x00076188 File Offset: 0x00074388
		public ProjectDiagnosticTimephasedError(Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, string pStore, Guid pProjectUid, string pObjectType, Guid pObjectUid, string pSubObjectType, Guid pSubObjectUid, DateTime pSegmentStart, string pErrorTagAsString, long pErrorTag, string pErrorText)
		{
			this.SiteId = pSiteId;
			this.SiteUrl = pSiteUrl;
			this.SiteSubscriptionId2 = pSiteSubscriptionId2;
			this.Store = pStore;
			this.ProjectUid = pProjectUid;
			this.ObjectType = pObjectType;
			this.ObjectUid = pObjectUid;
			this.SubObjectType = pSubObjectType;
			this.SubObjectUid = pSubObjectUid;
			this.SegmentStart = pSegmentStart;
			this.ErrorTagAsString = pErrorTagAsString;
			this.ErrorTag = pErrorTag;
			this.ErrorText = pErrorText;
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00076200 File Offset: 0x00074400
		internal ProjectDiagnosticTimephasedError()
		{
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000338 RID: 824 RVA: 0x00076208 File Offset: 0x00074408
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "SiteId", this.SiteId },
					{ "SiteUrl", this.SiteUrl },
					{ "SiteSubscriptionId2", this.SiteSubscriptionId2 },
					{ "Store", this.Store },
					{ "ProjectUid", this.ProjectUid },
					{ "ObjectType", this.ObjectType },
					{ "ObjectUid", this.ObjectUid },
					{ "SubObjectType", this.SubObjectType },
					{ "SubObjectUid", this.SubObjectUid },
					{ "SegmentStart", this.SegmentStart },
					{ "ErrorTagAsString", this.ErrorTagAsString },
					{ "ErrorTag", this.ErrorTag },
					{ "ErrorText", this.ErrorText }
				};
			}
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0007631C File Offset: 0x0007451C
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ProjectDiagnosticTimephasedError", this.PropertyDictionary);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00076330 File Offset: 0x00074530
		public static void WriteLog(Guid pSiteId, string pSiteUrl, Guid pSiteSubscriptionId2, string pStore, Guid pProjectUid, string pObjectType, Guid pObjectUid, string pSubObjectType, Guid pSubObjectUid, DateTime pSegmentStart, string pErrorTagAsString, long pErrorTag, string pErrorText)
		{
			SPSimpleUsageEventLog.WriteLog("ProjectDiagnosticTimephasedError", new Dictionary<string, object>
			{
				{ "SiteId", pSiteId },
				{ "SiteUrl", pSiteUrl },
				{ "SiteSubscriptionId2", pSiteSubscriptionId2 },
				{ "Store", pStore },
				{ "ProjectUid", pProjectUid },
				{ "ObjectType", pObjectType },
				{ "ObjectUid", pObjectUid },
				{ "SubObjectType", pSubObjectType },
				{ "SubObjectUid", pSubObjectUid },
				{ "SegmentStart", pSegmentStart },
				{ "ErrorTagAsString", pErrorTagAsString },
				{ "ErrorTag", pErrorTag },
				{ "ErrorText", pErrorText }
			});
		}

		// Token: 0x0400013E RID: 318
		internal Guid SiteId;

		// Token: 0x0400013F RID: 319
		internal string SiteUrl;

		// Token: 0x04000140 RID: 320
		internal Guid SiteSubscriptionId2;

		// Token: 0x04000141 RID: 321
		internal string Store;

		// Token: 0x04000142 RID: 322
		internal Guid ProjectUid;

		// Token: 0x04000143 RID: 323
		internal string ObjectType;

		// Token: 0x04000144 RID: 324
		internal Guid ObjectUid;

		// Token: 0x04000145 RID: 325
		internal string SubObjectType;

		// Token: 0x04000146 RID: 326
		internal Guid SubObjectUid;

		// Token: 0x04000147 RID: 327
		internal DateTime SegmentStart;

		// Token: 0x04000148 RID: 328
		internal string ErrorTagAsString;

		// Token: 0x04000149 RID: 329
		internal long ErrorTag;

		// Token: 0x0400014A RID: 330
		internal string ErrorText;
	}
}
