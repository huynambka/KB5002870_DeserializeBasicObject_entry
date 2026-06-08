using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class MiningStructureCollectionInternal : CacheBasedNotFilteredCollection
{
	internal static string schemaName = "DMSCHEMA_MINING_STRUCTURES";

	internal static string miningStructureNameRest = "STRUCTURE_NAME";

	public MiningStructure this[int index]
	{
		get
		{
			if (index < 0 || index >= base.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataRowCollection dataRowCollection = internalCollection;
			DataRow row = dataRowCollection[index];
			return GetMiningStructureByRow(row);
		}
	}

	public MiningStructure this[string index]
	{
		get
		{
			MiningStructure miningStructure = Find(index);
			if (null == miningStructure)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return miningStructure;
		}
	}

	internal MiningStructureCollectionInternal(AdomdConnection connection)
		: base(connection)
	{
		ListDictionary restrictions = new ListDictionary();
		ObjectMetadataCache objectMetadataCache = new ObjectMetadataCache(connection, InternalObjectType.InternalTypeMiningStructure, schemaName, restrictions);
		Initialize(objectMetadataCache);
	}

	public MiningStructure Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		DataRow dataRow = FindObjectByName(index, null, MiningStructure.miningStructureNameColumn);
		if (dataRow == null)
		{
			return null;
		}
		return GetMiningStructureByRow(dataRow);
	}

	private MiningStructure GetMiningStructureByRow(DataRow row)
	{
		return (MiningStructure)((!(row[0] is DBNull)) ? ((MiningStructure)row[0]) : (row[0] = new MiningStructure(row, base.Connection, populatedTime, base.Catalog, base.SessionId)));
	}

	public override IEnumerator GetEnumerator()
	{
		return new MiningStructuresEnumerator(this);
	}

	internal override void CheckCache()
	{
	}
}
