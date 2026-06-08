using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class TitleExtractor
{
	private static readonly Regex SingleCharTokens = new Regex("^(\\p{IsLatin-1Supplement}|\\p{IsBasicLatin}|\\p{Sm}|\\p{Cf}|\\p{Cc})$");

	private CultureInfo cu;

	private static object l = new object();

	private static Dictionary<int, TitleExtractor> dict = new Dictionary<int, TitleExtractor>();

	private static void CalculateUnits(TextContent textContent, List<COfficeUnit> arrayOfficeTitleUnit)
	{
		List<TextMetadata> metadataArray = textContent.GetMetadataArray(EMetadataType.ELine);
		textContent.GetMetadataArray(EMetadataType.EParagraph);
		for (int i = 0; i < metadataArray.Count; i++)
		{
			MetaLine metaLine = metadataArray[i] as MetaLine;
			int offset = metaLine.Offset;
			int length = metaLine.Length;
			string text = textContent.GetText(offset, length);
			if (textContent.GetMetadata(offset, length, EMetadataType.EFontSize).Count() == 0)
			{
				continue;
			}
			List<int> list = new List<int>();
			list.Add(offset);
			for (int j = 1; j < text.Length; j++)
			{
				if ((text[j] == '\t' || text[j] == '\r' || text[j] == '\f' || text[j] == '\v') && (text[j] != '\r' || (j != text.Length - 1 && text[j + 1] != '\n')))
				{
					list.Add(offset + j);
				}
			}
			list.Add(offset + length);
			for (int k = 1; k < list.Count; k++)
			{
				int offset2 = list[k - 1];
				int length2 = list[k] - list[k - 1];
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				bool flag = false;
				bool flag2 = false;
				foreach (TextMetadata metadatum in textContent.GetMetadata(offset2, length2, EMetadataType.EWord))
				{
					num += metadatum.Length;
					num2++;
					int offset3 = metadatum.Offset;
					int length3 = metadatum.Length;
					foreach (TextMetadata metadatum2 in textContent.GetMetadata(offset3, length3, EMetadataType.EFontSize))
					{
						FontSize fontSize = metadatum2 as FontSize;
						if (fontSize.Size > num3)
						{
							num3 = fontSize.Size;
						}
					}
					foreach (TextMetadata metadatum3 in textContent.GetMetadata(offset3, length3, EMetadataType.EFontStyle))
					{
						FontStyle fontStyle = metadatum3 as FontStyle;
						if (fontStyle.Style == EFontStyles.EStyleBold)
						{
							flag = true;
						}
					}
					foreach (TextMetadata metadatum4 in textContent.GetMetadata(offset3, length3, EMetadataType.ETextAlignment))
					{
						TextAlignment textAlignment = metadatum4 as TextAlignment;
						if (textAlignment.Alignment == ETextAlignment.EAlignmentCenter)
						{
							flag2 = true;
						}
					}
				}
				COfficeUnit cOfficeUnit = new COfficeUnit();
				cOfficeUnit.Offset = offset2;
				cOfficeUnit.Length = length2;
				cOfficeUnit.ParagraphNumber = 1;
				cOfficeUnit.CharacterCount = num;
				cOfficeUnit.WordCount = num2;
				cOfficeUnit.AbsoluteLineNum = i;
				if (!UnwantedCOfficeUnit(cOfficeUnit, text))
				{
					cOfficeUnit.FontSize = num3;
					cOfficeUnit.FontStyle = (flag ? EFontStyles.EStyleBold : EFontStyles.None);
					cOfficeUnit.TextAlignment = (flag2 ? ETextAlignment.EAlignmentCenter : ETextAlignment.EAlignmentNone);
					cOfficeUnit.Index = arrayOfficeTitleUnit.Count;
					arrayOfficeTitleUnit.Add(cOfficeUnit);
				}
			}
		}
	}

	private static bool UnwantedCOfficeUnit(COfficeUnit officeUnit, string textContent)
	{
		if (officeUnit.CharacterCount <= 1 && SingleCharTokens.IsMatch(textContent.Trim()))
		{
			return true;
		}
		return false;
	}

	internal TitleExtractor(CultureInfo c)
	{
		cu = c;
	}

	private static void CheckUnitCount(TextContent textContent, List<COfficeUnit> arrayOfficeTitleUnit, ref int UnitCount, ref int NoEmptyUnitCount)
	{
		UnitCount = 0;
		NoEmptyUnitCount = 0;
		int num = 0;
		for (int i = 0; i < arrayOfficeTitleUnit.Count(); i++)
		{
			COfficeUnit cOfficeUnit = arrayOfficeTitleUnit[i];
			string text = textContent.GetText(cOfficeUnit.Offset, cOfficeUnit.Length);
			num += text.Length;
			if (num > 1600 || text.Length > 400)
			{
				break;
			}
			if (NoEmptyUnitCount >= 20)
			{
				COfficeUnit cOfficeUnit2 = arrayOfficeTitleUnit[i - 1];
				int absoluteLineNum = cOfficeUnit2.AbsoluteLineNum;
				int absoluteLineNum2 = cOfficeUnit.AbsoluteLineNum;
				if (absoluteLineNum != absoluteLineNum2)
				{
					break;
				}
			}
			text = text.Trim();
			if (text.Length != 0)
			{
				NoEmptyUnitCount++;
			}
			UnitCount++;
		}
	}

	private static int GenAbsFontSizeFeatureHelper(int fontSize)
	{
		if (fontSize <= 7)
		{
			return 0;
		}
		if (fontSize <= 10)
		{
			return 1;
		}
		if (fontSize <= 12)
		{
			return 2;
		}
		if (fontSize <= 14)
		{
			return 3;
		}
		if (fontSize <= 16)
		{
			return 4;
		}
		if (fontSize <= 20)
		{
			return 5;
		}
		if (fontSize <= 28)
		{
			return 6;
		}
		if (fontSize <= 36)
		{
			return 7;
		}
		if (fontSize <= 48)
		{
			return 8;
		}
		return 9;
	}

	private static void GenAbsFontSizeFeature(List<bool> features, int FontSize, int StartID)
	{
		int index = StartID + GenAbsFontSizeFeatureHelper(FontSize);
		features[index] = true;
	}

	private static void GenRelFontSizeFeature(List<bool> features, int FontSize, List<int> fontSizeArray, int StartID)
	{
		int num = fontSizeArray.BinarySearch(FontSize);
		num = fontSizeArray.Count - 1 - num;
		if (num > 4)
		{
			num = 4;
		}
		int index = StartID + num;
		features[index] = true;
	}

	private static int GenWordNumberFeatureHelper(int WordNum)
	{
		if (WordNum <= 2)
		{
			return 0;
		}
		if (WordNum <= 6)
		{
			return 1;
		}
		if (WordNum <= 9)
		{
			return 2;
		}
		if (WordNum <= 15)
		{
			return 3;
		}
		return 4;
	}

	private static void GenWordNumberFeature(List<bool> features, int WordNum, int StartID)
	{
		int index = StartID + GenWordNumberFeatureHelper(WordNum);
		features[index] = true;
	}

	private static void GetRawFeature(List<bool> features, out int FontSize, out int WordNum)
	{
		FontSize = 0;
		for (int i = 36; i <= 40; i++)
		{
			if (features[i])
			{
				FontSize = i - 36;
			}
		}
		WordNum = 0;
		for (int j = 51; j <= 55; j++)
		{
			if (features[j])
			{
				WordNum = j - 51;
			}
		}
	}

	private static void GenCompareFeature(List<bool> features, TitleUnitData current, TitleUnitData prev, int StartID)
	{
		int num = 0;
		GetRawFeature(current.NewFeature, out var FontSize, out var WordNum);
		GetRawFeature(prev.NewFeature, out var FontSize2, out var WordNum2);
		int num2 = FontSize - FontSize2;
		num = ((num2 < -2) ? 1 : ((num2 < 0) ? 2 : ((num2 < 1) ? 3 : ((num2 >= 3) ? 5 : 4))));
		features[StartID + num] = true;
		int num3 = WordNum - WordNum2;
		num = ((num3 < -2) ? 6 : ((num3 < 0) ? 7 : ((num3 < 1) ? 8 : ((num3 >= 3) ? 10 : 9))));
		features[StartID + num] = true;
		num = (prev.Bold ? ((!current.Bold) ? 12 : 11) : ((!current.Bold) ? 14 : 13));
		features[StartID + num] = true;
		num = (prev.Center ? ((!current.Center) ? 16 : 15) : ((!current.Center) ? 18 : 17));
		features[StartID + num] = true;
		if (current.ParagraphID == prev.ParagraphID)
		{
			features[StartID + 19] = true;
		}
		else
		{
			features[StartID + 19] = false;
		}
	}

	private void GlobalFeatures(List<TitleUnitData> units)
	{
		InitFeatures(units);
		CleanEmptyUnits(units);
		if (units.Count() != 0)
		{
			GetUnitTypeFeature(units);
			GetUnitNumberFeature(units);
			GetAppearOrderFeature(units);
			GetBoldAndAlignmentFeature(units);
			GetParallelUnitsFeature(units);
			GetAbsFontSizeFeature(units);
			GetRealFontSizeFeatuer(units);
			GetColorFeature(units);
			GetEndWithMarkFeature(units);
			GetCompareFeature(units);
		}
	}

	private static void InitFeatures(List<TitleUnitData> units)
	{
		int num = 1;
		for (int i = 0; i < units.Count(); i++)
		{
			if (units[i].UnitID > 0)
			{
				if (i + 1 < units.Count() && units[i + 1].UnitID == 0)
				{
					units[i].NewFeature[num] = true;
				}
				if (i > 1 && units[i - 1].UnitID == 0)
				{
					units[i].NewFeature[num + 1] = true;
				}
			}
		}
	}

	private static void CleanEmptyUnits(List<TitleUnitData> units)
	{
		int num = 0;
		while (num < units.Count())
		{
			if (units[num].UnitID >= 0)
			{
				units[num].UnitID = num;
				num++;
			}
			else
			{
				units.RemoveAt(num);
			}
		}
	}

	private static void GetAbsFontSizeFeature(List<TitleUnitData> units)
	{
		int startID = 26;
		for (int i = 0; i < units.Count(); i++)
		{
			GenAbsFontSizeFeature(units[i].NewFeature, units[i].FontSize, startID);
		}
	}

	private static void GetCompareFeature(List<TitleUnitData> units)
	{
		int num = 56;
		int num2 = 5;
		int num3 = 5;
		int num4 = 5;
		int num5 = 19;
		for (int i = 1; i <= num3; i++)
		{
			int startID = num - 1 + num5 * (i - 1);
			for (int j = i; j < units.Count(); j++)
			{
				GenCompareFeature(units[j].NewFeature, units[j], units[j - i], startID);
			}
		}
		for (int k = 1; k <= num4; k++)
		{
			int startID2 = num - 1 + num5 * (k - 1 + num2);
			for (int l = 0; l + k < units.Count(); l++)
			{
				GenCompareFeature(units[l].NewFeature, units[l], units[l + k], startID2);
			}
		}
		num += 19 * (num2 + num2);
		num3 = 5;
		num4 = 5;
		num5 = num - 1;
		for (int m = 1; m <= num3; m++)
		{
			int num6 = num5 * m;
			for (int n = m; n < units.Count(); n++)
			{
				for (int num7 = 1; num7 <= num5; num7++)
				{
					units[n].NewFeature[num6 + num7] = units[n - m].NewFeature[num7];
				}
			}
		}
		for (int num8 = 1; num8 <= num4; num8++)
		{
			int num9 = num5 * (num8 + num2);
			for (int num10 = 0; num10 + num8 < units.Count(); num10++)
			{
				for (int num11 = 1; num11 <= num5; num11++)
				{
					units[num10].NewFeature[num9 + num11] = units[num10 + num8].NewFeature[num11];
				}
			}
		}
	}

	private void GetEndWithMarkFeature(List<TitleUnitData> units)
	{
		for (int i = 0; i < units.Count(); i++)
		{
			cu.TextInfo.ToUpper(units[i].unitText);
			int index = 44;
			units[i].NewFeature[index] = units[i].EndWithMark;
			index = 45;
			units[i].NewFeature[index] = units[i].PosWordsFeatureA;
			units[i].NewFeature[index + 1] = units[i].PosWordsFeatureB;
			units[i].NewFeature[index + 2] = units[i].PosWordsFeatureC;
			index = 48;
			units[i].NewFeature[index] = units[i].NegWordsFeatureA;
			units[i].NewFeature[index + 1] = units[i].NegWordsFeatureB;
			units[i].NewFeature[index + 2] = units[i].NegWordsFeatureC;
			index = 51;
			GenWordNumberFeature(units[i].NewFeature, units[i].WordNum, index);
		}
	}

	private static void GetColorFeature(List<TitleUnitData> units)
	{
		int num = 41;
		for (int i = 0; i < units.Count(); i++)
		{
			units[i].NewFeature[num] = false;
			units[i].NewFeature[num + 1] = false;
			units[i].NewFeature[num + 2] = false;
		}
	}

	private static void GetRealFontSizeFeatuer(List<TitleUnitData> units)
	{
		int startID = 36;
		SortedSet<int> sortedSet = new SortedSet<int>();
		for (int i = 0; i < units.Count(); i++)
		{
			int fontSize = units[i].FontSize;
			if (!sortedSet.Contains(fontSize))
			{
				sortedSet.Add(fontSize);
			}
		}
		List<int> fontSizeArray = sortedSet.ToList();
		for (int j = 0; j < units.Count(); j++)
		{
			GenRelFontSizeFeature(units[j].NewFeature, units[j].FontSize, fontSizeArray, startID);
		}
	}

	private static void GetParallelUnitsFeature(List<TitleUnitData> units)
	{
		int index = 25;
		int num = 0;
		bool flag = false;
		for (int i = 0; i < units.Count(); i++)
		{
			if (units[i].FontSize >= num)
			{
				num = units[i].FontSize;
				flag = units[i].Center;
			}
		}
		int num2 = 0;
		bool flag2 = true;
		bool flag3 = true;
		for (int j = 0; j < units.Count(); j++)
		{
			flag3 = flag2;
			flag2 = ((units[j].FontSize == num && units[j].Center == flag) ? true : false);
			if (j > 0 && flag2 != flag3)
			{
				num2++;
			}
		}
		if (num2 <= 2)
		{
			return;
		}
		for (int k = 0; k < units.Count(); k++)
		{
			if (units[k].FontSize == num && units[k].Center == flag)
			{
				units[k].NewFeature[index] = true;
			}
		}
	}

	private static void GetBoldAndAlignmentFeature(List<TitleUnitData> units)
	{
		for (int i = 0; i < units.Count(); i++)
		{
			int index = 23;
			if (units[i].Bold)
			{
				units[i].NewFeature[index] = true;
			}
			index = 24;
			if (units[i].Center)
			{
				units[i].NewFeature[index] = true;
			}
		}
	}

	private static void GetAppearOrderFeature(List<TitleUnitData> units)
	{
		int num = 11;
		for (int i = 0; i < units.Count(); i++)
		{
			int num2 = i + 1;
			int num3 = 0;
			num3 = ((num2 > 5) ? ((num2 > 5 && num2 <= 10) ? 1 : ((num2 <= 10 || num2 > 20) ? 3 : 2)) : 0);
			units[i].NewFeature[num + num3 + 4] = true;
		}
	}

	private static void GetUnitTypeFeature(List<TitleUnitData> units)
	{
		int num = 3;
		for (int i = 0; i < units.Count(); i++)
		{
			units[i].NewFeature[num] = false;
			units[i].NewFeature[num + 1] = true;
			units[i].NewFeature[num + 2] = false;
		}
	}

	private static void GetUnitNumberFeature(List<TitleUnitData> units)
	{
		int num = units.Count();
		int num2 = 0;
		num2 = ((num > 1) ? ((num > 1 && num <= 3) ? 1 : ((num > 3 && num <= 8) ? 2 : ((num <= 8 || num > 18) ? 4 : 3))) : 0);
		int num3 = 6;
		for (int i = 0; i < units.Count(); i++)
		{
			units[i].NewFeature[num3 + num2] = true;
		}
	}

	private static void DumpResult(StreamWriter dump, string text, List<COfficeUnit> ounits, List<TitleUnitData> units)
	{
		XElement xElement = new XElement("TitleClassifier");
		XElement xElement2 = new XElement("Units");
		xElement2.Add(new XElement("fSorted", "false"));
		xElement2.Add(new XElement("Count", ounits.Count));
		for (int i = 0; i < ounits.Count; i++)
		{
			xElement2.Add(ounits[i].GetUnitXml(text, i));
		}
		xElement.Add(xElement2);
		foreach (TitleUnitData unit in units)
		{
			xElement.Add(unit.getPUnitXml());
		}
		XElement xElement3 = new XElement("docUnitDataVector");
		foreach (TitleUnitData unit2 in units)
		{
			xElement3.Add(unit2.getFeatureXml());
		}
		xElement.Add(xElement3);
		xElement.Save(dump);
	}

	private string Classify(TextContent textContent, FormatType doctype, StreamWriter dump)
	{
		List<COfficeUnit> list = new List<COfficeUnit>();
		CalculateUnits(textContent, list);
		int UnitCount = 0;
		int NoEmptyUnitCount = 0;
		CheckUnitCount(textContent, list, ref UnitCount, ref NoEmptyUnitCount);
		if (NoEmptyUnitCount == 0)
		{
			return string.Empty;
		}
		List<TitleUnitData> list2 = new List<TitleUnitData>();
		GenerateUnits(textContent, list, UnitCount, list2);
		GlobalFeatures(list2);
		if (list2.Count() == 0)
		{
			return string.Empty;
		}
		UnitCount = list2.Count();
		List<double> values = new List<double>();
		List<bool> marks = new List<bool>();
		GenerateWeights(doctype, UnitCount, list2, values, marks);
		List<double> sums = new List<double>(UnitCount);
		List<int> lens = new List<int>(UnitCount);
		List<int> startPos = new List<int>(UnitCount);
		List<int> endPos = new List<int>(UnitCount);
		int lastIndex = GeneratePositions(UnitCount, list2, values, marks, sums, lens, startPos, endPos);
		GenerateMaxPosition(list2, values, sums, lens, startPos, endPos, lastIndex, out var MaxStartPos, out var MaxEndPos);
		string text = string.Empty;
		if (MaxStartPos != -1)
		{
			text = GenerateTitle(list2, MaxStartPos, MaxEndPos, text);
		}
		if (dump != null)
		{
			DumpResult(dump, textContent.GetText(), list, list2);
		}
		return text;
	}

	private static string GenerateTitle(List<TitleUnitData> docUnitDataVector, int MaxStartPos, int MaxEndPos, string classifiedString)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(docUnitDataVector[MaxStartPos].unitText);
		for (int i = MaxStartPos + 1; i <= MaxEndPos; i++)
		{
			stringBuilder.Append(" ");
			stringBuilder.Append(docUnitDataVector[i].unitText);
		}
		if (stringBuilder.Length > 0)
		{
			classifiedString = stringBuilder.ToString();
		}
		return classifiedString;
	}

	private static void GenerateMaxPosition(List<TitleUnitData> docUnitDataVector, List<double> Values, List<double> Sums, List<int> Lens, List<int> StartPos, List<int> EndPos, int lastIndex, out int MaxStartPos, out int MaxEndPos)
	{
		for (int i = 0; i < lastIndex; i++)
		{
			while (Lens[i] > 128)
			{
				if (StartPos[i] == EndPos[i])
				{
					Lens[i] = -1;
					Sums[i] = -1.0;
					break;
				}
				int index;
				if (Values[StartPos[i]] > Values[EndPos[i]])
				{
					index = EndPos[i];
					EndPos[i]--;
				}
				else
				{
					index = StartPos[i];
					StartPos[i]++;
				}
				Lens[i] -= docUnitDataVector[index].unitText.Length;
				Sums[i] -= Values[index];
			}
		}
		MaxStartPos = -1;
		MaxEndPos = -1;
		double num = 0.0;
		for (int j = 0; j < lastIndex; j++)
		{
			if (Sums[j] > num)
			{
				MaxStartPos = StartPos[j];
				MaxEndPos = EndPos[j];
				num = Sums[j];
			}
		}
	}

	private static int GeneratePositions(int UnitCount, List<TitleUnitData> docUnitDataVector, List<double> Values, List<bool> Marks, List<double> Sums, List<int> Lens, List<int> StartPos, List<int> EndPos)
	{
		for (int i = 0; i < UnitCount; i++)
		{
			Sums.Add(0.0);
			Lens.Add(0);
			StartPos.Add(0);
			EndPos.Add(0);
		}
		bool flag = false;
		int num = 0;
		for (int j = 0; j < UnitCount; j++)
		{
			if (Marks[j])
			{
				if (!flag)
				{
					flag = true;
					Sums[num] = Values[j];
					StartPos[num] = j;
					EndPos[num] = j;
					Lens[num] = docUnitDataVector[j].unitText.Length;
				}
				else
				{
					Sums[num] += Values[j];
					EndPos[num] = j;
					Lens[num] += docUnitDataVector[j].unitText.Length;
				}
			}
			else if (flag)
			{
				flag = false;
				num++;
			}
		}
		if (flag)
		{
			flag = false;
			num++;
		}
		return num;
	}

	private static void GenerateWeights(FormatType doctype, int UnitCount, List<TitleUnitData> docUnitDataVector, List<double> Values, List<bool> Marks)
	{
		double num;
		double[] array;
		switch (doctype)
		{
		case FormatType.Word:
			num = TitleModel.docTitleUnitThreshold;
			array = TitleModel.docTitlePerceptronWeights;
			break;
		case FormatType.WordX:
			num = TitleModel.docxTitleUnitThreshold;
			array = TitleModel.docxTitlePerceptronWeights;
			break;
		case FormatType.PowerPoint:
			num = TitleModel.pptTitleUnitThreshold;
			array = TitleModel.pptTitlePerceptronWeights;
			break;
		default:
			num = TitleModel.pptxTitleUnitThreshold;
			array = TitleModel.pptxTitlePerceptronWeights;
			break;
		}
		for (int i = 0; i < UnitCount; i++)
		{
			double num2 = num;
			for (int j = 0; j < docUnitDataVector[i].NewFeature.Count; j++)
			{
				if (docUnitDataVector[i].NewFeature[j])
				{
					num2 += array[j];
				}
			}
			Values.Add(num2);
			Marks.Add(num2 > 0.0);
		}
		for (int k = 1; k < UnitCount - 1; k++)
		{
			if (!Marks[k] && Marks[k - 1] && Marks[k + 1])
			{
				Marks[k] = true;
				Values[k] = 0.0;
			}
		}
	}

	private void GenerateUnits(TextContent textContent, List<COfficeUnit> arrayOfficeTitleUnit, int UnitCount, List<TitleUnitData> docUnitDataVector)
	{
		for (int i = 0; i < UnitCount; i++)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			bool flag7 = false;
			COfficeUnit cOfficeUnit = arrayOfficeTitleUnit[i];
			string text = textContent.GetText(cOfficeUnit.Offset, cOfficeUnit.Length);
			text = text.TrimEnd();
			int num = text.Length;
			text = text.TrimStart();
			int num2 = num - text.Length;
			int num3 = cOfficeUnit.Offset + num2;
			if (text.Length == 0)
			{
				TitleUnitData item = MakeEmptyUnit(text, i);
				docUnitDataVector.Add(item);
				continue;
			}
			string text2 = cu.TextInfo.ToUpper(text);
			for (int num4 = i - 1; num4 >= 0; num4--)
			{
				if (arrayOfficeTitleUnit[num4].CharacterCount > 0)
				{
					_ = arrayOfficeTitleUnit[num4];
					break;
				}
			}
			int fontSize = cOfficeUnit.FontSize;
			int wordCount = cOfficeUnit.WordCount;
			EFontStyles fontStyle = cOfficeUnit.FontStyle;
			ETextAlignment textAlignment = cOfficeUnit.TextAlignment;
			List<Tuple<int, int>> list = new List<Tuple<int, int>>();
			foreach (TextMetadata metadatum in textContent.GetMetadata(num3, text2.Length, EMetadataType.EWord))
			{
				int num5 = metadatum.Offset - num3;
				int length = metadatum.Length;
				if (num5 < 0)
				{
					num += num5;
					num5 = 0;
				}
				list.Add(new Tuple<int, int>(num5, length));
			}
			CLanguageBasedFeatures languageBasedFeatures = CLanguageBasedFeatures.GetLanguageBasedFeatures(cu);
			flag2 = languageBasedFeatures.MatchBegin(ELanguageBasedDataType.ePostiveWordsLevelA, text2);
			flag3 = languageBasedFeatures.MatchBegin(ELanguageBasedDataType.ePostiveWordsLevelB, text2);
			flag4 = languageBasedFeatures.MatchAnyWhere(ELanguageBasedDataType.ePostiveWordsLevelC, text2, list);
			flag5 = languageBasedFeatures.MatchExact(ELanguageBasedDataType.eNegativeWordsLevelA, text2);
			flag6 = languageBasedFeatures.MatchBegin(ELanguageBasedDataType.eNegativeWordsLevelB, text2);
			flag7 = languageBasedFeatures.MatchAnyWhere(ELanguageBasedDataType.eNegativeWordsLevelC, text2, list);
			flag = languageBasedFeatures.MatchEnd(ELanguageBasedDataType.eEndMarks, text2);
			TitleUnitData item2 = new TitleUnitData();
			docUnitDataVector.Add(item2);
			docUnitDataVector[i].unitText = text;
			docUnitDataVector[i].UnitID = i;
			docUnitDataVector[i].BaseID = i;
			docUnitDataVector[i].FontSize = fontSize;
			docUnitDataVector[i].WordNum = wordCount;
			docUnitDataVector[i].Center = textAlignment == ETextAlignment.EAlignmentCenter;
			docUnitDataVector[i].ParagraphID = cOfficeUnit.ParagraphNumber;
			docUnitDataVector[i].Bold = fontStyle == EFontStyles.EStyleBold;
			docUnitDataVector[i].EndWithMark = flag;
			docUnitDataVector[i].PosWordsFeatureA = flag2;
			docUnitDataVector[i].NegWordsFeatureA = flag5;
			docUnitDataVector[i].PosWordsFeatureB = flag3;
			docUnitDataVector[i].NegWordsFeatureB = flag6;
			docUnitDataVector[i].PosWordsFeatureC = flag4;
			docUnitDataVector[i].NegWordsFeatureC = flag7;
		}
	}

	private static TitleUnitData MakeEmptyUnit(string unitText, int index)
	{
		TitleUnitData titleUnitData = new TitleUnitData();
		titleUnitData.unitText = unitText;
		titleUnitData.UnitID = -1;
		titleUnitData.BaseID = index;
		titleUnitData.FontSize = 0;
		titleUnitData.WordNum = 0;
		titleUnitData.Center = false;
		titleUnitData.ParagraphID = 0;
		titleUnitData.Bold = false;
		titleUnitData.EndWithMark = false;
		titleUnitData.PosWordsFeatureA = false;
		titleUnitData.NegWordsFeatureA = false;
		titleUnitData.PosWordsFeatureB = false;
		titleUnitData.NegWordsFeatureB = false;
		titleUnitData.PosWordsFeatureC = false;
		titleUnitData.NegWordsFeatureC = false;
		return titleUnitData;
	}

	private static TitleExtractor getExtractor(int lcid)
	{
		lock (l)
		{
			CultureInfo c = new CultureInfo(lcid);
			if (!dict.ContainsKey(lcid))
			{
				dict.Add(lcid, new TitleExtractor(c));
			}
			return dict[lcid];
		}
	}

	public static string Classify(TextContent textContent, int lcid, FormatType documentType, StreamWriter dump)
	{
		TitleExtractor extractor = getExtractor(lcid);
		return extractor.Classify(textContent, documentType, dump);
	}
}
