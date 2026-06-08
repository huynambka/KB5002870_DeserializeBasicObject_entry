using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.Util;

public class ProofTokenSearcher : IPiiSearcher
{
	public List<GenericPiiMatch> GetMatches(string input)
	{
		int i = 0;
		List<GenericPiiMatch> list = new List<GenericPiiMatch>();
		int startOfValue;
		int endOfValue;
		while (MsoSpHttpUtility.FindNextProofTokenKey(input, i, out startOfValue, out endOfValue))
		{
			list.Add(new GenericPiiMatch(startOfValue, endOfValue));
			i = endOfValue;
		}
		return list;
	}
}
