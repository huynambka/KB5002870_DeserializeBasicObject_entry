using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.Utilities;

internal class SpotlightInfo
{
	private const char spotlightFolderDelimiter = '|';

	private const char spotlightFolderItemSplitter = '=';

	private const char spotlightItemDelimiter = ';';

	private const char spotlightCategoryDelimiter = '$';

	private const char spotlightRecursiveMarker = 'r';

	internal Dictionary<int, List<int>> defaultFolderIds;

	internal Dictionary<int, List<int>> recursiveFolderIds;

	internal SpotlightInfo(string spotlightInfo)
	{
		ParseSpotlightFolders(spotlightInfo);
	}

	public override string ToString()
	{
		string value = ConvertCategoryListToString(defaultFolderIds);
		string value2 = ConvertCategoryListToString(recursiveFolderIds);
		StringBuilder stringBuilder = new StringBuilder(value);
		if (!string.IsNullOrEmpty(value2))
		{
			if (!string.IsNullOrEmpty(value))
			{
				stringBuilder.Append('$');
			}
			stringBuilder.Append('r');
			stringBuilder.Append(value2);
		}
		return stringBuilder.ToString();
	}

	private static string ConvertCategoryListToString(Dictionary<int, List<int>> category)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int key in category.Keys)
		{
			if (category[key].Count > 0)
			{
				stringBuilder.Append(key);
				stringBuilder.Append('=');
				stringBuilder.Append(string.Join(char.ToString(';'), category[key]));
				stringBuilder.Append('|');
			}
		}
		if (stringBuilder.Length > 0)
		{
			return char.ToString('|') + stringBuilder.ToString();
		}
		return stringBuilder.ToString();
	}

	private void ParseSpotlightFolders(string viewSpotlightInfo)
	{
		defaultFolderIds = new Dictionary<int, List<int>>();
		recursiveFolderIds = new Dictionary<int, List<int>>();
		if (string.IsNullOrEmpty(viewSpotlightInfo))
		{
			return;
		}
		string[] array = viewSpotlightInfo.Split('$');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string text2 = text;
			if (string.IsNullOrEmpty(text2))
			{
				continue;
			}
			Dictionary<int, List<int>> dictionary;
			if (text2[0] == 'r')
			{
				text2 = text2.Substring(1);
				dictionary = recursiveFolderIds;
			}
			else
			{
				dictionary = defaultFolderIds;
			}
			string[] array3 = text2.Split('|');
			string[] array4 = array3;
			foreach (string text3 in array4)
			{
				if (string.IsNullOrEmpty(text3))
				{
					continue;
				}
				int num = text3.IndexOf('=');
				if (num <= 0 || num + 1 >= text3.Length || !int.TryParse(text3.Substring(0, num), out var result) || result < 0 || dictionary.ContainsKey(result))
				{
					continue;
				}
				List<int> list = new List<int>();
				string[] array5 = text3.Substring(num + 1).Split(';');
				string[] array6 = array5;
				foreach (string s in array6)
				{
					if (int.TryParse(s, out var result2) && result2 >= 0)
					{
						list.Add(result2);
					}
				}
				if (list.Count > 0)
				{
					dictionary.Add(result, list);
				}
			}
		}
	}
}
