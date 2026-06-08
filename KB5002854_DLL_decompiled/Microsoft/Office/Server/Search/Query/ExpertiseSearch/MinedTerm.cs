using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Query.ExpertiseSearch;

public sealed class MinedTerm : IComparable
{
	public string CandidateTerm { get; private set; }

	public double Confidence { get; set; }

	public List<int> Paths { get; set; }

	public MinedTerm(string candidate, double confidence, List<int> docPaths)
	{
		CandidateTerm = candidate;
		Confidence = confidence;
		Paths = docPaths;
	}

	public int CompareTo(object o)
	{
		if (o != null && o is MinedTerm minedTerm)
		{
			if (Confidence == minedTerm.Confidence)
			{
				return 0;
			}
			if (Confidence < minedTerm.Confidence)
			{
				return 1;
			}
			return -1;
		}
		return -1;
	}
}
