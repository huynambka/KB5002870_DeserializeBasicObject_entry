using System;
using System.Collections.Generic;
using System.Diagnostics.Events;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Monitoring;

internal abstract class CrawlerTraceAggregator<TBuffer> : TraceAggregator<MicrosoftSharePointProductsSharePointServerSearchTraceEventParser, TBuffer> where TBuffer : DataBuffer, new()
{
	private Dictionary<string, Guid> searchAppNameToIdMap;

	private Dictionary<string, string> appGuidToNameMap;

	private Dictionary<string, string> contentSourceIDToNameMap;

	public CrawlerTraceAggregator()
	{
		searchAppNameToIdMap = new Dictionary<string, Guid>();
		appGuidToNameMap = new Dictionary<string, string>();
		contentSourceIDToNameMap = new Dictionary<string, string>();
	}

	public Guid GetSearchApplicationIdFromName(string searchAppName)
	{
		lock (searchAppNameToIdMap)
		{
			Guid value = Guid.Empty;
			if (!searchAppNameToIdMap.TryGetValue(searchAppName, out value))
			{
				SearchServiceApplication applicationByName = SearchServiceApplication.GetApplicationByName(searchAppName);
				if ((SPPersistedObject)(object)applicationByName != (SPPersistedObject)null)
				{
					value = ((SPPersistedObject)applicationByName).Id;
					searchAppNameToIdMap[searchAppName] = value;
				}
			}
			return value;
		}
	}

	public string GetAppGuidToNameMap(string applicationGuidAsString)
	{
		if (!appGuidToNameMap.TryGetValue(applicationGuidAsString, out var value))
		{
			SearchServiceApplication applicationByName = SearchServiceApplication.GetApplicationByName(applicationGuidAsString);
			if ((SPPersistedObject)(object)applicationByName != (SPPersistedObject)null)
			{
				value = ((SPPersistedObject)applicationByName).Name;
				appGuidToNameMap[applicationGuidAsString] = value;
			}
		}
		return value;
	}

	public string GetContentSourceNameFromID(string strAppGuid, int contentSourceID)
	{
		string value = "";
		string key = strAppGuid + contentSourceID;
		try
		{
			if (!contentSourceIDToNameMap.TryGetValue(key, out value))
			{
				SearchServiceApplication applicationByName = SearchServiceApplication.GetApplicationByName(strAppGuid);
				if ((SPPersistedObject)(object)applicationByName != (SPPersistedObject)null)
				{
					value = applicationByName.GetContentSourceNameFromID(contentSourceID);
					contentSourceIDToNameMap[key] = value;
				}
			}
		}
		catch (Exception)
		{
			value = "DeletedContentSource_ID_" + contentSourceID;
			contentSourceIDToNameMap[key] = value;
		}
		return value;
	}
}
