using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.ApplicationPages;

public static class DictionaryExtensions
{
	public static string Stringify(this Dictionary<string, int> dictionary)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, int> item in dictionary)
		{
			stringBuilder.AppendLine($"{item.Key}: {item.Value}");
		}
		return stringBuilder.ToString();
	}
}
