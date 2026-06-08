using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class DateResultFilter
{
	protected IEnumerable<DateExtractorRuleMatchInfo> RemoveAllMarkItem(List<bool> m_Mark, List<DateExtractorRuleMatchInfo> infos)
	{
		for (int i = 0; i < infos.Count; i++)
		{
			if (!m_Mark[i])
			{
				yield return infos[i];
			}
		}
	}

	internal virtual bool Check(DateExtractorRuleMatchInfo info, string str)
	{
		return true;
	}

	internal virtual bool Check(List<DateExtractorRuleMatchInfo> infos, int index, string str)
	{
		return Check(infos[index], str);
	}

	internal virtual List<DateExtractorRuleMatchInfo> FilterResult(List<DateExtractorRuleMatchInfo> infos, List<DateExtractorToken> tokens, string str)
	{
		List<bool> list = new List<bool>();
		for (int i = 0; i < infos.Count; i++)
		{
			list.Add(Check(infos, i, str));
		}
		return new List<DateExtractorRuleMatchInfo>(RemoveAllMarkItem(list, infos));
	}
}
