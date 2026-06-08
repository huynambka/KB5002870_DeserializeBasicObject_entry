using System;
using System.Collections;
using System.Collections.Specialized;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Server.Search.Query;

internal class Pattern
{
	private string _matchPattern;

	private StringCollection _matchVariables;

	private Hashtable _matchvalues = new Hashtable();

	private string _query;

	private Regex _regex;

	private static Regex varSearchRegex = new Regex("\\(\\?\\<([A-Za-z_][A-Za-z0-9_]*)");

	internal static string WholeMatch = "-pattern-";

	internal static string DidMatch = "-didMatch-";

	internal string MatchPattern
	{
		get
		{
			return _matchPattern;
		}
		set
		{
			_matchPattern = value;
			if (value == null)
			{
				_regex = null;
				return;
			}
			_regex = new Regex(value);
			_matchVariables = new StringCollection();
			MatchCollection matchCollection = varSearchRegex.Matches(value);
			foreach (Match item in matchCollection)
			{
				_matchVariables.Add(item.Groups[1].Value);
			}
		}
	}

	internal StringCollection MatchVariables
	{
		get
		{
			return _matchVariables;
		}
		set
		{
			_matchVariables = value;
		}
	}

	internal Pattern(string regexString)
	{
		MatchPattern = regexString;
	}

	internal StringCollection MatchValues(string variable)
	{
		return (StringCollection)_matchvalues[variable];
	}

	internal void Match(string s)
	{
		if (s != _query)
		{
			_query = s;
			_matchvalues = new Hashtable();
			parsequery(s);
		}
	}

	private void parsequery(string query)
	{
		if (MatchPattern == null || MatchPattern == string.Empty)
		{
			return;
		}
		if (_regex == null)
		{
			_regex = new Regex(MatchPattern);
		}
		if (_regex == null)
		{
			return;
		}
		StringCollection matchVariables = MatchVariables;
		MatchCollection matchCollection = _regex.Matches(string.IsNullOrEmpty(query) ? "" : query);
		foreach (Match item in matchCollection)
		{
			if (_matchvalues[WholeMatch] == null)
			{
				_matchvalues[WholeMatch] = new StringCollection();
			}
			((StringCollection)_matchvalues[WholeMatch]).Add(item.Groups[0].Value);
			StringEnumerator enumerator2 = matchVariables.GetEnumerator();
			try
			{
				while (enumerator2.MoveNext())
				{
					string current = enumerator2.Current;
					if (!string.IsNullOrEmpty(item.Groups[current].Value))
					{
						if (_matchvalues[current] == null)
						{
							_matchvalues[current] = new StringCollection();
						}
						((StringCollection)_matchvalues[current]).Add(item.Groups[current].Value);
					}
				}
			}
			finally
			{
				if (enumerator2 is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		_matchVariables.Add(WholeMatch);
		_matchVariables.Add(DidMatch);
		if (matchCollection.Count > 0)
		{
			_matchvalues[DidMatch] = new StringCollection();
			((StringCollection)_matchvalues[DidMatch]).Add(" ");
		}
	}
}
