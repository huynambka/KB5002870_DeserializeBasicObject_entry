using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal sealed class BranchContext
{
	private IDictionary<string, SemiJoinListContainer> m_semiJoinValueLists;

	private bool m_needsStableTuple;

	internal bool NeedsStableTuple
	{
		get
		{
			return m_needsStableTuple;
		}
		set
		{
			m_needsStableTuple = value;
		}
	}

	internal bool HasSemiJoinValueLists => m_semiJoinValueLists.Count > 0;

	internal BranchContext()
	{
		m_semiJoinValueLists = new SortedDictionary<string, SemiJoinListContainer>(StringComparer.Ordinal);
		m_needsStableTuple = true;
	}

	internal BranchContext CloneWithoutSemiJoinLists()
	{
		BranchContext branchContext = new BranchContext();
		branchContext.m_needsStableTuple = m_needsStableTuple;
		return branchContext;
	}

	internal void RemoveSemiJoinValueList(string fieldName)
	{
		m_semiJoinValueLists.Remove(fieldName);
	}

	internal bool TryGetSemiJoinValueList(string fieldName, out SemiJoinListContainer semJoinValueList)
	{
		return m_semiJoinValueLists.TryGetValue(fieldName, out semJoinValueList);
	}

	internal void AddSemiJoinValueList(string fieldName, SemiJoinListContainer semiJoinValueList)
	{
		ULS.ShipAssertTag(1684486521u, ULSCat.msoulscat_ACCSRV14_Query, !m_semiJoinValueLists.ContainsKey(fieldName), "BranchContext.AddSemiJoinValueList: Attempting to add duplicate key.");
		m_semiJoinValueLists.Add(fieldName, semiJoinValueList);
	}

	[Conditional("DEBUG")]
	internal void ValidateFieldMatches(IEnumerable<string> fieldNames)
	{
	}
}
