using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Microsoft.Office.Server.Search.Query;

internal sealed class ReorderingRuleTransform
{
	private enum BoostType
	{
		top,
		bottom,
		custom
	}

	internal class XRankParam
	{
		internal int cb;

		internal int rb;

		internal int pb;

		internal int avgb;

		internal int stdb;

		internal int f;

		public XRankParam(int cb, int rb, int pb, int avgb, int stdb, int f)
		{
			this.cb = cb;
			this.rb = rb;
			this.pb = pb;
			this.avgb = avgb;
			this.stdb = stdb;
			this.f = f;
		}
	}

	internal const int LargeScore = 10000;

	private List<XRankParam> boostParams;

	internal ReorderingRuleTransform()
	{
		boostParams = new List<XRankParam>();
		boostParams.Add(new XRankParam(10000, 0, 0, 0, 0, 0));
		boostParams.Add(new XRankParam(10000, 0, 0, 0, 0, 0));
		boostParams.Add(new XRankParam(1, 0, 0, 0, 1, 0));
	}

	internal string GetXRank(ReorderingRule rr, CultureInfo culture)
	{
		if (culture == null)
		{
			culture = new CultureInfo(1033);
		}
		StringBuilder stringBuilder = new StringBuilder();
		XRankParam xRankParam = null;
		bool flag = false;
		bool flag2 = false;
		if (rr.Boost > rr.CustomRange)
		{
			xRankParam = boostParams[0];
			flag = true;
		}
		else if (rr.Boost < -rr.CustomRange)
		{
			xRankParam = boostParams[1];
			flag2 = true;
		}
		else
		{
			xRankParam = boostParams[2];
		}
		double num = (double)rr.Boost / (double)rr.CustomRange;
		double num2 = 0.0;
		num2 = (flag ? 5000.0 : ((!flag2) ? ((double)xRankParam.cb * num) : (-7500.0)));
		AddCoef(stringBuilder, "cb", num2, culture);
		double val = (double)xRankParam.rb * num;
		AddCoef(stringBuilder, "rb", val, culture);
		double val2 = (double)xRankParam.pb * num;
		AddCoef(stringBuilder, "pb", val2, culture);
		double val3 = (double)xRankParam.avgb * num;
		AddCoef(stringBuilder, "avgb", val3, culture);
		double val4 = (double)xRankParam.stdb * num;
		AddCoef(stringBuilder, "stdb", val4, culture);
		double val5 = (double)xRankParam.f * num;
		AddCoef(stringBuilder, "f", val5, culture);
		string result = string.Empty;
		string text = stringBuilder.ToString();
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(rr.MatchValue))
		{
			switch (rr.MatchType)
			{
			case ReorderingRuleMatchType.ResultContainsKeyword:
				result = string.Format(CultureInfo.InvariantCulture, "XRANK({0}) \"{1}\"", new object[2] { text, rr.MatchValue });
				break;
			case ReorderingRuleMatchType.TitleContainsKeyword:
				result = string.Format(CultureInfo.InvariantCulture, "XRANK({0}) Title:\"{1}\"", new object[2] { text, rr.MatchValue });
				break;
			case ReorderingRuleMatchType.TitleMatchesKeyword:
				result = string.Format(CultureInfo.InvariantCulture, "XRANK({0}) Title=\"{1}\"", new object[2] { text, rr.MatchValue });
				break;
			case ReorderingRuleMatchType.UrlStartsWith:
				result = string.Format(CultureInfo.InvariantCulture, "XRANK({0}) Path:\"{1}\"", new object[2] { text, rr.MatchValue });
				break;
			case ReorderingRuleMatchType.UrlExactlyMatches:
				result = string.Format(CultureInfo.InvariantCulture, "XRANK({0}) Path=\"{1}\"", new object[2] { text, rr.MatchValue });
				break;
			case ReorderingRuleMatchType.ContentTypeIs:
				result = string.Format(CultureInfo.InvariantCulture, "XRANK({0}) ContentTypeId={1}", new object[2] { text, rr.MatchValue });
				break;
			case ReorderingRuleMatchType.FileExtensionMatches:
				result = string.Format(CultureInfo.InvariantCulture, "XRANK({0}) FileExtension:{1}", new object[2] { text, rr.MatchValue });
				break;
			case ReorderingRuleMatchType.ResultHasTag:
				result = string.Format(CultureInfo.InvariantCulture, "XRANK({0}) TagID:{1}", new object[2] { text, rr.MatchValue });
				break;
			case ReorderingRuleMatchType.ManualCondition:
				result = string.Format(CultureInfo.InvariantCulture, "XRANK({0}) {1}", new object[2] { text, rr.MatchValue });
				break;
			}
		}
		return result;
	}

	private static void AddCoef(StringBuilder bld, string Name, double val, CultureInfo culture)
	{
		if (val != 0.0)
		{
			if (bld.Length > 0)
			{
				bld.Append(" ");
			}
			bld.AppendFormat(culture, "{0}={1:f2}", new object[2] { Name, val });
		}
	}
}
