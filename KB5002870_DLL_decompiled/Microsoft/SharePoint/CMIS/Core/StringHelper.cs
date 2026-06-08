using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

public class StringHelper
{
	public static string ReplaceFirstString(string content, string oldData, string newData, int indexStart, StringComparison compareType)
	{
		if (string.IsNullOrEmpty(content) || string.IsNullOrEmpty(oldData) || indexStart < 0 || string.Equals(oldData, newData, StringComparison.Ordinal))
		{
			return content;
		}
		int num = content.IndexOf(oldData, indexStart, compareType);
		if (num == -1)
		{
			return content;
		}
		string text = content.Substring(0, num);
		string text2 = content.Substring(checked(num + oldData.Length));
		return text + newData + text2;
	}

	public static string TrimString(string data)
	{
		if (string.IsNullOrEmpty(data))
		{
			return data;
		}
		data = data.Trim();
		checked
		{
			if (data.StartsWith("'", StringComparison.Ordinal) && data.EndsWith("'", StringComparison.Ordinal) && data.Length >= 2)
			{
				string text = data.Substring(1, data.Length - 2);
				if (!text.Contains("'"))
				{
					data = text;
				}
			}
			else if (data.StartsWith("\"", StringComparison.Ordinal) && data.EndsWith("\"", StringComparison.Ordinal) && data.Length >= 2)
			{
				string text2 = data.Substring(1, data.Length - 2);
				if (!text2.Contains("\""))
				{
					data = text2;
				}
			}
			return data;
		}
	}

	public static string RemoveRedudantSpace(string data)
	{
		if (string.IsNullOrEmpty(data))
		{
			return data;
		}
		string text = data;
		while (true)
		{
			string text2 = text.Replace("  ", " ");
			if (text2 == text)
			{
				break;
			}
			text = text2;
		}
		return text;
	}

	public static string ExtractPreviousWord(string sentence, int indexOfPivot, out int indexLeftMostPos)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		indexLeftMostPos = -1;
		if (string.IsNullOrEmpty(sentence) || indexOfPivot <= 0 || indexOfPivot >= sentence.Length)
		{
			ULS.SendTraceTag(373840u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StringHelper::ExtractPreviousWord() - sentence='{0}'. indexOfPivot='{1}'. sentenceLength='{2}'. Throwing.", (sentence != null) ? sentence : "NULL", indexOfPivot.ToString(CultureInfo.InvariantCulture), (sentence != null) ? sentence.Length.ToString(CultureInfo.InvariantCulture) : "NULL");
			throw new InvalidArgumentException("statement", (string)null);
		}
		checked
		{
			int num = indexOfPivot - 1;
			while (true)
			{
				if (num == 0)
				{
					return null;
				}
				if (sentence[num] != ' ')
				{
					break;
				}
				num--;
			}
			int num2;
			for (num2 = num; num2 != 0; num2--)
			{
				if (sentence[num2] == ' ')
				{
					num2++;
					break;
				}
			}
			indexLeftMostPos = num2;
			return sentence.Substring(num2, num - num2 + 1);
		}
	}

	public static string ExtractNextWord(string sentence, int indexOfPivot, out int indexRightMostPos)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		indexRightMostPos = -1;
		checked
		{
			if (string.IsNullOrEmpty(sentence) || indexOfPivot < 0 || indexOfPivot >= sentence.Length - 1)
			{
				ULS.SendTraceTag(373841u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StringHelper::ExtractNextWord() - sentence='{0}'. indexOfPivot='{1}'. sentenceLength='{2}'. Throwing.", (sentence != null) ? sentence : "NULL", indexOfPivot.ToString(CultureInfo.InvariantCulture), (sentence != null) ? sentence.Length.ToString(CultureInfo.InvariantCulture) : "NULL");
				throw new InvalidArgumentException("statement", (string)null);
			}
			int num = indexOfPivot + 1;
			while (true)
			{
				if (num == sentence.Length - 1)
				{
					return null;
				}
				if (sentence[num] != ' ')
				{
					break;
				}
				num++;
			}
			int i;
			for (i = num; i != sentence.Length - 1; i++)
			{
				if (sentence[i] == ' ')
				{
					i--;
					break;
				}
			}
			indexRightMostPos = i;
			return sentence.Substring(num, i - num + 1);
		}
	}

	public static void ExtractEquation(string sentence, int indexOfEqualSign, out string leftValue, out string rightValue, out string wholeEquation)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		leftValue = (rightValue = (wholeEquation = null));
		if (string.IsNullOrEmpty(sentence) || indexOfEqualSign == -1 || indexOfEqualSign >= sentence.Length || sentence[indexOfEqualSign] != '=')
		{
			ULS.SendTraceTag(373842u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StringHelper::ExtractEquation() - sentence='{0}'. indexOfEqualSign='{1}'. sentenceLength='{2}'. Throwing.", (sentence != null) ? sentence : "NULL", indexOfEqualSign.ToString(CultureInfo.InvariantCulture), (sentence != null) ? sentence.Length.ToString(CultureInfo.InvariantCulture) : "NULL");
			throw new InvalidArgumentException("statement", (string)null);
		}
		leftValue = ExtractPreviousWord(sentence, indexOfEqualSign, out var indexLeftMostPos);
		rightValue = ExtractNextWord(sentence, indexOfEqualSign, out var indexRightMostPos);
		wholeEquation = sentence.Substring(indexLeftMostPos, checked(indexRightMostPos - indexLeftMostPos + 1));
		if (string.IsNullOrEmpty(leftValue) || string.IsNullOrEmpty(rightValue))
		{
			ULS.SendTraceTag(373843u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StringHelper::ExtractEquation() - leftValue='{0}'. rightValue='{1}'. Throwing.", (leftValue != null) ? leftValue : "NULL", (rightValue != null) ? rightValue : "NULL");
			throw new InvalidArgumentException("statement", (string)null);
		}
	}

	public static string GetOuterMostParenthese(string sentence)
	{
		if (sentence == null)
		{
			ULS.SendTraceTag(373844u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StringHelper::GetOuterMostParanhtese() - sentence is null. Throwing.");
			throw new ArgumentNullException("sentence");
		}
		int num = sentence.IndexOf('(');
		if (num == -1)
		{
			return null;
		}
		checked
		{
			if (num == sentence.Length - 1)
			{
				ULS.SendTraceTag(373845u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StringHelper::GetOuterMostParanthese() - '(' is located at the end of string. Throwing.");
				throw new SQLParserSyntaxException(CMISResourcesHelper.GetResourceString("CmisStatementHasSyntaxError"));
			}
			int num2 = sentence.IndexOf(')');
			if (num2 < num)
			{
				ULS.SendTraceTag(373846u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StringHelper::GetOuterMostParanthese() - ')' is located befre ')'. Throwing.");
				throw new SQLParserSyntaxException(CMISResourcesHelper.GetResourceString("CmisStatementHasSyntaxError"));
			}
			num2 = 0;
			int num3 = 0;
			for (int i = num + 1; i < sentence.Length; i++)
			{
				if (sentence[i] == '(')
				{
					num3++;
				}
				else if (sentence[i] == ')')
				{
					if (num3 == 0)
					{
						num2 = i;
						break;
					}
					num3--;
				}
			}
			if (num2 == 0)
			{
				ULS.SendTraceTag(373847u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StringHelper::GetOuterMostParanthese() - indexRight=0. Throwing.");
				throw new SQLParserSyntaxException(CMISResourcesHelper.GetResourceString("CmisStatementHasSyntaxError"));
			}
			return sentence.Substring(num, num2 - num + 1);
		}
	}

	private static int GetUnescapedQuotationPosition(string sentence, int startIndex)
	{
		checked
		{
			while (true)
			{
				int num = sentence.IndexOf('"', startIndex);
				if (num == -1)
				{
					return -1;
				}
				if (!IsEscapedChar(sentence, num))
				{
					return num;
				}
				if (num == sentence.Length - 1)
				{
					break;
				}
				startIndex++;
			}
			return -1;
		}
	}

	private static bool IsEscapedChar(string sentence, int index)
	{
		if (string.IsNullOrEmpty(sentence) || index >= sentence.Length || index < 0)
		{
			ULS.SendTraceTag(373848u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisIsEscapedCharError"));
			return false;
		}
		if (index == 0)
		{
			return false;
		}
		if (sentence[checked(index - 1)] == '\\')
		{
			return true;
		}
		return false;
	}

	public static string ExtractQuotedString(string sentence, int startIndex)
	{
		if (string.IsNullOrEmpty(sentence) || startIndex >= sentence.Length || startIndex < 0)
		{
			ULS.SendTraceTag(373849u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StringHelper::ExtractQuotedString() - sentence='{0}'. startIndex='{1}'. sentenceLength='{2}'. Throwing.", (sentence != null) ? sentence : "NULL", startIndex.ToString(CultureInfo.InvariantCulture), (sentence != null) ? sentence.Length.ToString(CultureInfo.InvariantCulture) : "NULL");
			throw new SQLParserException(CMISResourcesHelper.GetResourceString("CmisArgumentIsNull"));
		}
		int unescapedQuotationPosition = GetUnescapedQuotationPosition(sentence, startIndex);
		checked
		{
			if (unescapedQuotationPosition == -1 || unescapedQuotationPosition == sentence.Length - 1)
			{
				return null;
			}
			int unescapedQuotationPosition2 = GetUnescapedQuotationPosition(sentence, unescapedQuotationPosition + 1);
			if (unescapedQuotationPosition2 == -1)
			{
				return null;
			}
			return sentence.Substring(unescapedQuotationPosition, unescapedQuotationPosition2 - unescapedQuotationPosition + 1);
		}
	}

	internal static string MakeBNFCompliant(string original)
	{
		if (original == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		char[] array = original.ToCharArray();
		foreach (char c in array)
		{
			switch (c)
			{
			case ' ':
				stringBuilder.Append("_x0020_");
				break;
			case ',':
				stringBuilder.Append("_x002C_");
				break;
			case '"':
				stringBuilder.Append("_x0022_");
				break;
			case '\'':
				stringBuilder.Append("_x0027_");
				break;
			case '\\':
				stringBuilder.Append("_x005C_");
				break;
			case '.':
				stringBuilder.Append("_x002E_");
				break;
			case '(':
				stringBuilder.Append("_x0028_");
				break;
			case ')':
				stringBuilder.Append("_x0029_");
				break;
			case '_':
				stringBuilder.Append("_x005F_");
				break;
			default:
				stringBuilder.Append(c);
				break;
			}
		}
		return stringBuilder.ToString();
	}
}
