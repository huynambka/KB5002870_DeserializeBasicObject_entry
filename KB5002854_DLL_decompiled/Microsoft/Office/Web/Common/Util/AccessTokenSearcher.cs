using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.Util;

public class AccessTokenSearcher : IPiiSearcher
{
	public List<GenericPiiMatch> GetMatches(string input)
	{
		int i = 0;
		List<GenericPiiMatch> list = new List<GenericPiiMatch>();
		int startOfValue;
		int j;
		while (MsoSpHttpUtility.FindNextAccessTokenKey(input, i, out startOfValue, out j))
		{
			int num = j;
			for (j = startOfValue; j < num && MsoSpHttpUtility.IsValidQueryParamChar(input[j]); j = checked(j + 1))
			{
			}
			if (j > startOfValue)
			{
				list.Add(new GenericPiiMatch(startOfValue, j));
			}
			i = j;
		}
		return list;
	}
}
