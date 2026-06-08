using System;
using System.Collections;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class KpiCollectionInternal : CacheBasedNotFilteredCollection
{
	internal static string schemaName = "MDSCHEMA_KPIS";

	private CubeDef parentCube;

	public Kpi this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataRow row = internalCollection[index];
			return GetKpiByRow(base.Connection, row, parentCube, base.Catalog, base.SessionId);
		}
	}

	public Kpi this[string index]
	{
		get
		{
			Kpi kpi = Find(index);
			if (null == kpi)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return kpi;
		}
	}

	internal KpiCollectionInternal(AdomdConnection connection, CubeDef parentCube)
		: base(connection, InternalObjectType.InternalTypeKpi, parentCube.metadataCache)
	{
		this.parentCube = parentCube;
	}

	public Kpi Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		DataRow dataRow = FindObjectByName(index, null, Kpi.kpiNameColumn);
		if (dataRow == null)
		{
			return null;
		}
		return GetKpiByRow(base.Connection, dataRow, parentCube, base.Catalog, base.SessionId);
	}

	public override IEnumerator GetEnumerator()
	{
		return new KpisEnumerator(this);
	}

	internal static Kpi GetKpiByRow(AdomdConnection connection, DataRow row, CubeDef parentCube, string catalog, string sessionId)
	{
		return (Kpi)((!(row[0] is DBNull)) ? ((Kpi)row[0]) : (row[0] = new Kpi(connection, row, parentCube, catalog, sessionId)));
	}
}
