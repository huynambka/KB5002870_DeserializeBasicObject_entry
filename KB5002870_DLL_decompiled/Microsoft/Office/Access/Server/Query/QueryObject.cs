using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryObject
{
	private string m_name;

	private string m_caption;

	private List<QueryObjectCalculation> m_calculations = new List<QueryObjectCalculation>();

	private QueryObjectSources m_sources = new QueryObjectSources();

	private QueryObjectOutputs m_outputs = new QueryObjectOutputs();

	private QueryObjectOrdering m_localOrdering = new QueryObjectOrdering();

	private QueryObjectJoins m_joins = new QueryObjectJoins();

	private QueryObjectParameters m_parameters = new QueryObjectParameters();

	private QueryObjectAstContainer m_restriction;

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

	internal QueryObjectOrdering LocalOrdering => m_localOrdering;

	internal IList<QueryObjectCalculation> Calculations => m_calculations;

	internal QueryObjectSources Sources => m_sources;

	internal QueryObjectOutputs Outputs
	{
		get
		{
			return m_outputs;
		}
		set
		{
			m_outputs = value;
		}
	}

	internal QueryObjectJoins Joins => m_joins;

	internal QueryObjectParameters Parameters => m_parameters;

	internal QueryObjectAstContainer Restriction
	{
		get
		{
			if (m_restriction == null)
			{
				m_restriction = new QueryObjectAstContainer();
			}
			return m_restriction;
		}
		set
		{
			m_restriction = value;
		}
	}

	internal void Validate()
	{
		if (m_joins.Count == 0)
		{
			if (m_sources.Count != 1)
			{
				ULS.SendTraceTag(1852535669u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "QueryObject.Validate: Invalid joins with source count.");
				throw new QueryException(AccessServerMessageId.QueryException_InvalidSourceUsageWithoutJoin);
			}
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (QueryObjectJoin join in m_joins)
		{
			string alias = join.Left.Alias;
			string alias2 = join.Right.Alias;
			if (!dictionary.ContainsKey(alias))
			{
				dictionary.Add(alias, alias);
			}
			if (!dictionary.ContainsKey(alias2))
			{
				dictionary.Add(alias2, alias2);
			}
		}
		foreach (QueryObjectOutputDirect directOutput in m_outputs.DirectOutputs)
		{
			string alias3 = directOutput.SourceField.Source.Alias;
			if (!dictionary.ContainsKey(alias3))
			{
				ULS.SendTraceTag(1953854310u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "QueryObject.Validate: Invalid output without supporting join.");
				throw new QueryException(AccessServerMessageId.QueryException_InvalidSourceUsageWithoutJoin);
			}
		}
	}
}
