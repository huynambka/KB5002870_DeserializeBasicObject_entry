using System;
using System.Collections;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class LevelPropertyCollectionInternal : CacheBasedFilteredCollection
{
	internal const string schemaName = "MDSCHEMA_PROPERTIES";

	internal const string propertyType = "PROPERTY_TYPE";

	internal const int MDPROP_MEMBER = 1;

	private Level parentLevel;

	public LevelProperty this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataRow row = internalCollection[index];
			return GetLevelPropertyByRow(base.Connection, row, parentLevel, index);
		}
	}

	public LevelProperty this[string index]
	{
		get
		{
			LevelProperty levelProperty = Find(index);
			if (null == levelProperty)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return levelProperty;
		}
	}

	internal LevelPropertyCollectionInternal(AdomdConnection connection, Level parentLevel)
		: base(connection, InternalObjectType.InternalTypeLevelProperty, parentLevel.ParentHierarchy.ParentDimension.ParentCube.metadataCache)
	{
		this.parentLevel = parentLevel;
		Initialize((DataRow)((IAdomdBaseObject)parentLevel).MetadataData, null);
	}

	public LevelProperty Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		DataRow dataRow = FindObjectByName(index, (DataRow)((IAdomdBaseObject)parentLevel).MetadataData, LevelProperty.levelPropNameColumn);
		if (dataRow == null)
		{
			return null;
		}
		int num = 0;
		DataRow[] array = internalCollection;
		foreach (DataRow dataRow2 in array)
		{
			if (dataRow2 == dataRow)
			{
				break;
			}
			num++;
		}
		return GetLevelPropertyByRow(base.Connection, dataRow, parentLevel, num);
	}

	public override IEnumerator GetEnumerator()
	{
		return new LevelPropsEnumerator(this);
	}

	internal static LevelProperty GetLevelPropertyByRow(AdomdConnection connection, DataRow row, Level parentLevel, int propOrdinal)
	{
		return (LevelProperty)((!(row[0] is DBNull)) ? ((LevelProperty)row[0]) : (row[0] = new LevelProperty(connection, row, parentLevel, propOrdinal)));
	}
}
