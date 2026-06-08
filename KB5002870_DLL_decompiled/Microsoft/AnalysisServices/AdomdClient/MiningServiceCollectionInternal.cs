using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class MiningServiceCollectionInternal : CacheBasedNotFilteredCollection
{
	internal static string schemaName = "DMSCHEMA_MINING_SERVICES";

	internal static string miningServiceNameRest = "SERVICE_NAME";

	public MiningService this[int index]
	{
		get
		{
			if (index < 0 || index >= base.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataRowCollection dataRowCollection = internalCollection;
			DataRow row = dataRowCollection[index];
			return GetMiningServiceByRow(row);
		}
	}

	public MiningService this[string index]
	{
		get
		{
			MiningService miningService = Find(index);
			if (null == miningService)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return miningService;
		}
	}

	internal MiningServiceCollectionInternal(AdomdConnection connection)
		: base(connection)
	{
		ListDictionary restrictions = new ListDictionary();
		ObjectMetadataCache objectMetadataCache = new ObjectMetadataCache(connection, InternalObjectType.InternalTypeMiningService, schemaName, restrictions);
		Initialize(objectMetadataCache);
	}

	public MiningService Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		DataRow dataRow = FindObjectByName(index, null, MiningService.miningServiceNameColumn);
		if (dataRow == null)
		{
			return null;
		}
		return GetMiningServiceByRow(dataRow);
	}

	private MiningService GetMiningServiceByRow(DataRow row)
	{
		return (MiningService)((!(row[0] is DBNull)) ? ((MiningService)row[0]) : (row[0] = new MiningService(row, base.Connection, populatedTime, base.Catalog, base.SessionId)));
	}

	public override IEnumerator GetEnumerator()
	{
		return new MiningServicesEnumerator(this);
	}
}
