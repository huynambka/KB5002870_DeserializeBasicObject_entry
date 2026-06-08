using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002601 RID: 9729
	internal static class SPMobileChoiceParser
	{
		// Token: 0x06017B0A RID: 97034 RVA: 0x008FF7F9 File Offset: 0x008FD9F9
		internal static string ToViewText(string str, int limit)
		{
			if (string.IsNullOrEmpty(str))
			{
				return string.Empty;
			}
			return SPMobileUtility.GetEllipsisString(str, limit);
		}

		// Token: 0x06017B0B RID: 97035 RVA: 0x008FF810 File Offset: 0x008FDA10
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
					string @string = SPResource.GetString("MobileEllipsisSymbol", new object[0]);
					return str.Remove(num + text.Length) + @string;
				}
			}
			return str;
		}

		// Token: 0x06017B0C RID: 97036 RVA: 0x008FF86C File Offset: 0x008FDA6C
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

		// Token: 0x06017B0D RID: 97037 RVA: 0x008FF8B4 File Offset: 0x008FDAB4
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
