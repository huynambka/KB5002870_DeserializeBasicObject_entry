using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class MiningModelCollectionInternal : CacheBasedNotFilteredCollection
{
	internal static string schemaName = "DMSCHEMA_MINING_MODELS";

	internal static string miningModelNameRest = "MODEL_NAME";

	internal static string structNameRest = "MINING_STRUCTURE";

	private MiningStructure parentObject;

	public MiningModel this[int index]
	{
		get
		{
			if (index < 0 || index >= base.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataRowCollection dataRowCollection = internalCollection;
			DataRow row = dataRowCollection[index];
			return GetMiningModelByRow(row);
		}
	}

	public MiningModel this[string index]
	{
		get
		{
			MiningModel miningModel = Find(index);
			if (null == miningModel)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return miningModel;
		}
	}

	internal MiningModelCollectionInternal(AdomdConnection connection)
		: base(connection)
	{
		ListDictionary restrictions = new ListDictionary();
		ObjectMetadataCache objectMetadataCache = new ObjectMetadataCache(connection, InternalObjectType.InternalTypeMiningModel, schemaName, restrictions);
		Initialize(objectMetadataCache);
	}

	internal MiningModelCollectionInternal(MiningStructure structure)
		: base(structure.ParentConnection)
	{
		ListDictionary restrictions = new ListDictionary { { structNameRest, structure.Name } };
		parentObject = structure;
		ObjectMetadataCache objectMetadataCache = new ObjectMetadataCache(structure.ParentConnection, InternalObjectType.InternalTypeMiningModel, schemaName, restrictions);
		Initialize(objectMetadataCache);
	}

	public MiningModel Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		DataRow dataRow = FindObjectByName(index, null, MiningModel.miningModelNameColumn);
		if (dataRow == null)
		{
			return null;
		}
		return GetMiningModelByRow(dataRow);
	}

	private MiningModel GetMiningModelByRow(DataRow row)
	{
		return (MiningModel)((!(row[0] is DBNull)) ? ((MiningModel)row[0]) : (row[0] = new MiningModel(row, base.Connection, populatedTime, base.Catalog, base.SessionId, parentObject)));
	}

	public override IEnumerator GetEnumerator()
	{
		return new MiningModelsEnumerator(this);
	}

	internal override void CheckCache()
	{
	}
}
