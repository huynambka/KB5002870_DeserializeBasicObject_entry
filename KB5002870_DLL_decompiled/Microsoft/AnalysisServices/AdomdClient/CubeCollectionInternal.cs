using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class CubeCollectionInternal : CacheBasedNotFilteredCollection
{
	internal static string schemaName = "MDSCHEMA_CUBES";

	internal static string cubeNameRest = "CUBE_NAME";

	public CubeDef this[int index]
	{
		get
		{
			if (index < 0 || index >= base.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataRowCollection dataRowCollection = internalCollection;
			DataRow row = dataRowCollection[index];
			return GetCubeByRow(row);
		}
	}

	public CubeDef this[string index]
	{
		get
		{
			CubeDef cubeDef = Find(index);
			if (null == cubeDef)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return cubeDef;
		}
	}

	internal CubeCollectionInternal(AdomdConnection connection)
		: base(connection)
	{
		ListDictionary restrictions = new ListDictionary();
		AdomdUtils.AddCubeSourceRestrictionIfApplicable(connection, restrictions);
		ObjectMetadataCache objectMetadataCache = new ObjectMetadataCache(connection, InternalObjectType.InternalTypeCube, schemaName, restrictions);
		Initialize(objectMetadataCache);
	}

	public CubeDef Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		DataRow dataRow = FindObjectByName(index, null, CubeDef.cubeNameColumn);
		if (dataRow == null)
		{
			return null;
		}
		return GetCubeByRow(dataRow);
	}

	private CubeDef GetCubeByRow(DataRow row)
	{
		return (CubeDef)((!(row[0] is DBNull)) ? ((CubeDef)row[0]) : (row[0] = new CubeDef(row, base.Connection, populatedTime, base.Catalog, base.SessionId)));
	}

	internal override void MarkCacheAsNeedCheckForValidness()
	{
		base.MarkCacheAsNeedCheckForValidness();
		if (!isPopulated)
		{
			return;
		}
		foreach (DataRow item in internalCollection)
		{
			if (item[0] is CubeDef)
			{
				CubeDef cubeDef = (CubeDef)item[0];
				cubeDef.metadataCache.MarkNeedCheckForValidness();
			}
		}
	}

	internal override void AbandonCache()
	{
		base.AbandonCache();
		if (!isPopulated)
		{
			return;
		}
		foreach (DataRow item in internalCollection)
		{
			if (item[0] is CubeDef)
			{
				CubeDef cubeDef = (CubeDef)item[0];
				cubeDef.metadataCache.MarkAbandoned();
			}
		}
	}

	public override IEnumerator GetEnumerator()
	{
		return new CubesEnumerator(this);
	}
}
