using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class MiningStructureColumnCollectionInternal : CacheBasedNotFilteredCollection
{
	internal static string schemaName = "DMSCHEMA_MINING_STRUCTURE_COLUMNS";

	internal static string columnNameRest = "COLUMN_NAME";

	internal static string structureNameRest = "STRUCTURE_NAME";

	private IAdomdBaseObject parentObject;

	public MiningStructureColumn this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataRow row = internalCollection[index];
			return GetMiningStructureColumnByRow(base.Connection, row, parentObject, base.Catalog, base.SessionId);
		}
	}

	public MiningStructureColumn this[string index]
	{
		get
		{
			MiningStructureColumn miningStructureColumn = Find(index);
			if (null == miningStructureColumn)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return miningStructureColumn;
		}
	}

	internal MiningStructureColumnCollectionInternal(AdomdConnection connection, MiningStructure parentStructure)
		: base(connection)
	{
		string name = parentStructure.Name;
		parentObject = parentStructure;
		InternalConstructor(connection, name);
	}

	internal MiningStructureColumnCollectionInternal(AdomdConnection connection, MiningStructureColumn parentColumn)
		: base(connection)
	{
		string name = parentColumn.ParentMiningStructure.Name;
		parentObject = parentColumn;
		InternalConstructor(connection, name);
	}

	private void InternalConstructor(AdomdConnection connection, string parentStructureName)
	{
		ListDictionary listDictionary = new ListDictionary();
		listDictionary.Add(structureNameRest, parentStructureName);
		ObjectMetadataCache objectMetadataCache = new ObjectMetadataCache(connection, InternalObjectType.InternalTypeMiningStructureColumn, schemaName, listDictionary);
		Initialize(objectMetadataCache);
	}

	public MiningStructureColumn Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		DataRow dataRow = FindObjectByName(index, null, MiningStructureColumn.miningStructureColumnNameColumn);
		if (dataRow == null)
		{
			return null;
		}
		return GetMiningStructureColumnByRow(base.Connection, dataRow, parentObject, base.Catalog, base.SessionId);
	}

	public override IEnumerator GetEnumerator()
	{
		return new MiningStructureColumnsEnumerator(this);
	}

	internal static MiningStructureColumn GetMiningStructureColumnByRow(AdomdConnection connection, DataRow row, IAdomdBaseObject parentObject, string catalog, string sessionId)
	{
		return (MiningStructureColumn)((!(row[0] is DBNull)) ? ((MiningStructureColumn)row[0]) : (row[0] = new MiningStructureColumn(connection, row, parentObject, catalog, sessionId)));
	}

	protected override void PopulateCollection()
	{
		if (isPopulated)
		{
			return;
		}
		base.PopulateCollection();
		string text = "";
		if (parentObject is MiningStructure)
		{
			text = "";
		}
		else if (parentObject is MiningStructureColumn)
		{
			text = ((MiningStructureColumn)parentObject).Name;
		}
		int num = 0;
		num = 0;
		while (num < Count)
		{
			MiningStructureColumn miningStructureColumn = this[num];
			if (miningStructureColumn.ContainingColumn != text)
			{
				internalCollection.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
	}

	internal override void CheckCache()
	{
	}
}
