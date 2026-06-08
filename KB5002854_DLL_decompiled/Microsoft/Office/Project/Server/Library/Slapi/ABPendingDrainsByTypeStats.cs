using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ABPendingDrainsByTypeStats : SPSimpleUsageEvent
{
	internal string DBName;

	internal string Classification;

	internal int BlobCount;

	internal long BlobSize;

	internal int DeadBlobCount;

	internal long DeadBlobSize;

	internal bool IsAzure;

	internal int SizeReservedMB;

	internal int SizeUsedMB;

	internal int DeletedSiteCount;

	internal int SiteCount;

	internal int UsedPagesMB;

	internal DateTime OldestDeletedBlob;

	internal DateTime OldestDeadBlob;

	internal long EventCacheRowCount;

	internal string SqlServerName;

	internal string AzureEdition;

	internal string AzureServiceObjective;

	internal string AzureElasticPoolName;

	internal int AzureElasticPoolDTUs;

	internal int AzureDBMaxDTUs;

	internal int AzureAuditEnabled;

	internal int TotalPagesMB;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("DBName", DBName);
			dictionary.Add("Classification", Classification);
			dictionary.Add("BlobCount", BlobCount);
			dictionary.Add("BlobSize", BlobSize);
			dictionary.Add("DeadBlobCount", DeadBlobCount);
			dictionary.Add("DeadBlobSize", DeadBlobSize);
			dictionary.Add("IsAzure", IsAzure);
			dictionary.Add("SizeReservedMB", SizeReservedMB);
			dictionary.Add("SizeUsedMB", SizeUsedMB);
			dictionary.Add("DeletedSiteCount", DeletedSiteCount);
			dictionary.Add("SiteCount", SiteCount);
			dictionary.Add("UsedPagesMB", UsedPagesMB);
			dictionary.Add("OldestDeletedBlob", OldestDeletedBlob);
			dictionary.Add("OldestDeadBlob", OldestDeadBlob);
			dictionary.Add("EventCacheRowCount", EventCacheRowCount);
			dictionary.Add("SqlServerName", SqlServerName);
			dictionary.Add("AzureEdition", AzureEdition);
			dictionary.Add("AzureServiceObjective", AzureServiceObjective);
			dictionary.Add("AzureElasticPoolName", AzureElasticPoolName);
			dictionary.Add("AzureElasticPoolDTUs", AzureElasticPoolDTUs);
			dictionary.Add("AzureDBMaxDTUs", AzureDBMaxDTUs);
			dictionary.Add("AzureAuditEnabled", AzureAuditEnabled);
			dictionary.Add("TotalPagesMB", TotalPagesMB);
			return dictionary;
		}
	}

	public ABPendingDrainsByTypeStats(string pDBName, string pClassification, int pBlobCount, long pBlobSize, int pDeadBlobCount, long pDeadBlobSize, bool pIsAzure, int pSizeReservedMB, int pSizeUsedMB, int pDeletedSiteCount, int pSiteCount, int pUsedPagesMB, DateTime pOldestDeletedBlob, DateTime pOldestDeadBlob, long pEventCacheRowCount, string pSqlServerName, string pAzureEdition, string pAzureServiceObjective, string pAzureElasticPoolName, int pAzureElasticPoolDTUs, int pAzureDBMaxDTUs, int pAzureAuditEnabled, int pTotalPagesMB)
	{
		DBName = pDBName;
		Classification = pClassification;
		BlobCount = pBlobCount;
		BlobSize = pBlobSize;
		DeadBlobCount = pDeadBlobCount;
		DeadBlobSize = pDeadBlobSize;
		IsAzure = pIsAzure;
		SizeReservedMB = pSizeReservedMB;
		SizeUsedMB = pSizeUsedMB;
		DeletedSiteCount = pDeletedSiteCount;
		SiteCount = pSiteCount;
		UsedPagesMB = pUsedPagesMB;
		OldestDeletedBlob = pOldestDeletedBlob;
		OldestDeadBlob = pOldestDeadBlob;
		EventCacheRowCount = pEventCacheRowCount;
		SqlServerName = pSqlServerName;
		AzureEdition = pAzureEdition;
		AzureServiceObjective = pAzureServiceObjective;
		AzureElasticPoolName = pAzureElasticPoolName;
		AzureElasticPoolDTUs = pAzureElasticPoolDTUs;
		AzureDBMaxDTUs = pAzureDBMaxDTUs;
		AzureAuditEnabled = pAzureAuditEnabled;
		TotalPagesMB = pTotalPagesMB;
	}

	internal ABPendingDrainsByTypeStats()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ABPendingDrainsByTypeStats", PropertyDictionary);
	}

	public static void WriteLog(string pDBName, string pClassification, int pBlobCount, long pBlobSize, int pDeadBlobCount, long pDeadBlobSize, bool pIsAzure, int pSizeReservedMB, int pSizeUsedMB, int pDeletedSiteCount, int pSiteCount, int pUsedPagesMB, DateTime pOldestDeletedBlob, DateTime pOldestDeadBlob, long pEventCacheRowCount, string pSqlServerName, string pAzureEdition, string pAzureServiceObjective, string pAzureElasticPoolName, int pAzureElasticPoolDTUs, int pAzureDBMaxDTUs, int pAzureAuditEnabled, int pTotalPagesMB)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("DBName", pDBName);
		dictionary.Add("Classification", pClassification);
		dictionary.Add("BlobCount", pBlobCount);
		dictionary.Add("BlobSize", pBlobSize);
		dictionary.Add("DeadBlobCount", pDeadBlobCount);
		dictionary.Add("DeadBlobSize", pDeadBlobSize);
		dictionary.Add("IsAzure", pIsAzure);
		dictionary.Add("SizeReservedMB", pSizeReservedMB);
		dictionary.Add("SizeUsedMB", pSizeUsedMB);
		dictionary.Add("DeletedSiteCount", pDeletedSiteCount);
		dictionary.Add("SiteCount", pSiteCount);
		dictionary.Add("UsedPagesMB", pUsedPagesMB);
		dictionary.Add("OldestDeletedBlob", pOldestDeletedBlob);
		dictionary.Add("OldestDeadBlob", pOldestDeadBlob);
		dictionary.Add("EventCacheRowCount", pEventCacheRowCount);
		dictionary.Add("SqlServerName", pSqlServerName);
		dictionary.Add("AzureEdition", pAzureEdition);
		dictionary.Add("AzureServiceObjective", pAzureServiceObjective);
		dictionary.Add("AzureElasticPoolName", pAzureElasticPoolName);
		dictionary.Add("AzureElasticPoolDTUs", pAzureElasticPoolDTUs);
		dictionary.Add("AzureDBMaxDTUs", pAzureDBMaxDTUs);
		dictionary.Add("AzureAuditEnabled", pAzureAuditEnabled);
		dictionary.Add("TotalPagesMB", pTotalPagesMB);
		SPSimpleUsageEventLog.WriteLog("ABPendingDrainsByTypeStats", dictionary);
	}
}
