using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.QueryObject;

internal sealed class QueryObjectSources : IEnumerable<QueryObjectSource>, IEnumerable, IDisposable
{
	private Dictionary<string, QueryObjectSource> m_sourcesByDisplayNames = new Dictionary<string, QueryObjectSource>(StringComparer.OrdinalIgnoreCase);

	private AccessObjectSchemaStore m_sourceObjectsSchemaCache = new AccessObjectSchemaStore(ContextScope.Current.Application, ContextScope.Current.User);

	public int Count => m_sourcesByDisplayNames.Count;

	public AccessObjectSchemaStore SourceObjectsSchemaCache
	{
		get
		{
			return m_sourceObjectsSchemaCache;
		}
		set
		{
			m_sourceObjectsSchemaCache = value;
		}
	}

	public QueryObjectSource Single()
	{
		return m_sourcesByDisplayNames.Values.Single();
	}

	public IEnumerator<QueryObjectSource> GetEnumerator()
	{
		return m_sourcesByDisplayNames.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public IEnumerable<string> GetSourceNames()
	{
		return m_sourcesByDisplayNames.Values.Select((QueryObjectSource source) => source.Name).Distinct(StringComparer.Ordinal);
	}

	public QueryObjectSource Find(string key)
	{
		if (m_sourcesByDisplayNames.TryGetValue(key, out var value))
		{
			return value;
		}
		return null;
	}

	public void Dispose()
	{
		m_sourceObjectsSchemaCache.Dispose();
	}

	internal void Add(QueryObjectSource source)
	{
		if (Find(source.DisplayName) != null)
		{
			ULS.SendTraceTag(128585u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "Query.QueryObjectSources.Add: ambiguous source name provided. Name:{0}", source.DisplayName);
			throw new QueryException(AccessServerMessageId.QueryException_AmbiguousSourceNamesProvided, source.DisplayName);
		}
		m_sourcesByDisplayNames.Add(source.DisplayName, source);
	}

	internal AccessObjectSchema GetSourceSchemaFromCache(string name)
	{
		AccessObjectSchema objectSchema = SourceObjectsSchemaCache.GetObjectSchema(name);
		if (objectSchema == null)
		{
			ULS.SendTraceTag(844378u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "Query.QueryObjectSources.GetSourceSchemaFromCache: invalid source name provided. Name:{0}", name);
			throw new QueryException(AccessServerMessageId.QueryException_InvalidSourceNamesProvided, name);
		}
		return objectSchema;
	}
}
