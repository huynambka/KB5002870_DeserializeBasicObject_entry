using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class MiningModelColumnCollectionInternal : CacheBasedNotFilteredCollection
{
	internal static string schemaName = "DMSCHEMA_MINING_COLUMNS";

	internal static string columnNameRest = "COLUMN_NAME";

	internal static string modelNameRest = "MODEL_NAME";

	private IAdomdBaseObject parentObject;

	public MiningModelColumn this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataRow row = internalCollection[index];
			return GetMiningModelColumnByRow(base.Connection, row, parentObject, base.Catalog, base.SessionId);
		}
	}

	public MiningModelColumn this[string index]
	{
		get
		{
			MiningModelColumn miningModelColumn = Find(index);
			if (null == miningModelColumn)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return miningModelColumn;
		}
	}

	internal MiningModelColumnCollectionInternal(AdomdConnection connection, MiningModel parentModel)
		: base(connection)
	{
		string name = parentModel.Name;
		parentObject = parentModel;
		InternalConstructor(connection, name);
	}

	internal MiningModelColumnCollectionInternal(AdomdConnection connection, MiningModelColumn parentColumn)
		: base(connection)
	{
		string name = parentColumn.ParentMiningModel.Name;
		parentObject = parentColumn;
		InternalConstructor(connection, name);
	}

	private void InternalConstructor(AdomdConnection connection, string parentModelName)
	{
		ListDictionary listDictionary = new ListDictionary();
		listDictionary.Add(modelNameRest, parentModelName);
		ObjectMetadataCache objectMetadataCache = new ObjectMetadataCache(connection, InternalObjectType.InternalTypeMiningModelColumn, schemaName, listDictionary);
		Initialize(objectMetadataCache);
	}

	public MiningModelColumn Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		DataRow dataRow = FindObjectByName(index, null, MiningModelColumn.miningModelColumnNameColumn);
		if (dataRow == null)
		{
			return null;
		}
		return GetMiningModelColumnByRow(base.Connection, dataRow, parentObject, base.Catalog, base.SessionId);
	}

	public override IEnumerator GetEnumerator()
	{
		return new MiningModelColumnsEnumerator(this);
	}

	internal static MiningModelColumn GetMiningModelColumnByRow(AdomdConnection connection, DataRow row, IAdomdBaseObject parentObject, string catalog, string sessionId)
	{
		return (MiningModelColumn)((!(row[0] is DBNull)) ? ((MiningModelColumn)row[0]) : (row[0] = new MiningModelColumn(connection, row, parentObject, catalog, sessionId)));
	}

	protected override void PopulateCollection()
	{
		if (isPopulated)
		{
			return;
		}
		base.PopulateCollection();
		string text = "";
		if (parentObject is MiningModel)
		{
			text = "";
		}
		else if (parentObject is MiningModelColumn)
		{
			text = ((MiningModelColumn)parentObject).Name;
		}
		int num = 0;
		num = 0;
		while (num < Count)
		{
			MiningModelColumn miningModelColumn = this[num];
			if (miningModelColumn.ContainingColumn != text)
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
