using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public class SubstitutionList : List<SubstitutionPair>
{
	public string Execute(string body)
	{
		if (!string.IsNullOrEmpty(body))
		{
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				SubstitutionPair current = enumerator.Current;
				if (!string.IsNullOrEmpty(current.Token) && current.Value != null)
				{
					body = body.Replace(current.Token, current.Value);
				}
			}
		}
		return body;
	}

	public void Execute(DictionaryWrapper<string, string> dict)
	{
		if (dict == null)
		{
			return;
		}
		foreach (string key in dict.Keys)
		{
			dict[key] = Execute(dict[key]);
		}
	}
}
