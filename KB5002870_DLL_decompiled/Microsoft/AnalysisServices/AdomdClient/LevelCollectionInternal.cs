using System;
using System.Collections;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class LevelCollectionInternal : CacheBasedFilteredCollection
{
	internal static string schemaName = "MDSCHEMA_LEVELS";

	internal static string levelUNameRest = "LEVEL_UNIQUE_NAME";

	private Hierarchy parentHierarchy;

	public Level this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataRow row = internalCollection[index];
			return GetLevelByRow(base.Connection, row, parentHierarchy, base.Catalog, base.SessionId);
		}
	}

	public Level this[string index]
	{
		get
		{
			Level level = Find(index);
			if (null == level)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return level;
		}
	}

	internal LevelCollectionInternal(AdomdConnection connection, Hierarchy parentHierarchy)
		: base(connection, InternalObjectType.InternalTypeLevel, parentHierarchy.ParentDimension.ParentCube.metadataCache)
	{
		this.parentHierarchy = parentHierarchy;
		Initialize((DataRow)((IAdomdBaseObject)parentHierarchy).MetadataData, null);
	}

	public Level Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		DataRow dataRow = FindObjectByName(index, (DataRow)((IAdomdBaseObject)parentHierarchy).MetadataData, Level.levelNameColumn);
		if (dataRow == null)
		{
			return null;
		}
		return GetLevelByRow(base.Connection, dataRow, parentHierarchy, base.Catalog, base.SessionId);
	}

	public override IEnumerator GetEnumerator()
	{
		return new LevelsEnumerator(this);
	}

	internal static Level GetLevelByRow(AdomdConnection connection, DataRow row, Hierarchy parentHierarchy, string catalog, string sessionId)
	{
		return (Level)((!(row[0] is DBNull)) ? ((Level)row[0]) : (row[0] = new Level(connection, row, parentHierarchy, catalog, sessionId)));
	}
}
