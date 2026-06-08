using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Microsoft.SharePoint.Publishing;

internal class SPLocUtility
{
	internal static string GetLocalizedCountValue(string locText, string intervalText, int count)
	{
		List<string> list = new List<string>();
		string[] separator = new string[1] { "||" };
		string[] separator2 = new string[1] { "," };
		string[] separator3 = new string[1] { "-" };
		string result = "";
		int num = -1;
		list.AddRange(intervalText.Split(separator, StringSplitOptions.None));
		for (int i = 0; i < list.Count; i = checked(i + 1))
		{
			string text = list[i];
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			string[] array = text.Split(separator2, StringSplitOptions.None);
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (string.IsNullOrEmpty(text2))
				{
					continue;
				}
				if (!int.TryParse(text2, out var result2))
				{
					if (text2.IndexOf('-') != -1)
					{
						string[] array3 = text2.Split(separator3, StringSplitOptions.None);
						if (array3 == null || array3.Length != 2)
						{
							continue;
						}
						int result3;
						if (string.IsNullOrEmpty(array3[0]))
						{
							result3 = 0;
						}
						else if (!int.TryParse(array3[0], out result3))
						{
							continue;
						}
						if (count >= result3)
						{
							if (string.IsNullOrEmpty(array3[1]))
							{
								num = i;
								break;
							}
							if (int.TryParse(array3[1], out var result4) && count <= result4)
							{
								num = i;
								break;
							}
						}
					}
					else if (text2.IndexOf('*') != -1)
					{
						string text3 = text2.Trim().Replace("*", "[0-9]*");
						Regex regex = new Regex("^" + text3 + "$");
						if (regex.IsMatch(count.ToString()))
						{
							num = i;
							break;
						}
					}
				}
				else if (count == result2)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				break;
			}
		}
		if (num != -1)
		{
			string[] array4 = locText.Split(separator, StringSplitOptions.None);
			if (array4 != null && array4.Length > num)
			{
				result = array4[num];
			}
		}
		return result;
	}
}
