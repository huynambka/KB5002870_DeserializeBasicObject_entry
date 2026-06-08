using System;
using System.Collections;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class DimensionCollectionInternal : CacheBasedNotFilteredCollection
{
	internal static string schemaName = "MDSCHEMA_DIMENSIONS";

	internal static string dimUNameRest = "DIMENSION_UNIQUE_NAME";

	private CubeDef parentCube;

	public Dimension this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataRow row = internalCollection[index];
			return GetDimensionByRow(base.Connection, row, parentCube, base.Catalog, base.SessionId);
		}
	}

	public Dimension this[string index]
	{
		get
		{
			Dimension dimension = Find(index);
			if (null == dimension)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index));
			}
			return dimension;
		}
	}

	internal DimensionCollectionInternal(AdomdConnection connection, CubeDef parentCube)
		: base(connection, InternalObjectType.InternalTypeDimension, parentCube.metadataCache)
	{
		this.parentCube = parentCube;
	}

	public Dimension Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		DataRow dataRow = FindObjectByName(index, null, Dimension.dimensionNameColumn);
		if (dataRow == null)
		{
			return null;
		}
		return GetDimensionByRow(base.Connection, dataRow, parentCube, base.Catalog, base.SessionId);
	}

	public override IEnumerator GetEnumerator()
	{
		return new DimensionsEnumerator(this);
	}

	internal static Dimension GetDimensionByRow(AdomdConnection connection, DataRow row, CubeDef parentCube, string catalog, string sessionId)
	{
		return (Dimension)((!(row[0] is DBNull)) ? ((Dimension)row[0]) : (row[0] = new Dimension(connection, row, parentCube, catalog, sessionId)));
	}
}
