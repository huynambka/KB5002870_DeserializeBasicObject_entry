using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml.Linq;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class DateExtractor
{
	private DataTokenizer m_Tokenizer;

	private List<DateExtractorRule> m_Rules;

	private DateResultFilter m_AbsDistFilter;

	private DateResultFilter m_BlankDistFilter;

	private DateResultFilter m_RelativeDistFilter;

	private DateResultFilter m_SpecialCharFilter;

	private DateResultFilter m_TodayFilter;

	private DateResultFilter m_IncludeFilter;

	private ResultFeatureExtractor m_MiscFeature;

	private ResultFeatureExtractor m_YearFeature;

	private static object l = new object();

	private static Dictionary<int, DateExtractor> dict = new Dictionary<int, DateExtractor>();

	private static int ValueToIndex(List<double> values, double v)
	{
		for (int i = 0; i < values.Count; i++)
		{
			if (v < values[i])
			{
				return i;
			}
		}
		return values.Count;
	}

	private static int FindFeature(List<DateExtractorFeature> f, int id)
	{
		DateExtractorFeature item = new DateExtractorFeature(id, 0);
		int num = f.BinarySearch(item);
		if (num < 0)
		{
			return 0;
		}
		return f[num].value;
	}

	private static List<int> NormalizeFeature(List<DateExtractorFeature> features)
	{
		features.Sort();
		List<int> list = new List<int>();
		for (int i = 0; i < FeatureItem.items.Length; i++)
		{
			int featureid = FeatureItem.items[i].Featureid;
			int num = FindFeature(features, featureid);
			int index = ValueToIndex(FeatureItem.items[i].values, num);
			int item = FeatureItem.items[i].Normalizedid[index];
			list.Add(item);
		}
		return list;
	}

	internal void Tokenize(DateParserTmpResult result, string text)
	{
		m_Tokenizer.Tokenize(result, text);
	}

	internal void GetAllResult(DateParserTmpResult result, string text)
	{
		DateExtractorRuleMatchInfo info = new DateExtractorRuleMatchInfo();
		for (int i = 0; i < result.tokens.Count; i++)
		{
			for (int j = 0; j < m_Rules.Count; j++)
			{
				int num = m_Rules[j].Match(text, result.tokens, i, result.tokens.Count, ref info);
				if (num > 0)
				{
					if (!m_AbsDistFilter.Check(info, text) && !m_BlankDistFilter.Check(info, text) && !m_RelativeDistFilter.Check(info, text) && !m_SpecialCharFilter.Check(info, text) && !m_TodayFilter.Check(info, text))
					{
						result.infos.Add(info);
					}
					info = new DateExtractorRuleMatchInfo();
				}
			}
		}
		result.infos = m_IncludeFilter.FilterResult(result.infos, result.tokens, text);
	}

	internal void CalcFeatures(DateParserTmpResult result, string text, List<int> linepos)
	{
		int i = 0;
		for (int j = 0; j < result.tokens.Count; j++)
		{
			for (int offset = result.tokens[j].offset; offset >= linepos[i]; i++)
			{
			}
			result.tokens[j].linenumber = i - 1;
		}
		m_MiscFeature.CalcFeatures(result.infos, result.tokens, text, linepos);
		m_YearFeature.CalcFeatures(result.infos, result.tokens, text, linepos);
	}

	internal static void NormalizeFeatures(DateParserTmpResult result)
	{
		foreach (DateExtractorRuleMatchInfo info in result.infos)
		{
			info.NormalFeatures = NormalizeFeature(info.Features);
		}
	}

	private static void CalcLineModel(DateParserTmpResult result, double[] weights, double basev)
	{
		for (int i = 0; i < result.infos.Count; i++)
		{
			double num = basev;
			foreach (int normalFeature in result.infos[i].NormalFeatures)
			{
				if (normalFeature > 0 && normalFeature < weights.Length)
				{
					num += weights[normalFeature];
				}
			}
			result.infos[i].modelvalue = num;
		}
	}

	private static bool SelectResultByLineModel(DateParserTmpResult result, ref ExtractedDateResult d)
	{
		int num = -1;
		double num2 = 0.0;
		for (int i = 0; i < result.infos.Count; i++)
		{
			if (result.infos[i].modelvalue > num2)
			{
				num = i;
				num2 = result.infos[i].modelvalue;
			}
		}
		if (num == -1)
		{
			return false;
		}
		d = result.infos[num].result;
		return true;
	}

	private static void DumpFeature(StreamWriter dump, string origin, string text, DateParserTmpResult result, int count)
	{
		XElement xElement = new XElement("DateClassifier");
		xElement.Add(new XElement("LCID", 0));
		TextContent textContent = new TextContent();
		textContent.AddText(origin);
		XElement xml = textContent.GetXml("text");
		xElement.Add(new XElement("textContent", xml));
		for (int i = 0; i < result.infos.Count; i++)
		{
			DateExtractorRuleMatchInfo dateExtractorRuleMatchInfo = result.infos[i];
			XElement xElement2 = new XElement("ProcessingUnit");
			xElement2.SetAttributeValue("num", i);
			xElement2.Add(new XElement("UnitText", new XElement("Length", dateExtractorRuleMatchInfo.Length()), new XElement("Text", new XCData(TextContent.FilterString(text.Substring(dateExtractorRuleMatchInfo.Begin(), dateExtractorRuleMatchInfo.Length()))))));
			foreach (DateExtractorFeature feature in dateExtractorRuleMatchInfo.Features)
			{
				XElement xElement3 = new XElement("Feature", feature.value);
				xElement3.SetAttributeValue("num", feature.id);
				xElement2.Add(xElement3);
			}
			xElement.Add(xElement2);
		}
		for (int j = 0; j < result.infos.Count; j++)
		{
			DateExtractorRuleMatchInfo dateExtractorRuleMatchInfo2 = result.infos[j];
			XElement xElement4 = new XElement("NormalizedUnit");
			xElement4.SetAttributeValue("num", j);
			bool[] array = new bool[count];
			foreach (int normalFeature in dateExtractorRuleMatchInfo2.NormalFeatures)
			{
				array[normalFeature] = true;
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool[] array2 = array;
			foreach (bool flag in array2)
			{
				stringBuilder.Append(flag ? "1 " : "0 ");
			}
			xElement4.Add(new XElement("NormalizeFeatures", stringBuilder.ToString().TrimEnd()));
			XElement xElement5 = new XElement("NF");
			foreach (int normalFeature2 in dateExtractorRuleMatchInfo2.NormalFeatures)
			{
				xElement5.Add(new XElement("i", normalFeature2));
			}
			xElement4.Add(xElement5);
			xElement4.Add(new XElement("Year", dateExtractorRuleMatchInfo2.result.time.year));
			xElement4.Add(new XElement("Month", dateExtractorRuleMatchInfo2.result.time.month));
			xElement4.Add(new XElement("Day", dateExtractorRuleMatchInfo2.result.time.day));
			xElement.Add(xElement4);
		}
		xElement.Save(dump);
	}

	private bool ExtractedDate(string origin, string text, List<int> linepos, FormatType doctype, ref ExtractedDate date, StreamWriter dump)
	{
		bool result = false;
		DateParserTmpResult result2 = new DateParserTmpResult();
		Tokenize(result2, text);
		GetAllResult(result2, text);
		CalcFeatures(result2, text, linepos);
		NormalizeFeatures(result2);
		ExtractedDateResult d = default(ExtractedDateResult);
		double basev = 0.0;
		double[] array = null;
		switch (doctype)
		{
		case FormatType.Word:
		case FormatType.WordX:
			basev = -0.82401519;
			array = DateFeatureModel.ModelLow_Do;
			break;
		case FormatType.PowerPoint:
		case FormatType.PowerPointX:
			basev = -1.875455;
			array = DateFeatureModel.ModelLow_Pp;
			break;
		}
		CalcLineModel(result2, array, basev);
		if (SelectResultByLineModel(result2, ref d))
		{
			date = d.time;
			result = true;
		}
		if (dump != null)
		{
			DumpFeature(dump, origin, text, result2, array.Length);
		}
		return result;
	}

	internal DateExtractor(CultureInfo c)
	{
		m_Tokenizer = new DataTokenizer(c);
		m_Rules = new List<DateExtractorRule>();
		m_Rules.AddRange(DateExtractorRule.rules);
		m_AbsDistFilter = new AbsDistFilter(6);
		m_BlankDistFilter = new BlankDistFilter(2);
		m_RelativeDistFilter = new RelativeDistFilter(1, 2);
		m_SpecialCharFilter = new SpecialCharFilter("()[]{}");
		m_TodayFilter = new TodayFilter();
		m_IncludeFilter = new IncludeFilter();
		m_MiscFeature = new MiscFeatureExtractor();
		m_YearFeature = new YearFeatureExtractor();
	}

	private static DateExtractor getExtractor(int lcid)
	{
		lock (l)
		{
			CultureInfo c = new CultureInfo(lcid);
			if (!dict.ContainsKey(lcid))
			{
				dict.Add(lcid, new DateExtractor(c));
			}
			return dict[lcid];
		}
	}

	internal static DateTime? Classify(string origin, string[] text, int lcid, FormatType doctype, StreamWriter dump)
	{
		List<int> list = new List<int>();
		int item = 0;
		list.Add(item);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < text.Length; i++)
		{
			stringBuilder.AppendFormat("{0}\n", text[i]);
			list.Add(stringBuilder.Length);
		}
		DateExtractor extractor = getExtractor(lcid);
		ExtractedDate date = default(ExtractedDate);
		if (extractor.ExtractedDate(origin, stringBuilder.ToString(), list, doctype, ref date, dump))
		{
			return new DateTime(date.year, date.month, date.day);
		}
		return null;
	}

	public static DateTime? Classify(string input, int lcid, FormatType documentType, StreamWriter dump)
	{
		List<string> list = new List<string>();
		int num = 0;
		for (int i = 0; i < input.Length; i++)
		{
			if (input[i] == '\r' || input[i] == '\n')
			{
				list.Add(input.Substring(num, i + 1 - num));
				num = i + 1;
			}
		}
		if (num != input.Length)
		{
			list.Add(input.Substring(num));
		}
		return Classify(input, list.ToArray(), lcid, documentType, dump);
	}
}
