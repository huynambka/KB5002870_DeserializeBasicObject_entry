using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class DLPClassificationResultLog : SPSimpleUsageEvent
{
	internal string SearchVersion;

	internal Guid TenantId;

	internal Guid SiteCollectionId;

	internal Guid DocumentUniqueId;

	internal string DocumentFileExtension;

	internal DateTime DocumentCreatedTime;

	internal DateTime DocumentLastModifiedTime;

	internal bool IsClassified;

	internal bool IsProcessingAborted;

	internal long ProcessingTimeInMilliseconds;

	internal long ContentLength;

	internal long CharactersProcessed;

	internal int ResultCount;

	internal string ClassificationResults;

	internal string SerializedData;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SearchVersion", SearchVersion);
			dictionary.Add("TenantId", TenantId);
			dictionary.Add("SiteCollectionId", SiteCollectionId);
			dictionary.Add("DocumentUniqueId", DocumentUniqueId);
			dictionary.Add("DocumentFileExtension", DocumentFileExtension);
			dictionary.Add("DocumentCreatedTime", DocumentCreatedTime);
			dictionary.Add("DocumentLastModifiedTime", DocumentLastModifiedTime);
			dictionary.Add("IsClassified", IsClassified);
			dictionary.Add("IsProcessingAborted", IsProcessingAborted);
			dictionary.Add("ProcessingTimeInMilliseconds", ProcessingTimeInMilliseconds);
			dictionary.Add("ContentLength", ContentLength);
			dictionary.Add("CharactersProcessed", CharactersProcessed);
			dictionary.Add("ResultCount", ResultCount);
			dictionary.Add("ClassificationResults", ClassificationResults);
			dictionary.Add("SerializedData", SerializedData);
			return dictionary;
		}
	}

	public DLPClassificationResultLog(string pSearchVersion, Guid pTenantId, Guid pSiteCollectionId, Guid pDocumentUniqueId, string pDocumentFileExtension, DateTime pDocumentCreatedTime, DateTime pDocumentLastModifiedTime, bool pIsClassified, bool pIsProcessingAborted, long pProcessingTimeInMilliseconds, long pContentLength, long pCharactersProcessed, int pResultCount, string pClassificationResults, string pSerializedData)
	{
		SearchVersion = pSearchVersion;
		TenantId = pTenantId;
		SiteCollectionId = pSiteCollectionId;
		DocumentUniqueId = pDocumentUniqueId;
		DocumentFileExtension = pDocumentFileExtension;
		DocumentCreatedTime = pDocumentCreatedTime;
		DocumentLastModifiedTime = pDocumentLastModifiedTime;
		IsClassified = pIsClassified;
		IsProcessingAborted = pIsProcessingAborted;
		ProcessingTimeInMilliseconds = pProcessingTimeInMilliseconds;
		ContentLength = pContentLength;
		CharactersProcessed = pCharactersProcessed;
		ResultCount = pResultCount;
		ClassificationResults = pClassificationResults;
		SerializedData = pSerializedData;
	}

	internal DLPClassificationResultLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("DLPClassificationResultLog", PropertyDictionary);
	}

	public static void WriteLog(string pSearchVersion, Guid pTenantId, Guid pSiteCollectionId, Guid pDocumentUniqueId, string pDocumentFileExtension, DateTime pDocumentCreatedTime, DateTime pDocumentLastModifiedTime, bool pIsClassified, bool pIsProcessingAborted, long pProcessingTimeInMilliseconds, long pContentLength, long pCharactersProcessed, int pResultCount, string pClassificationResults, string pSerializedData)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SearchVersion", pSearchVersion);
		dictionary.Add("TenantId", pTenantId);
		dictionary.Add("SiteCollectionId", pSiteCollectionId);
		dictionary.Add("DocumentUniqueId", pDocumentUniqueId);
		dictionary.Add("DocumentFileExtension", pDocumentFileExtension);
		dictionary.Add("DocumentCreatedTime", pDocumentCreatedTime);
		dictionary.Add("DocumentLastModifiedTime", pDocumentLastModifiedTime);
		dictionary.Add("IsClassified", pIsClassified);
		dictionary.Add("IsProcessingAborted", pIsProcessingAborted);
		dictionary.Add("ProcessingTimeInMilliseconds", pProcessingTimeInMilliseconds);
		dictionary.Add("ContentLength", pContentLength);
		dictionary.Add("CharactersProcessed", pCharactersProcessed);
		dictionary.Add("ResultCount", pResultCount);
		dictionary.Add("ClassificationResults", pClassificationResults);
		dictionary.Add("SerializedData", pSerializedData);
		SPSimpleUsageEventLog.WriteLog("DLPClassificationResultLog", dictionary);
	}
}
