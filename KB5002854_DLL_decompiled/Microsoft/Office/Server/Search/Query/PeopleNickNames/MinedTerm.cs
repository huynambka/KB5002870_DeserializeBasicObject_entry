using System;

namespace Microsoft.Office.Server.Search.Query.PeopleNickNames;

internal sealed class MinedTerm : IComparable
{
	public string CandidateTerm { get; private set; }

	public double Confidence { get; set; }

	public MinedTerm(string candidate, double confidence)
	{
		CandidateTerm = candidate;
		Confidence = confidence;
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
