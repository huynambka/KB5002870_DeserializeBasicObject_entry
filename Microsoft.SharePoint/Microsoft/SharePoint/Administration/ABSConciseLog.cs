using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000071 RID: 113
	internal class ABSConciseLog : SPSimpleUsageEvent
	{
		// Token: 0x060003EA RID: 1002 RVA: 0x000795B4 File Offset: 0x000777B4
		public ABSConciseLog(string pPartitionKey, long pGetBlobsElapsedTime, long pWriteBlobsElapsedTime, long pGetBlobsExecutionTime, long pWriteBlobsExecutionTime, long pGetBlobsCPUCycles, long pWriteBlobsCPUCycles, long pEncryptionTime, long pEncryptionCycles, long pDecryptionTime, long pDecryptionCycles, int pGetBlobsCount, int pGetBlobsSuccessCount, int pWriteBlobsCount, int pWriteBlobsSuccessCount, long pGetBlobsBytesSuccess, long pWriteBlobsBytesSuccess, long pTotalCancelledReadCount, long pCancelledNearReadCount, long pDeleteBlobsElapsedTime, long pDeleteBlobsCount, long pDeleteBlobsSuccessCount, long pGetDeletedBlobsCount, int pGetBlobGroupsCount, int pGetBlobGroupsSuccessCount, int pWriteBlobGroupsCount, int pWriteBlobGroupsSuccessCount, long pApplySiteKeyForGetBlobExecutionTime, long pApplySiteKeyForWriteBlobExecutionTime, long pSiteKeyConfigLoadTimeForGetBlob, long pSiteKeyConfigLoadTimeForWriteBlob, long pWriteFarBlobsExecutionTime, long pGetBlobsAwaitTime, long pWriteBlobsAwaitTime, long pGetBlobsFirstByteTime, long pWriteBlobsFirstByteTime, int pValidateBlobGroupsCount, int pValidateBlobGroupsSuccessCount, long pValidateBlobsElapsedTime, long pDeleteBlobScheduledCount)
		{
			this.PartitionKey = pPartitionKey;
			this.GetBlobsElapsedTime = pGetBlobsElapsedTime;
			this.WriteBlobsElapsedTime = pWriteBlobsElapsedTime;
			this.GetBlobsExecutionTime = pGetBlobsExecutionTime;
			this.WriteBlobsExecutionTime = pWriteBlobsExecutionTime;
			this.GetBlobsCPUCycles = pGetBlobsCPUCycles;
			this.WriteBlobsCPUCycles = pWriteBlobsCPUCycles;
			this.EncryptionTime = pEncryptionTime;
			this.EncryptionCycles = pEncryptionCycles;
			this.DecryptionTime = pDecryptionTime;
			this.DecryptionCycles = pDecryptionCycles;
			this.GetBlobsCount = pGetBlobsCount;
			this.GetBlobsSuccessCount = pGetBlobsSuccessCount;
			this.WriteBlobsCount = pWriteBlobsCount;
			this.WriteBlobsSuccessCount = pWriteBlobsSuccessCount;
			this.GetBlobsBytesSuccess = pGetBlobsBytesSuccess;
			this.WriteBlobsBytesSuccess = pWriteBlobsBytesSuccess;
			this.TotalCancelledReadCount = pTotalCancelledReadCount;
			this.CancelledNearReadCount = pCancelledNearReadCount;
			this.DeleteBlobsElapsedTime = pDeleteBlobsElapsedTime;
			this.DeleteBlobsCount = pDeleteBlobsCount;
			this.DeleteBlobsSuccessCount = pDeleteBlobsSuccessCount;
			this.GetDeletedBlobsCount = pGetDeletedBlobsCount;
			this.GetBlobGroupsCount = pGetBlobGroupsCount;
			this.GetBlobGroupsSuccessCount = pGetBlobGroupsSuccessCount;
			this.WriteBlobGroupsCount = pWriteBlobGroupsCount;
			this.WriteBlobGroupsSuccessCount = pWriteBlobGroupsSuccessCount;
			this.ApplySiteKeyForGetBlobExecutionTime = pApplySiteKeyForGetBlobExecutionTime;
			this.ApplySiteKeyForWriteBlobExecutionTime = pApplySiteKeyForWriteBlobExecutionTime;
			this.SiteKeyConfigLoadTimeForGetBlob = pSiteKeyConfigLoadTimeForGetBlob;
			this.SiteKeyConfigLoadTimeForWriteBlob = pSiteKeyConfigLoadTimeForWriteBlob;
			this.WriteFarBlobsExecutionTime = pWriteFarBlobsExecutionTime;
			this.GetBlobsAwaitTime = pGetBlobsAwaitTime;
			this.WriteBlobsAwaitTime = pWriteBlobsAwaitTime;
			this.GetBlobsFirstByteTime = pGetBlobsFirstByteTime;
			this.WriteBlobsFirstByteTime = pWriteBlobsFirstByteTime;
			this.ValidateBlobGroupsCount = pValidateBlobGroupsCount;
			this.ValidateBlobGroupsSuccessCount = pValidateBlobGroupsSuccessCount;
			this.ValidateBlobsElapsedTime = pValidateBlobsElapsedTime;
			this.DeleteBlobScheduledCount = pDeleteBlobScheduledCount;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00079704 File Offset: 0x00077904
		internal ABSConciseLog()
		{
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0007970C File Offset: 0x0007790C
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "PartitionKey", this.PartitionKey },
					{ "GetBlobsElapsedTime", this.GetBlobsElapsedTime },
					{ "WriteBlobsElapsedTime", this.WriteBlobsElapsedTime },
					{ "GetBlobsExecutionTime", this.GetBlobsExecutionTime },
					{ "WriteBlobsExecutionTime", this.WriteBlobsExecutionTime },
					{ "GetBlobsCPUCycles", this.GetBlobsCPUCycles },
					{ "WriteBlobsCPUCycles", this.WriteBlobsCPUCycles },
					{ "EncryptionTime", this.EncryptionTime },
					{ "EncryptionCycles", this.EncryptionCycles },
					{ "DecryptionTime", this.DecryptionTime },
					{ "DecryptionCycles", this.DecryptionCycles },
					{ "GetBlobsCount", this.GetBlobsCount },
					{ "GetBlobsSuccessCount", this.GetBlobsSuccessCount },
					{ "WriteBlobsCount", this.WriteBlobsCount },
					{ "WriteBlobsSuccessCount", this.WriteBlobsSuccessCount },
					{ "GetBlobsBytesSuccess", this.GetBlobsBytesSuccess },
					{ "WriteBlobsBytesSuccess", this.WriteBlobsBytesSuccess },
					{ "TotalCancelledReadCount", this.TotalCancelledReadCount },
					{ "CancelledNearReadCount", this.CancelledNearReadCount },
					{ "DeleteBlobsElapsedTime", this.DeleteBlobsElapsedTime },
					{ "DeleteBlobsCount", this.DeleteBlobsCount },
					{ "DeleteBlobsSuccessCount", this.DeleteBlobsSuccessCount },
					{ "GetDeletedBlobsCount", this.GetDeletedBlobsCount },
					{ "GetBlobGroupsCount", this.GetBlobGroupsCount },
					{ "GetBlobGroupsSuccessCount", this.GetBlobGroupsSuccessCount },
					{ "WriteBlobGroupsCount", this.WriteBlobGroupsCount },
					{ "WriteBlobGroupsSuccessCount", this.WriteBlobGroupsSuccessCount },
					{ "ApplySiteKeyForGetBlobExecutionTime", this.ApplySiteKeyForGetBlobExecutionTime },
					{ "ApplySiteKeyForWriteBlobExecutionTime", this.ApplySiteKeyForWriteBlobExecutionTime },
					{ "SiteKeyConfigLoadTimeForGetBlob", this.SiteKeyConfigLoadTimeForGetBlob },
					{ "SiteKeyConfigLoadTimeForWriteBlob", this.SiteKeyConfigLoadTimeForWriteBlob },
					{ "WriteFarBlobsExecutionTime", this.WriteFarBlobsExecutionTime },
					{ "GetBlobsAwaitTime", this.GetBlobsAwaitTime },
					{ "WriteBlobsAwaitTime", this.WriteBlobsAwaitTime },
					{ "GetBlobsFirstByteTime", this.GetBlobsFirstByteTime },
					{ "WriteBlobsFirstByteTime", this.WriteBlobsFirstByteTime },
					{ "ValidateBlobGroupsCount", this.ValidateBlobGroupsCount },
					{ "ValidateBlobGroupsSuccessCount", this.ValidateBlobGroupsSuccessCount },
					{ "ValidateBlobsElapsedTime", this.ValidateBlobsElapsedTime },
					{ "DeleteBlobScheduledCount", this.DeleteBlobScheduledCount }
				};
			}
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00079A8B File Offset: 0x00077C8B
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ABSConciseLog", this.PropertyDictionary);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00079AA0 File Offset: 0x00077CA0
		public static void WriteLog(string pPartitionKey, long pGetBlobsElapsedTime, long pWriteBlobsElapsedTime, long pGetBlobsExecutionTime, long pWriteBlobsExecutionTime, long pGetBlobsCPUCycles, long pWriteBlobsCPUCycles, long pEncryptionTime, long pEncryptionCycles, long pDecryptionTime, long pDecryptionCycles, int pGetBlobsCount, int pGetBlobsSuccessCount, int pWriteBlobsCount, int pWriteBlobsSuccessCount, long pGetBlobsBytesSuccess, long pWriteBlobsBytesSuccess, long pTotalCancelledReadCount, long pCancelledNearReadCount, long pDeleteBlobsElapsedTime, long pDeleteBlobsCount, long pDeleteBlobsSuccessCount, long pGetDeletedBlobsCount, int pGetBlobGroupsCount, int pGetBlobGroupsSuccessCount, int pWriteBlobGroupsCount, int pWriteBlobGroupsSuccessCount, long pApplySiteKeyForGetBlobExecutionTime, long pApplySiteKeyForWriteBlobExecutionTime, long pSiteKeyConfigLoadTimeForGetBlob, long pSiteKeyConfigLoadTimeForWriteBlob, long pWriteFarBlobsExecutionTime, long pGetBlobsAwaitTime, long pWriteBlobsAwaitTime, long pGetBlobsFirstByteTime, long pWriteBlobsFirstByteTime, int pValidateBlobGroupsCount, int pValidateBlobGroupsSuccessCount, long pValidateBlobsElapsedTime, long pDeleteBlobScheduledCount)
		{
			SPSimpleUsageEventLog.WriteLog("ABSConciseLog", new Dictionary<string, object>
			{
				{ "PartitionKey", pPartitionKey },
				{ "GetBlobsElapsedTime", pGetBlobsElapsedTime },
				{ "WriteBlobsElapsedTime", pWriteBlobsElapsedTime },
				{ "GetBlobsExecutionTime", pGetBlobsExecutionTime },
				{ "WriteBlobsExecutionTime", pWriteBlobsExecutionTime },
				{ "GetBlobsCPUCycles", pGetBlobsCPUCycles },
				{ "WriteBlobsCPUCycles", pWriteBlobsCPUCycles },
				{ "EncryptionTime", pEncryptionTime },
				{ "EncryptionCycles", pEncryptionCycles },
				{ "DecryptionTime", pDecryptionTime },
				{ "DecryptionCycles", pDecryptionCycles },
				{ "GetBlobsCount", pGetBlobsCount },
				{ "GetBlobsSuccessCount", pGetBlobsSuccessCount },
				{ "WriteBlobsCount", pWriteBlobsCount },
				{ "WriteBlobsSuccessCount", pWriteBlobsSuccessCount },
				{ "GetBlobsBytesSuccess", pGetBlobsBytesSuccess },
				{ "WriteBlobsBytesSuccess", pWriteBlobsBytesSuccess },
				{ "TotalCancelledReadCount", pTotalCancelledReadCount },
				{ "CancelledNearReadCount", pCancelledNearReadCount },
				{ "DeleteBlobsElapsedTime", pDeleteBlobsElapsedTime },
				{ "DeleteBlobsCount", pDeleteBlobsCount },
				{ "DeleteBlobsSuccessCount", pDeleteBlobsSuccessCount },
				{ "GetDeletedBlobsCount", pGetDeletedBlobsCount },
				{ "GetBlobGroupsCount", pGetBlobGroupsCount },
				{ "GetBlobGroupsSuccessCount", pGetBlobGroupsSuccessCount },
				{ "WriteBlobGroupsCount", pWriteBlobGroupsCount },
				{ "WriteBlobGroupsSuccessCount", pWriteBlobGroupsSuccessCount },
				{ "ApplySiteKeyForGetBlobExecutionTime", pApplySiteKeyForGetBlobExecutionTime },
				{ "ApplySiteKeyForWriteBlobExecutionTime", pApplySiteKeyForWriteBlobExecutionTime },
				{ "SiteKeyConfigLoadTimeForGetBlob", pSiteKeyConfigLoadTimeForGetBlob },
				{ "SiteKeyConfigLoadTimeForWriteBlob", pSiteKeyConfigLoadTimeForWriteBlob },
				{ "WriteFarBlobsExecutionTime", pWriteFarBlobsExecutionTime },
				{ "GetBlobsAwaitTime", pGetBlobsAwaitTime },
				{ "WriteBlobsAwaitTime", pWriteBlobsAwaitTime },
				{ "GetBlobsFirstByteTime", pGetBlobsFirstByteTime },
				{ "WriteBlobsFirstByteTime", pWriteBlobsFirstByteTime },
				{ "ValidateBlobGroupsCount", pValidateBlobGroupsCount },
				{ "ValidateBlobGroupsSuccessCount", pValidateBlobGroupsSuccessCount },
				{ "ValidateBlobsElapsedTime", pValidateBlobsElapsedTime },
				{ "DeleteBlobScheduledCount", pDeleteBlobScheduledCount }
			});
		}

		// Token: 0x04000229 RID: 553
		internal string PartitionKey;

		// Token: 0x0400022A RID: 554
		internal long GetBlobsElapsedTime;

		// Token: 0x0400022B RID: 555
		internal long WriteBlobsElapsedTime;

		// Token: 0x0400022C RID: 556
		internal long GetBlobsExecutionTime;

		// Token: 0x0400022D RID: 557
		internal long WriteBlobsExecutionTime;

		// Token: 0x0400022E RID: 558
		internal long GetBlobsCPUCycles;

		// Token: 0x0400022F RID: 559
		internal long WriteBlobsCPUCycles;

		// Token: 0x04000230 RID: 560
		internal long EncryptionTime;

		// Token: 0x04000231 RID: 561
		internal long EncryptionCycles;

		// Token: 0x04000232 RID: 562
		internal long DecryptionTime;

		// Token: 0x04000233 RID: 563
		internal long DecryptionCycles;

		// Token: 0x04000234 RID: 564
		internal int GetBlobsCount;

		// Token: 0x04000235 RID: 565
		internal int GetBlobsSuccessCount;

		// Token: 0x04000236 RID: 566
		internal int WriteBlobsCount;

		// Token: 0x04000237 RID: 567
		internal int WriteBlobsSuccessCount;

		// Token: 0x04000238 RID: 568
		internal long GetBlobsBytesSuccess;

		// Token: 0x04000239 RID: 569
		internal long WriteBlobsBytesSuccess;

		// Token: 0x0400023A RID: 570
		internal long TotalCancelledReadCount;

		// Token: 0x0400023B RID: 571
		internal long CancelledNearReadCount;

		// Token: 0x0400023C RID: 572
		internal long DeleteBlobsElapsedTime;

		// Token: 0x0400023D RID: 573
		internal long DeleteBlobsCount;

		// Token: 0x0400023E RID: 574
		internal long DeleteBlobsSuccessCount;

		// Token: 0x0400023F RID: 575
		internal long GetDeletedBlobsCount;

		// Token: 0x04000240 RID: 576
		internal int GetBlobGroupsCount;

		// Token: 0x04000241 RID: 577
		internal int GetBlobGroupsSuccessCount;

		// Token: 0x04000242 RID: 578
		internal int WriteBlobGroupsCount;

		// Token: 0x04000243 RID: 579
		internal int WriteBlobGroupsSuccessCount;

		// Token: 0x04000244 RID: 580
		internal long ApplySiteKeyForGetBlobExecutionTime;

		// Token: 0x04000245 RID: 581
		internal long ApplySiteKeyForWriteBlobExecutionTime;

		// Token: 0x04000246 RID: 582
		internal long SiteKeyConfigLoadTimeForGetBlob;

		// Token: 0x04000247 RID: 583
		internal long SiteKeyConfigLoadTimeForWriteBlob;

		// Token: 0x04000248 RID: 584
		internal long WriteFarBlobsExecutionTime;

		// Token: 0x04000249 RID: 585
		internal long GetBlobsAwaitTime;

		// Token: 0x0400024A RID: 586
		internal long WriteBlobsAwaitTime;

		// Token: 0x0400024B RID: 587
		internal long GetBlobsFirstByteTime;

		// Token: 0x0400024C RID: 588
		internal long WriteBlobsFirstByteTime;

		// Token: 0x0400024D RID: 589
		internal int ValidateBlobGroupsCount;

		// Token: 0x0400024E RID: 590
		internal int ValidateBlobGroupsSuccessCount;

		// Token: 0x0400024F RID: 591
		internal long ValidateBlobsElapsedTime;

		// Token: 0x04000250 RID: 592
		internal long DeleteBlobScheduledCount;
	}
}
