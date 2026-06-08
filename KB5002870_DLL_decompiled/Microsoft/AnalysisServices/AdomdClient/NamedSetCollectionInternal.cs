using System;
using System.Collections;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class NamedSetCollectionInternal : CacheBasedNotFilteredCollection
{
	internal static string schemaName = "MDSCHEMA_SETS";

	private CubeDef parentCube;

	public NamedSet this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataRow row = internalCollection[index];
			return GetNamedSetByRow(base.Connection, row, parentCube, base.Catalog, base.SessionId);
		}
	}

	public NamedSet this[string index]
	{
		get
		{
			NamedSet namedSet = Find(index);
			if (null == namedSet)
			{
				throw new ArgumentException(SR.Indexer_ObjectNotFound(index), "index");
			}
			return namedSet;
		}
	}

	internal NamedSetCollectionInternal(AdomdConnection connection, CubeDef parentCube)
		: base(connection, InternalObjectType.InternalTypeNamedSet, parentCube.metadataCache)
	{
		this.parentCube = parentCube;
	}

	public NamedSet Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		DataRow dataRow = FindObjectByName(index, null, "SET_NAME");
		if (dataRow == null)
		{
			return null;
		}
		return GetNamedSetByRow(base.Connection, dataRow, parentCube, base.Catalog, base.SessionId);
	}

	public override IEnumerator GetEnumerator()
	{
		return new NamedSetsEnumerator(this);
	}

	internal static NamedSet GetNamedSetByRow(AdomdConnection connection, DataRow row, CubeDef parentCube, string catalog, string sessionId)
	{
		return (NamedSet)((!(row[0] is DBNull)) ? ((NamedSet)row[0]) : (row[0] = new NamedSet(connection, row, parentCube, catalog, sessionId)));
	}
}
