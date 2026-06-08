using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Access.Services.Expressions;

namespace Microsoft.Office.Access.Services.Design.Queries.QueryObject;

internal sealed class QueryObject : IDisposable
{
	private string m_name;

	private string m_namespace = "Access";

	private string m_caption;

	private bool m_isDistinct;

	private QueryObjectSources m_sources = new QueryObjectSources();

	private QueryObjectOutputs m_outputs = new QueryObjectOutputs();

	private QueryObjectJoins m_joins = new QueryObjectJoins();

	private Expression m_restriction;

	private QueryObjectOrdering m_orderings = new QueryObjectOrdering();

	private QueryObjectParameters m_parameters = new QueryObjectParameters();

	private QueryObjectGroups m_groups = new QueryObjectGroups();

	private Expression m_groupRestriction;

	private uint? m_topRows;

	private float? m_topPercent;

	private QueryReferenceResolver m_referenceResolver;

	internal string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	internal string Namespace
	{
		get
		{
			return m_namespace;
		}
		set
		{
			m_namespace = value;
		}
	}

	internal string Caption
	{
		get
		{
			return m_caption;
		}
		set
		{
			m_caption = value;
		}
	}

	internal bool IsDistinct
	{
		get
		{
			return m_isDistinct;
		}
		set
		{
			m_isDistinct = value;
		}
	}

	internal uint? TopRows
	{
		get
		{
			return m_topRows;
		}
		set
		{
			m_topRows = value;
		}
	}

	internal float? TopPercent
	{
		get
		{
			return m_topPercent;
		}
		set
		{
			m_topPercent = value;
		}
	}

	internal QueryObjectSources Sources => m_sources;

	internal QueryObjectOutputs Outputs => m_outputs;

	internal QueryObjectJoins Joins => m_joins;

	internal Expression Restriction
	{
		get
		{
			return m_restriction;
		}
		set
		{
			m_restriction = value;
		}
	}

	internal QueryObjectParameters Parameters => m_parameters;

	internal QueryObjectOrdering Ordering => m_orderings;

	internal QueryObjectGroups Groups => m_groups;

	internal Expression GroupRestriction
	{
		get
		{
			return m_groupRestriction;
		}
		set
		{
			m_groupRestriction = value;
		}
	}

	internal QueryReferenceResolver ReferenceResolver => m_referenceResolver;

	internal QueryObject()
	{
		m_referenceResolver = new QueryReferenceResolver(m_parameters);
	}

	internal void UpdateNamespaceOfQuerySources(string newNamespace)
	{
		IEnumerable<QueryObjectSource> enumerable = m_sources.Where((QueryObjectSource source) => source.IsQuery);
		foreach (QueryObjectSource item in enumerable)
		{
			item.Namespace = newNamespace;
		}
	}

	public void Dispose()
	{
		m_sources.Dispose();
	}
}
