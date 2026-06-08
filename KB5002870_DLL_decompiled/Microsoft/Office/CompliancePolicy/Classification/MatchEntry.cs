using System;
using System.Globalization;

namespace Microsoft.Office.CompliancePolicy.Classification;

public class MatchEntry
{
	public string Context { get; set; }

	public MatchEntryRange MatchRange { get; set; }

	public MatchEntry()
	{
	}

	public MatchEntry(string context, MatchEntryRange matchRange)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.Length == 0)
		{
			throw new ArgumentException("Context is not given.", "context");
		}
		if (matchRange == null)
		{
			throw new ArgumentNullException("matchRange");
		}
		if (matchRange.Start > context.Length - 1)
		{
			throw new ArgumentOutOfRangeException("matchRange", "Bad match range start: " + matchRange.Start);
		}
		if (matchRange.Length == 0 || matchRange.Length + matchRange.Start > context.Length)
		{
			throw new ArgumentOutOfRangeException("matchRange", "Bad match length: " + matchRange.Length);
		}
		Context = context;
		MatchRange = matchRange;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(obj, this))
		{
			return true;
		}
		MatchEntry matchEntry = obj as MatchEntry;
		if (object.ReferenceEquals(matchEntry, null))
		{
			return false;
		}
		return GetHashCode() == matchEntry.GetHashCode();
	}

	public override int GetHashCode()
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0}_{1}_{2}", new object[3]
		{
			(MatchRange != null) ? MatchRange.Start : 0u,
			(MatchRange != null) ? MatchRange.Length : 0u,
			Context
		});
		return text.GetHashCode();
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "MatchEntry [Length={0}, Match Start={1}, Match Length={2}, Context String={3}]", (Context != null) ? Context.Length : 0, (MatchRange != null) ? MatchRange.Start : 0u, (MatchRange != null) ? MatchRange.Length : 0u, Context);
	}
}
