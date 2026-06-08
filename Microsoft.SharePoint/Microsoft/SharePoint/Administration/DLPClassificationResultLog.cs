using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000089 RID: 137
	internal class DLPClassificationResultLog : SPSimpleUsageEvent
	{
		// Token: 0x06000462 RID: 1122 RVA: 0x0007D658 File Offset: 0x0007B858
		public DLPClassificationResultLog(string pSearchVersion, Guid pTenantId, Guid pSiteCollectionId, Guid pDocumentUniqueId, string pDocumentFileExtension, DateTime pDocumentCreatedTime, DateTime pDocumentLastModifiedTime, bool pIsClassified, bool pIsProcessingAborted, long pProcessingTimeInMilliseconds, long pContentLength, long pCharactersProcessed, int pResultCount, string pClassificationResults, string pSerializedData)
		{
			this.SearchVersion = pSearchVersion;
			this.TenantId = pTenantId;
			this.SiteCollectionId = pSiteCollectionId;
			this.DocumentUniqueId = pDocumentUniqueId;
			this.DocumentFileExtension = pDocumentFileExtension;
			this.DocumentCreatedTime = pDocumentCreatedTime;
			this.DocumentLastModifiedTime = pDocumentLastModifiedTime;
			this.IsClassified = pIsClassified;
			this.IsProcessingAborted = pIsProcessingAborted;
			this.ProcessingTimeInMilliseconds = pProcessingTimeInMilliseconds;
			this.ContentLength = pContentLength;
			this.CharactersProcessed = pCharactersProcessed;
			this.ResultCount = pResultCount;
			this.ClassificationResults = pClassificationResults;
			this.SerializedData = pSerializedData;
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0007D6E0 File Offset: 0x0007B8E0
		internal DLPClassificationResultLog()
		{
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x0007D6E8 File Offset: 0x0007B8E8
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "SearchVersion", this.SearchVersion },
					{ "TenantId", this.TenantId },
					{ "SiteCollectionId", this.SiteCollectionId },
					{ "DocumentUniqueId", this.DocumentUniqueId },
					{ "DocumentFileExtension", this.DocumentFileExtension },
					{ "DocumentCreatedTime", this.DocumentCreatedTime },
					{ "DocumentLastModifiedTime", this.DocumentLastModifiedTime },
					{ "IsClassified", this.IsClassified },
					{ "IsProcessingAborted", this.IsProcessingAborted },
					{ "ProcessingTimeInMilliseconds", this.ProcessingTimeInMilliseconds },
					{ "ContentLength", this.ContentLength },
					{ "CharactersProcessed", this.CharactersProcessed },
					{ "ResultCount", this.ResultCount },
					{ "ClassificationResults", this.ClassificationResults },
					{ "SerializedData", this.SerializedData }
				};
			}
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0007D832 File Offset: 0x0007BA32
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("DLPClassificationResultLog", this.PropertyDictionary);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0007D844 File Offset: 0x0007BA44
		public static void WriteLog(string pSearchVersion, Guid pTenantId, Guid pSiteCollectionId, Guid pDocumentUniqueId, string pDocumentFileExtension, DateTime pDocumentCreatedTime, DateTime pDocumentLastModifiedTime, bool pIsClassified, bool pIsProcessingAborted, long pProcessingTimeInMilliseconds, long pContentLength, long pCharactersProcessed, int pResultCount, string pClassificationResults, string pSerializedData)
		{
			SPSimpleUsageEventLog.WriteLog("DLPClassificationResultLog", new Dictionary<string, object>
			{
				{ "SearchVersion", pSearchVersion },
				{ "TenantId", pTenantId },
				{ "SiteCollectionId", pSiteCollectionId },
				{ "DocumentUniqueId", pDocumentUniqueId },
				{ "DocumentFileExtension", pDocumentFileExtension },
				{ "DocumentCreatedTime", pDocumentCreatedTime },
				{ "DocumentLastModifiedTime", pDocumentLastModifiedTime },
				{ "IsClassified", pIsClassified },
				{ "IsProcessingAborted", pIsProcessingAborted },
				{ "ProcessingTimeInMilliseconds", pProcessingTimeInMilliseconds },
				{ "ContentLength", pContentLength },
				{ "CharactersProcessed", pCharactersProcessed },
				{ "ResultCount", pResultCount },
				{ "ClassificationResults", pClassificationResults },
				{ "SerializedData", pSerializedData }
			});
		}

		// Token: 0x04000373 RID: 883
		internal string SearchVersion;

		// Token: 0x04000374 RID: 884
		internal Guid TenantId;

		// Token: 0x04000375 RID: 885
		internal Guid SiteCollectionId;

		// Token: 0x04000376 RID: 886
		internal Guid DocumentUniqueId;

		// Token: 0x04000377 RID: 887
		internal string DocumentFileExtension;

		// Token: 0x04000378 RID: 888
		internal DateTime DocumentCreatedTime;

		// Token: 0x04000379 RID: 889
		internal DateTime DocumentLastModifiedTime;

		// Token: 0x0400037A RID: 890
		internal bool IsClassified;

		// Token: 0x0400037B RID: 891
		internal bool IsProcessingAborted;

		// Token: 0x0400037C RID: 892
		internal long ProcessingTimeInMilliseconds;

		// Token: 0x0400037D RID: 893
		internal long ContentLength;

		// Token: 0x0400037E RID: 894
		internal long CharactersProcessed;

		// Token: 0x0400037F RID: 895
		internal int ResultCount;

		// Token: 0x04000380 RID: 896
		internal string ClassificationResults;

		// Token: 0x04000381 RID: 897
		internal string SerializedData;
	}
}
