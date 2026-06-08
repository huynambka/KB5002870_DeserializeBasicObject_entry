using System;
using System.Collections;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class MeasureCollectionInternal : CacheBasedNotFilteredCollection
{
	internal static string schemaName = "MDSCHEMA_MEASURES";

	private CubeDef parentCube;

	public Measure this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataRow row = internalCollection[index];
			return GetMeasureByRow(base.Connection, row, parentCube, base.Catalog, base.SessionId);
		}
	}

	public Measure this[string index]
	{
		get
		{
			Measure measure = Find(index);
			if (null == measure)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return measure;
		}
	}

	internal MeasureCollectionInternal(AdomdConnection connection, CubeDef parentCube)
		: base(connection, InternalObjectType.InternalTypeMeasure, parentCube.metadataCache)
	{
		this.parentCube = parentCube;
	}

	public Measure Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		DataRow dataRow = FindObjectByName(index, null, Measure.measureNameColumn);
		if (dataRow == null)
		{
			return null;
		}
		return GetMeasureByRow(base.Connection, dataRow, parentCube, base.Catalog, base.SessionId);
	}

	public override IEnumerator GetEnumerator()
	{
		return new MeasuresEnumerator(this);
	}

	internal static Measure GetMeasureByRow(AdomdConnection connection, DataRow row, CubeDef parentCube, string catalog, string sessionId)
	{
		return (Measure)((!(row[0] is DBNull)) ? ((Measure)row[0]) : (row[0] = new Measure(connection, row, parentCube, catalog, sessionId)));
	}
}
