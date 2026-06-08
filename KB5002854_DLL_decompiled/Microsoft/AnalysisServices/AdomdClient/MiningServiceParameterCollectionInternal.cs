using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class MiningServiceParameterCollectionInternal : CacheBasedNotFilteredCollection
{
	internal static string schemaName = "DMSCHEMA_MINING_SERVICE_PARAMETERS";

	internal static string columnNameRest = "PARAMETER_NAME";

	internal static string serviceNameRest = "SERVICE_NAME";

	private MiningService parentService;

	public MiningServiceParameter this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataRow row = internalCollection[index];
			return GetMiningServiceParameterByRow(base.Connection, row, parentService, base.Catalog, base.SessionId);
		}
	}

	public MiningServiceParameter this[string index]
	{
		get
		{
			MiningServiceParameter miningServiceParameter = Find(index);
			if (null == miningServiceParameter)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return miningServiceParameter;
		}
	}

	internal MiningServiceParameterCollectionInternal(AdomdConnection connection, MiningService parentService)
		: base(connection)
	{
		string name = parentService.Name;
		this.parentService = parentService;
		ListDictionary restrictions = new ListDictionary { { serviceNameRest, name } };
		ObjectMetadataCache objectMetadataCache = new ObjectMetadataCache(connection, InternalObjectType.InternalTypeMiningServiceParameter, schemaName, restrictions);
		Initialize(objectMetadataCache);
	}

	public MiningServiceParameter Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		DataRow dataRow = FindObjectByName(index, null, MiningServiceParameter.serviceParameterColumn);
		if (dataRow == null)
		{
			return null;
		}
		return GetMiningServiceParameterByRow(base.Connection, dataRow, parentService, base.Catalog, base.SessionId);
	}

	public override IEnumerator GetEnumerator()
	{
		return new MiningServiceParametersEnumerator(this);
	}

	internal static MiningServiceParameter GetMiningServiceParameterByRow(AdomdConnection connection, DataRow row, IAdomdBaseObject parentObject, string catalog, string sessionId)
	{
		return (MiningServiceParameter)((!(row[0] is DBNull)) ? ((MiningServiceParameter)row[0]) : (row[0] = new MiningServiceParameter(connection, row, parentObject, catalog, sessionId)));
	}

	internal override void CheckCache()
	{
	}
}
