using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.Topology;

[Guid("64fa9141-1357-4731-942c-ad684c1934b1")]
internal class SearchTopologyMainJobData : SPPersistedObject
{
	[Persisted]
	private string internalExceptionMessage;

	[Persisted]
	private Dictionary<string, object> jobResultStorage;

	private static readonly string constObjectName = "SearchTopologyMainJobData";

	public string InternalException
	{
		get
		{
			SearchTopologyMainJobData searchTopologyMainJobData = (SearchTopologyMainJobData)((SPPersistedObject)this).Clone();
			return searchTopologyMainJobData.internalExceptionMessage;
		}
		set
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected O, but got Unknown
			((SPPersistedObject)this).RunWithConcurrencyRetries((CodeToRunWithRetries)delegate
			{
				internalExceptionMessage = value;
				((SPPersistedObject)this).Update();
			});
		}
	}

	private SearchTopologyMainJobData(SPPersistedObject parent, string objectName)
		: base(objectName, parent)
	{
		jobResultStorage = new Dictionary<string, object>();
	}

	public SearchTopologyMainJobData()
	{
	}

	public static SearchTopologyMainJobData GetInstance(SearchServiceApplication searchServiceApplication, JobOperationType operationType, string constellationName)
	{
		SPPersistedObject parent = (SPPersistedObject)(object)searchServiceApplication;
		string fullObjectName = GetFullObjectName(constellationName, operationType);
		SearchTopologyMainJobData mainJobData = null;
		SearchServiceApplication.CreateOrFetchIgnoreSPDuplicateObjectException($"Creating or fetching {fullObjectName} object from configDb", delegate
		{
			mainJobData = parent.GetChild<SearchTopologyMainJobData>(fullObjectName);
			if ((SPPersistedObject)(object)mainJobData == (SPPersistedObject)null)
			{
				mainJobData = new SearchTopologyMainJobData(parent, fullObjectName);
				((SPPersistedObject)mainJobData).Update();
			}
			else
			{
				mainJobData = ((SPPersistedObject)mainJobData).Clone() as SearchTopologyMainJobData;
			}
		}, null, 4);
		return mainJobData;
	}

	public static string GetFullObjectName(string constellationName, JobOperationType operationType)
	{
		return $"{constObjectName}-{operationType}-{constellationName}";
	}

	public object GetJobResult(string key)
	{
		SearchTopologyMainJobData searchTopologyMainJobData = (SearchTopologyMainJobData)((SPPersistedObject)this).Clone();
		if (searchTopologyMainJobData.jobResultStorage.ContainsKey(key))
		{
			return searchTopologyMainJobData.jobResultStorage[key];
		}
		return null;
	}

	public void PutJobResult(string key, object value)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		((SPPersistedObject)this).RunWithConcurrencyRetries((CodeToRunWithRetries)delegate
		{
			if (jobResultStorage.ContainsKey(key))
			{
				jobResultStorage[key] = value;
			}
			else
			{
				jobResultStorage.Add(key, value);
			}
			((SPPersistedObject)this).Update();
		});
	}

	public static string GetObjectName(string constellationName, JobOperationType operation)
	{
		return $"MainJobData-{constellationName}-{operation}";
	}

	internal void Clear()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		((SPPersistedObject)this).RunWithConcurrencyRetries((CodeToRunWithRetries)delegate
		{
			internalExceptionMessage = string.Empty;
			jobResultStorage.Clear();
			((SPPersistedObject)this).Update();
		});
	}
}
