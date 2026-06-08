using System;
using Cobalt.BlobStorage;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001468 RID: 5224
	internal interface ISPFileStreamStoreDataSource
	{
		// Token: 0x0600D296 RID: 53910
		bool DoesSupportPartition(byte partition);

		// Token: 0x0600D297 RID: 53911
		SPFileStreamStore CreateFileStreamStoreForContentAlloc(bool initiedFromNativeCode);

		// Token: 0x0600D298 RID: 53912
		SPFileStreamStore CreateFileStreamStoreForPreviewAlloc(bool initiedFromNativeCode);

		// Token: 0x0600D299 RID: 53913
		ExpectedStoreAccess GetExpectedAccess();

		// Token: 0x17004027 RID: 16423
		// (get) Token: 0x0600D29A RID: 53914
		long ContentAllocBsn { get; }

		// Token: 0x17004028 RID: 16424
		// (get) Token: 0x0600D29B RID: 53915
		long PreviewAllocBsn { get; }

		// Token: 0x17004029 RID: 16425
		// (get) Token: 0x0600D29C RID: 53916
		SPBasePermissions EffectivePermMask { get; }

		// Token: 0x1700402A RID: 16426
		// (get) Token: 0x0600D29D RID: 53917
		int? UserId { get; }

		// Token: 0x1700402B RID: 16427
		// (get) Token: 0x0600D29E RID: 53918
		string UserName { get; }

		// Token: 0x1700402C RID: 16428
		// (get) Token: 0x0600D29F RID: 53919
		SPRbsCollectionId RbsCollectionId { get; }

		// Token: 0x1700402D RID: 16429
		// (get) Token: 0x0600D2A0 RID: 53920
		Guid DatabaseId { get; }

		// Token: 0x1700402E RID: 16430
		// (get) Token: 0x0600D2A1 RID: 53921
		Guid SiteId { get; }

		// Token: 0x1700402F RID: 16431
		// (get) Token: 0x0600D2A2 RID: 53922
		Guid DocId { get; }

		// Token: 0x17004030 RID: 16432
		// (get) Token: 0x0600D2A3 RID: 53923
		Guid ParentId { get; }

		// Token: 0x17004031 RID: 16433
		// (get) Token: 0x0600D2A4 RID: 53924
		int HistVersion { get; }

		// Token: 0x17004032 RID: 16434
		// (get) Token: 0x0600D2A5 RID: 53925
		SPFileLevel Level { get; }

		// Token: 0x17004033 RID: 16435
		// (get) Token: 0x0600D2A6 RID: 53926
		long OldStreamLength { get; }

		// Token: 0x17004034 RID: 16436
		// (get) Token: 0x0600D2A7 RID: 53927
		string ServerRelativeUrl { get; }

		// Token: 0x17004035 RID: 16437
		// (get) Token: 0x0600D2A8 RID: 53928
		string FileExtension { get; }

		// Token: 0x17004036 RID: 16438
		// (get) Token: 0x0600D2A9 RID: 53929
		int? ContentVersion { get; }

		// Token: 0x17004037 RID: 16439
		// (get) Token: 0x0600D2AA RID: 53930
		bool FileExists { get; }

		// Token: 0x0600D2AB RID: 53931
		long GetCurrentStoreBSN(byte partition);

		// Token: 0x17004038 RID: 16440
		// (get) Token: 0x0600D2AC RID: 53932
		SPFileStreamSchema StreamSchema { get; }

		// Token: 0x17004039 RID: 16441
		// (get) Token: 0x0600D2AD RID: 53933
		SqlSession SqlSession { get; }

		// Token: 0x1700403A RID: 16442
		// (get) Token: 0x0600D2AE RID: 53934
		bool SiteHasSiteKeyEnabled { get; }

		// Token: 0x0600D2AF RID: 53935
		void UpdateBSN(long newCurrentStoreBSN, byte partition);
	}
}
