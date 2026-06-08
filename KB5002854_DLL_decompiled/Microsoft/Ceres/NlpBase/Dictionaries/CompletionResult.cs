using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.NlpBase.DictionaryInterface;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public class CompletionResult : ICompletionResult, IEqualityComparer<ICompletionResult>
{
	private int hashCode;

	public IEnumerable<IMatchResult> Matches { get; private set; }

	public string Query { get; private set; }

	public double Score { get; private set; }

	public CompletionSourceType CompletionSourceType { get; private set; }

	public CompletionResult(string query, double score, CompletionSourceType completionSourceType, IEnumerable<IMatchResult> matches)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Query = query;
		Score = score;
		CompletionSourceType = completionSourceType;
		Matches = matches;
		hashCode = -1;
	}

	public override string ToString()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		return string.Format(CultureInfo.InvariantCulture, "CompletionResult(Query={0},Score={1},CompletionSourceType={2},Matches=[{3}])", Query, Score, CompletionSourceType, string.Join(";", Matches));
	}

	public bool Equals(ICompletionResult x, ICompletionResult y)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (x == null)
		{
			return y == null;
		}
		if (y == null)
		{
			return false;
		}
		if (Math.Abs(x.Score - y.Score) < 1E-06 && x.CompletionSourceType == y.CompletionSourceType && x.Query.Equals(y.Query, StringComparison.OrdinalIgnoreCase) && ((object)x).GetHashCode() == ((object)y).GetHashCode())
		{
			return EqualUtils.EnumerableEquals((IEnumerable)x.Matches, (IEnumerable)y.Matches);
		}
		return false;
	}

	public int GetHashCode(ICompletionResult obj)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (hashCode == -1)
		{
			hashCode = (int)(Score * 100.0) ^ Query.ToLowerInvariant().GetHashCode() ^ Matches.Aggregate(0, (int current, IMatchResult o) => current ^ o.GetHashCode()) ^ ((object)CompletionSourceType).GetHashCode();
		}
		return hashCode;
	}
}
