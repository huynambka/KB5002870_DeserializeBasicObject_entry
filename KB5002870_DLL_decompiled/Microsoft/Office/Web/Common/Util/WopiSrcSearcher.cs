using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.Util;

public class WopiSrcSearcher : IPiiSearcher
{
	public List<GenericPiiMatch> GetMatches(string input)
	{
		int startIndex = 0;
		List<GenericPiiMatch> list = new List<GenericPiiMatch>();
		int wopiRelatedUrlStart;
		int wopiRelatedUrlEnd;
		int wopiUrlPiiPartStart;
		int wopiUrlPiiPartEnd;
		while (PiiScrubberUtil.WopiUrlSearcher(input, startIndex, out wopiRelatedUrlStart, out wopiRelatedUrlEnd, out wopiUrlPiiPartStart, out wopiUrlPiiPartEnd))
		{
			list.Add(new GenericPiiMatch(wopiUrlPiiPartStart, wopiUrlPiiPartEnd));
			startIndex = wopiUrlPiiPartEnd;
		}
		return list;
	}
}
