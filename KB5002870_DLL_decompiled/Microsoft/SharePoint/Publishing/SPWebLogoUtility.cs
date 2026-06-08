using System;
using System.Text;
using Microsoft.Ceres.NlpBase.WordBreaker;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing;

internal static class SPWebLogoUtility
{
	private static readonly string[] UnifiedColors = new string[10] { "#ee0410", "#da3b01", "#23874b", "#188387", "#0273eb", "#8151fd", "#d40ac7", "#e3068b", "#eb0e3e", "#757575" };

	private static readonly string DefaultAcronymString = string.Empty;

	private static readonly int CheckSurrogatePairsInGenerateAcronym = 53600;

	private static ULSCat GetULSCat()
	{
		return ULSCat.msoulscat_DLC_Reporting;
	}

	internal static string CalculateSiteLogoBackgroundColor(string text)
	{
		ulong num = 3074457345618258791uL;
		if (!string.IsNullOrEmpty(text))
		{
			for (int i = 0; i < text.Length; i = checked(i + 1))
			{
				num += text[i];
				num *= 3074457345618258799L;
			}
		}
		num %= checked((ulong)UnifiedColors.Length);
		return UnifiedColors[num];
	}

	internal static string CalculateSiteLogoBackgroundColor(SPWeb web)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)long.MaxValue);
		try
		{
			string text = (string)web.AllProperties["ThemePrimary"];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		Guid guid = ((!(web.Site.GroupId != Guid.Empty)) ? web.ID : web.Site.GroupId);
		string text2 = null;
		if (guid != Guid.Empty)
		{
			text2 = guid.ToString("D");
		}
		return CalculateSiteLogoBackgroundColor(text2);
	}

	internal static string GenerateAcronym(string text, int lcid)
	{
		using WordBreakerContext context = WordBreakerService.Instance.CreateWordBreakerContext();
		return GenerateAcronym(text, lcid, context);
	}

	internal static string GenerateAcronym(string text, int lcid, WordBreakerContext context)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		if (text.Length == 0)
		{
			return DefaultAcronymString;
		}
		string result = DefaultAcronymString;
		int num = (UseSingleCharacter(lcid) ? 1 : 2);
		PhraseToTokenTree val = new PhraseToTokenTree(context, (StemmerContext)null, lcid, text, false, StemmerType.Standard);
		StringBuilder capitalWords = new StringBuilder();
		StringBuilder mixedCaseWords = new StringBuilder();
		StringBuilder wordsAndSegments = new StringBuilder();
		int mixedCaseWordsCount = 0;
		int wordsAndSegmentsCount = 0;
		val.ForEachNode(true, (OnTokenNode)delegate(TokenTreeNode token)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Invalid comparison between Unknown and I4
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Invalid comparison between Unknown and I4
			if ((int)token.TokenType == 0 || (int)token.TokenType == 1)
			{
				if (char.IsUpper(text[token.SrcPos]))
				{
					capitalWords.Append(text[token.SrcPos]);
				}
				checked
				{
					if (!SPFarm.Local.ServerDebugFlags.Contains(CheckSurrogatePairsInGenerateAcronym))
					{
						if (char.IsSurrogatePair(text, token.SrcPos))
						{
							mixedCaseWords.Append(text.Substring(token.SrcPos, 2));
						}
						else
						{
							mixedCaseWords.Append(text[token.SrcPos]);
						}
						mixedCaseWordsCount++;
					}
					else
					{
						mixedCaseWords.Append(text[token.SrcPos]);
					}
				}
			}
			if ((int)token.TokenType == 0 || (int)token.TokenType == 3)
			{
				checked
				{
					if (!SPFarm.Local.ServerDebugFlags.Contains(CheckSurrogatePairsInGenerateAcronym))
					{
						if (char.IsSurrogatePair(text, token.SrcPos))
						{
							wordsAndSegments.Append(text.Substring(token.SrcPos, 2));
						}
						else
						{
							wordsAndSegments.Append(text[token.SrcPos]);
						}
						wordsAndSegmentsCount++;
					}
					else
					{
						wordsAndSegments.Append(text[token.SrcPos]);
					}
				}
			}
			return (TraversalContinuation)0;
		});
		if (capitalWords.Length >= num)
		{
			result = capitalWords.ToString(0, num);
		}
		else if (!SPFarm.Local.ServerDebugFlags.Contains(CheckSurrogatePairsInGenerateAcronym))
		{
			if (mixedCaseWordsCount >= num)
			{
				ULS.SendTraceTag(538985248u, GetULSCat(), ULSTraceLevel.Monitorable, "Creating acronym with surrogate-aware algorithm, mixed case");
				result = SurrogateAwareAcronym(mixedCaseWords.ToString(), num);
			}
			else if (wordsAndSegmentsCount >= 1)
			{
				ULS.SendTraceTag(538985187u, GetULSCat(), ULSTraceLevel.Monitorable, "Creating acronym with surrogate-aware algorithm; words and segments");
				result = ((wordsAndSegmentsCount >= num) ? SurrogateAwareAcronym(wordsAndSegments.ToString(), num) : wordsAndSegments.ToString());
			}
		}
		else if (mixedCaseWords.Length >= num)
		{
			ULS.SendTraceTag(538985249u, GetULSCat(), ULSTraceLevel.Monitorable, "Creating acronym with non-surrogate-friendly algorithm; mixed case");
			result = mixedCaseWords.ToString(0, num);
		}
		else if (wordsAndSegments.Length >= 1)
		{
			ULS.SendTraceTag(538985250u, GetULSCat(), ULSTraceLevel.Monitorable, "Creating acronym with non-surrogate-friendly algorithm; words and segments");
			result = ((wordsAndSegments.Length >= num) ? wordsAndSegments.ToString(0, num) : wordsAndSegments.ToString());
		}
		return result;
	}

	private static bool UseSingleCharacter(int lcid)
	{
		int num = lcid & 0x3FF;
		if (num == 4 || num == 17 || num == 18)
		{
			return true;
		}
		return false;
	}

	private static string SurrogateAwareAcronym(string acronymString, int desiredLength)
	{
		int num = 0;
		int num2 = 0;
		StringBuilder stringBuilder = new StringBuilder();
		checked
		{
			while (num < desiredLength && num2 < acronymString.Length)
			{
				if (num2 + 1 < acronymString.Length && char.IsSurrogatePair(acronymString, num2))
				{
					stringBuilder.Append(acronymString.Substring(num2, 2));
					num2++;
					num++;
				}
				else if (!char.IsHighSurrogate(acronymString, num2) && !char.IsLowSurrogate(acronymString, num2))
				{
					stringBuilder.Append(acronymString[num2]);
					num++;
				}
				num2++;
			}
			return stringBuilder.ToString();
		}
	}
}
