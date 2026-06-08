using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ABSConciseLog : SPSimpleUsageEvent
{
	internal string PartitionKey;

	internal long GetBlobsElapsedTime;

	internal long WriteBlobsElapsedTime;

	internal long GetBlobsExecutionTime;

	internal long WriteBlobsExecutionTime;

	internal long GetBlobsCPUCycles;

	internal long WriteBlobsCPUCycles;

	internal long EncryptionTime;

	internal long EncryptionCycles;

	internal long DecryptionTime;

	internal long DecryptionCycles;

	internal int GetBlobsCount;

	internal int GetBlobsSuccessCount;

	internal int WriteBlobsCount;

	internal int WriteBlobsSuccessCount;

	internal long GetBlobsBytesSuccess;

	internal long WriteBlobsBytesSuccess;

	internal long TotalCancelledReadCount;

	internal long CancelledNearReadCount;

	internal long DeleteBlobsElapsedTime;

	internal long DeleteBlobsCount;

	internal long DeleteBlobsSuccessCount;

	internal long GetDeletedBlobsCount;

	internal int GetBlobGroupsCount;

	internal int GetBlobGroupsSuccessCount;

	internal int WriteBlobGroupsCount;

	internal int WriteBlobGroupsSuccessCount;

	internal long ApplySiteKeyForGetBlobExecutionTime;

	internal long ApplySiteKeyForWriteBlobExecutionTime;

	internal long SiteKeyConfigLoadTimeForGetBlob;

	internal long SiteKeyConfigLoadTimeForWriteBlob;

	internal long WriteFarBlobsExecutionTime;

	internal long GetBlobsAwaitTime;

	internal long WriteBlobsAwaitTime;

	internal long GetBlobsFirstByteTime;

	internal long WriteBlobsFirstByteTime;

	internal int ValidateBlobGroupsCount;

	internal int ValidateBlobGroupsSuccessCount;

	internal long ValidateBlobsElapsedTime;

	internal long DeleteBlobScheduledCount;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("PartitionKey", PartitionKey);
			dictionary.Add("GetBlobsElapsedTime", GetBlobsElapsedTime);
			dictionary.Add("WriteBlobsElapsedTime", WriteBlobsElapsedTime);
			dictionary.Add("GetBlobsExecutionTime", GetBlobsExecutionTime);
			dictionary.Add("WriteBlobsExecutionTime", WriteBlobsExecutionTime);
			dictionary.Add("GetBlobsCPUCycles", GetBlobsCPUCycles);
			dictionary.Add("WriteBlobsCPUCycles", WriteBlobsCPUCycles);
			dictionary.Add("EncryptionTime", EncryptionTime);
			dictionary.Add("EncryptionCycles", EncryptionCycles);
			dictionary.Add("DecryptionTime", DecryptionTime);
			dictionary.Add("DecryptionCycles", DecryptionCycles);
			dictionary.Add("GetBlobsCount", GetBlobsCount);
			dictionary.Add("GetBlobsSuccessCount", GetBlobsSuccessCount);
			dictionary.Add("WriteBlobsCount", WriteBlobsCount);
			dictionary.Add("WriteBlobsSuccessCount", WriteBlobsSuccessCount);
			dictionary.Add("GetBlobsBytesSuccess", GetBlobsBytesSuccess);
			dictionary.Add("WriteBlobsBytesSuccess", WriteBlobsBytesSuccess);
			dictionary.Add("TotalCancelledReadCount", TotalCancelledReadCount);
			dictionary.Add("CancelledNearReadCount", CancelledNearReadCount);
			dictionary.Add("DeleteBlobsElapsedTime", DeleteBlobsElapsedTime);
			dictionary.Add("DeleteBlobsCount", DeleteBlobsCount);
			dictionary.Add("DeleteBlobsSuccessCount", DeleteBlobsSuccessCount);
			dictionary.Add("GetDeletedBlobsCount", GetDeletedBlobsCount);
			dictionary.Add("GetBlobGroupsCount", GetBlobGroupsCount);
			dictionary.Add("GetBlobGroupsSuccessCount", GetBlobGroupsSuccessCount);
			dictionary.Add("WriteBlobGroupsCount", WriteBlobGroupsCount);
			dictionary.Add("WriteBlobGroupsSuccessCount", WriteBlobGroupsSuccessCount);
			dictionary.Add("ApplySiteKeyForGetBlobExecutionTime", ApplySiteKeyForGetBlobExecutionTime);
			dictionary.Add("ApplySiteKeyForWriteBlobExecutionTime", ApplySiteKeyForWriteBlobExecutionTime);
			dictionary.Add("SiteKeyConfigLoadTimeForGetBlob", SiteKeyConfigLoadTimeForGetBlob);
			dictionary.Add("SiteKeyConfigLoadTimeForWriteBlob", SiteKeyConfigLoadTimeForWriteBlob);
			dictionary.Add("WriteFarBlobsExecutionTime", WriteFarBlobsExecutionTime);
			dictionary.Add("GetBlobsAwaitTime", GetBlobsAwaitTime);
			dictionary.Add("WriteBlobsAwaitTime", WriteBlobsAwaitTime);
			dictionary.Add("GetBlobsFirstByteTime", GetBlobsFirstByteTime);
			dictionary.Add("WriteBlobsFirstByteTime", WriteBlobsFirstByteTime);
			dictionary.Add("ValidateBlobGroupsCount", ValidateBlobGroupsCount);
			dictionary.Add("ValidateBlobGroupsSuccessCount", ValidateBlobGroupsSuccessCount);
			dictionary.Add("ValidateBlobsElapsedTime", ValidateBlobsElapsedTime);
			dictionary.Add("DeleteBlobScheduledCount", DeleteBlobScheduledCount);
			return dictionary;
		}
	}

	public ABSConciseLog(string pPartitionKey, long pGetBlobsElapsedTime, long pWriteBlobsElapsedTime, long pGetBlobsExecutionTime, long pWriteBlobsExecutionTime, long pGetBlobsCPUCycles, long pWriteBlobsCPUCycles, long pEncryptionTime, long pEncryptionCycles, long pDecryptionTime, long pDecryptionCycles, int pGetBlobsCount, int pGetBlobsSuccessCount, int pWriteBlobsCount, int pWriteBlobsSuccessCount, long pGetBlobsBytesSuccess, long pWriteBlobsBytesSuccess, long pTotalCancelledReadCount, long pCancelledNearReadCount, long pDeleteBlobsElapsedTime, long pDeleteBlobsCount, long pDeleteBlobsSuccessCount, long pGetDeletedBlobsCount, int pGetBlobGroupsCount, int pGetBlobGroupsSuccessCount, int pWriteBlobGroupsCount, int pWriteBlobGroupsSuccessCount, long pApplySiteKeyForGetBlobExecutionTime, long pApplySiteKeyForWriteBlobExecutionTime, long pSiteKeyConfigLoadTimeForGetBlob, long pSiteKeyConfigLoadTimeForWriteBlob, long pWriteFarBlobsExecutionTime, long pGetBlobsAwaitTime, long pWriteBlobsAwaitTime, long pGetBlobsFirstByteTime, long pWriteBlobsFirstByteTime, int pValidateBlobGroupsCount, int pValidateBlobGroupsSuccessCount, long pValidateBlobsElapsedTime, long pDeleteBlobScheduledCount)
	{
		PartitionKey = pPartitionKey;
		GetBlobsElapsedTime = pGetBlobsElapsedTime;
		WriteBlobsElapsedTime = pWriteBlobsElapsedTime;
		GetBlobsExecutionTime = pGetBlobsExecutionTime;
		WriteBlobsExecutionTime = pWriteBlobsExecutionTime;
		GetBlobsCPUCycles = pGetBlobsCPUCycles;
		WriteBlobsCPUCycles = pWriteBlobsCPUCycles;
		EncryptionTime = pEncryptionTime;
		EncryptionCycles = pEncryptionCycles;
		DecryptionTime = pDecryptionTime;
		DecryptionCycles = pDecryptionCycles;
		GetBlobsCount = pGetBlobsCount;
		GetBlobsSuccessCount = pGetBlobsSuccessCount;
		WriteBlobsCount = pWriteBlobsCount;
		WriteBlobsSuccessCount = pWriteBlobsSuccessCount;
		GetBlobsBytesSuccess = pGetBlobsBytesSuccess;
		WriteBlobsBytesSuccess = pWriteBlobsBytesSuccess;
		TotalCancelledReadCount = pTotalCancelledReadCount;
		CancelledNearReadCount = pCancelledNearReadCount;
		DeleteBlobsElapsedTime = pDeleteBlobsElapsedTime;
		DeleteBlobsCount = pDeleteBlobsCount;
		DeleteBlobsSuccessCount = pDeleteBlobsSuccessCount;
		GetDeletedBlobsCount = pGetDeletedBlobsCount;
		GetBlobGroupsCount = pGetBlobGroupsCount;
		GetBlobGroupsSuccessCount = pGetBlobGroupsSuccessCount;
		WriteBlobGroupsCount = pWriteBlobGroupsCount;
		WriteBlobGroupsSuccessCount = pWriteBlobGroupsSuccessCount;
		ApplySiteKeyForGetBlobExecutionTime = pApplySiteKeyForGetBlobExecutionTime;
		ApplySiteKeyForWriteBlobExecutionTime = pApplySiteKeyForWriteBlobExecutionTime;
		SiteKeyConfigLoadTimeForGetBlob = pSiteKeyConfigLoadTimeForGetBlob;
		SiteKeyConfigLoadTimeForWriteBlob = pSiteKeyConfigLoadTimeForWriteBlob;
		WriteFarBlobsExecutionTime = pWriteFarBlobsExecutionTime;
		GetBlobsAwaitTime = pGetBlobsAwaitTime;
		WriteBlobsAwaitTime = pWriteBlobsAwaitTime;
		GetBlobsFirstByteTime = pGetBlobsFirstByteTime;
		WriteBlobsFirstByteTime = pWriteBlobsFirstByteTime;
		ValidateBlobGroupsCount = pValidateBlobGroupsCount;
		ValidateBlobGroupsSuccessCount = pValidateBlobGroupsSuccessCount;
		ValidateBlobsElapsedTime = pValidateBlobsElapsedTime;
		DeleteBlobScheduledCount = pDeleteBlobScheduledCount;
	}

	internal ABSConciseLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ABSConciseLog", PropertyDictionary);
	}

	public static void WriteLog(string pPartitionKey, long pGetBlobsElapsedTime, long pWriteBlobsElapsedTime, long pGetBlobsExecutionTime, long pWriteBlobsExecutionTime, long pGetBlobsCPUCycles, long pWriteBlobsCPUCycles, long pEncryptionTime, long pEncryptionCycles, long pDecryptionTime, long pDecryptionCycles, int pGetBlobsCount, int pGetBlobsSuccessCount, int pWriteBlobsCount, int pWriteBlobsSuccessCount, long pGetBlobsBytesSuccess, long pWriteBlobsBytesSuccess, long pTotalCancelledReadCount, long pCancelledNearReadCount, long pDeleteBlobsElapsedTime, long pDeleteBlobsCount, long pDeleteBlobsSuccessCount, long pGetDeletedBlobsCount, int pGetBlobGroupsCount, int pGetBlobGroupsSuccessCount, int pWriteBlobGroupsCount, int pWriteBlobGroupsSuccessCount, long pApplySiteKeyForGetBlobExecutionTime, long pApplySiteKeyForWriteBlobExecutionTime, long pSiteKeyConfigLoadTimeForGetBlob, long pSiteKeyConfigLoadTimeForWriteBlob, long pWriteFarBlobsExecutionTime, long pGetBlobsAwaitTime, long pWriteBlobsAwaitTime, long pGetBlobsFirstByteTime, long pWriteBlobsFirstByteTime, int pValidateBlobGroupsCount, int pValidateBlobGroupsSuccessCount, long pValidateBlobsElapsedTime, long pDeleteBlobScheduledCount)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("PartitionKey", pPartitionKey);
		dictionary.Add("GetBlobsElapsedTime", pGetBlobsElapsedTime);
		dictionary.Add("WriteBlobsElapsedTime", pWriteBlobsElapsedTime);
		dictionary.Add("GetBlobsExecutionTime", pGetBlobsExecutionTime);
		dictionary.Add("WriteBlobsExecutionTime", pWriteBlobsExecutionTime);
		dictionary.Add("GetBlobsCPUCycles", pGetBlobsCPUCycles);
		dictionary.Add("WriteBlobsCPUCycles", pWriteBlobsCPUCycles);
		dictionary.Add("EncryptionTime", pEncryptionTime);
		dictionary.Add("EncryptionCycles", pEncryptionCycles);
		dictionary.Add("DecryptionTime", pDecryptionTime);
		dictionary.Add("DecryptionCycles", pDecryptionCycles);
		dictionary.Add("GetBlobsCount", pGetBlobsCount);
		dictionary.Add("GetBlobsSuccessCount", pGetBlobsSuccessCount);
		dictionary.Add("WriteBlobsCount", pWriteBlobsCount);
		dictionary.Add("WriteBlobsSuccessCount", pWriteBlobsSuccessCount);
		dictionary.Add("GetBlobsBytesSuccess", pGetBlobsBytesSuccess);
		dictionary.Add("WriteBlobsBytesSuccess", pWriteBlobsBytesSuccess);
		dictionary.Add("TotalCancelledReadCount", pTotalCancelledReadCount);
		dictionary.Add("CancelledNearReadCount", pCancelledNearReadCount);
		dictionary.Add("DeleteBlobsElapsedTime", pDeleteBlobsElapsedTime);
		dictionary.Add("DeleteBlobsCount", pDeleteBlobsCount);
		dictionary.Add("DeleteBlobsSuccessCount", pDeleteBlobsSuccessCount);
		dictionary.Add("GetDeletedBlobsCount", pGetDeletedBlobsCount);
		dictionary.Add("GetBlobGroupsCount", pGetBlobGroupsCount);
		dictionary.Add("GetBlobGroupsSuccessCount", pGetBlobGroupsSuccessCount);
		dictionary.Add("WriteBlobGroupsCount", pWriteBlobGroupsCount);
		dictionary.Add("WriteBlobGroupsSuccessCount", pWriteBlobGroupsSuccessCount);
		dictionary.Add("ApplySiteKeyForGetBlobExecutionTime", pApplySiteKeyForGetBlobExecutionTime);
		dictionary.Add("ApplySiteKeyForWriteBlobExecutionTime", pApplySiteKeyForWriteBlobExecutionTime);
		dictionary.Add("SiteKeyConfigLoadTimeForGetBlob", pSiteKeyConfigLoadTimeForGetBlob);
		dictionary.Add("SiteKeyConfigLoadTimeForWriteBlob", pSiteKeyConfigLoadTimeForWriteBlob);
		dictionary.Add("WriteFarBlobsExecutionTime", pWriteFarBlobsExecutionTime);
		dictionary.Add("GetBlobsAwaitTime", pGetBlobsAwaitTime);
		dictionary.Add("WriteBlobsAwaitTime", pWriteBlobsAwaitTime);
		dictionary.Add("GetBlobsFirstByteTime", pGetBlobsFirstByteTime);
		dictionary.Add("WriteBlobsFirstByteTime", pWriteBlobsFirstByteTime);
		dictionary.Add("ValidateBlobGroupsCount", pValidateBlobGroupsCount);
		dictionary.Add("ValidateBlobGroupsSuccessCount", pValidateBlobGroupsSuccessCount);
		dictionary.Add("ValidateBlobsElapsedTime", pValidateBlobsElapsedTime);
		dictionary.Add("DeleteBlobScheduledCount", pDeleteBlobScheduledCount);
		SPSimpleUsageEventLog.WriteLog("ABSConciseLog", dictionary);
	}
}
