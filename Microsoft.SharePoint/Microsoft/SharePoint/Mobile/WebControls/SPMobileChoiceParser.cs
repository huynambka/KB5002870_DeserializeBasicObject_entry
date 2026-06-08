using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002548 RID: 9544
	internal static class SPMobileChoiceParser
	{
		// Token: 0x060176A5 RID: 95909 RVA: 0x008EE7BF File Offset: 0x008EC9BF
		internal static string ToViewText(string str, int limit)
		{
			if (string.IsNullOrEmpty(str))
			{
				return string.Empty;
			}
			return SPMobileUtility.GetEllipsisString(str, limit);
		}

		// Token: 0x060176A6 RID: 95910 RVA: 0x008EE7D8 File Offset: 0x008EC9D8
		internal static string ToDisplayText(string str, int limit)
		{
			if (string.IsNullOrEmpty(str))
			{
				return string.Empty;
			}
			if (limit > 0)
			{
				string text = "; ";
				int num = SPMobileChoiceParser.IndexOfNthOccurrence(str, text, limit);
				if (num != -1)
				{
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileEllipsisSymbol", new object[0]);
					return str.Remove(num + text.Length) + @string;
				}
			}
			return str;
		}

		// Token: 0x060176A7 RID: 95911 RVA: 0x008EE838 File Offset: 0x008ECA38
		internal static int IndexOfNthOccurrence(string source, string targetString, int n)
		{
			int num = -1;
			if (!string.IsNullOrEmpty(source))
			{
				StringComparison stringComparison = StringComparison.Ordinal;
				num = source.IndexOf(targetString, 0, stringComparison);
				int num2 = 1;
				while (num2 < n && num != -1)
				{
					num = source.IndexOf(targetString, num + targetString.Length, stringComparison);
					num2++;
				}
			}
			return num;
		}

		// Token: 0x060176A8 RID: 95912 RVA: 0x008EE880 File Offset: 0x008ECA80
		internal static string Parse(string str, int textLimit)
		{
			if (!string.IsNullOrEmpty(str))
			{
				string text = ";#";
				int num = str.IndexOf(text, StringComparison.Ordinal);
				if (num == -1)
				{
					return SPMobileUtility.GetEllipsisString(str, textLimit);
				}
				string text2 = "; ";
				string[] array = new string[] { text };
				StringSplitOptions stringSplitOptions = StringSplitOptions.RemoveEmptyEntries;
				bool flag = !str.EndsWith(text, StringComparison.Ordinal);
				if (flag)
				{
					int num2 = 3;
					string[] array2 = str.Split(array, num2, stringSplitOptions);
					if (array2.Length == num2)
					{
						return SPMobileChoiceParser.Parse(array2[1], textLimit) + text2 + SPMobileChoiceParser.Parse(array2[2], textLimit);
					}
					if (array2.Length == num2 - 1)
					{
						return SPMobileChoiceParser.Parse(array2[1], textLimit);
					}
				}
				else if (num == 0)
				{
					int num3 = 2;
					string[] array3 = str.Split(array, num3, stringSplitOptions);
					if (array3.Length == num3)
					{
						return SPMobileChoiceParser.Parse(array3[0], textLimit) + text2 + SPMobileChoiceParser.Parse(text + array3[1], textLimit);
					}
					if (array3.Length == num3 - 1)
					{
						return SPMobileChoiceParser.Parse(array3[0], textLimit);
					}
				}
			}
			return string.Empty;
		}
	}
}
