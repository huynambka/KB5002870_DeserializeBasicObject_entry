using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Microsoft.Ceres.ContentEngine.Services.AliasLookupTable;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

public class AuthorClassifier
{
	private static readonly Stopwatch clock = new Stopwatch();

	private CultureInfo cu;

	private static object l = new object();

	private static Dictionary<int, AuthorClassifier> dict = new Dictionary<int, AuthorClassifier>();

	internal AuthorClassifier(CultureInfo c)
	{
		cu = c;
	}

	private static void GetNameAndliasFeatureEx(Guid tenantId, string unitText, List<Tuple<int, int>> words, List<Tuple<string, int, int>> names, IAliasLookupService als)
	{
		clock.Restart();
		List<Tuple<string, int, int>> collection = als.FindAllNames(tenantId, unitText, words);
		clock.Stop();
		if (clock.ElapsedMilliseconds > 10000)
		{
			ULS.SendTraceTag(2389199u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "MetadataExtractor: Alias Lookup Service took {0} ms to report names.", new object[1] { clock.ElapsedMilliseconds });
		}
		names.AddRange(collection);
	}

	private static int CalculateTextFeature(string unitTextUpper, List<Tuple<int, int>> wordsStartPos, CFeatureEntry pWordsLevelA, CFeatureEntry pWordsLevelB, CFeatureEntry pWordsLevelC)
	{
		int result = -1;
		if (pWordsLevelA.MatchExact(unitTextUpper))
		{
			result = 3;
		}
		else if (pWordsLevelA.MatchBegin(unitTextUpper))
		{
			result = 0;
		}
		else if (pWordsLevelB.MatchExact(unitTextUpper))
		{
			result = 4;
		}
		else if (pWordsLevelB.MatchBegin(unitTextUpper))
		{
			result = 1;
		}
		else if (pWordsLevelC.MatchAnyWhere(unitTextUpper, wordsStartPos))
		{
			result = 2;
		}
		return result;
	}

	private int GetTextPosFeature(string unitTextUpper, List<Tuple<int, int>> wordsStartPos)
	{
		CLanguageBasedFeatures languageBasedFeatures = CLanguageBasedFeatures.GetLanguageBasedFeatures(cu);
		CFeatureEntry pWordsLevelA = languageBasedFeatures[ELanguageBasedDataType.ePostiveAuthorWordsLevelA];
		CFeatureEntry pWordsLevelB = languageBasedFeatures[ELanguageBasedDataType.ePostiveAuthorWordsLevelB];
		CFeatureEntry pWordsLevelC = languageBasedFeatures[ELanguageBasedDataType.ePostiveAuthorWordsLevelC];
		return CalculateTextFeature(unitTextUpper, wordsStartPos, pWordsLevelA, pWordsLevelB, pWordsLevelC);
	}

	private int GetTextNegFeature(string unitTextUpper, List<Tuple<int, int>> wordsStartPos)
	{
		CLanguageBasedFeatures languageBasedFeatures = CLanguageBasedFeatures.GetLanguageBasedFeatures(cu);
		CFeatureEntry pWordsLevelA = languageBasedFeatures[ELanguageBasedDataType.eNegativeAuthorWordsLevelA];
		CFeatureEntry pWordsLevelB = languageBasedFeatures[ELanguageBasedDataType.eNegativeAuthorWordsLevelB];
		CFeatureEntry pWordsLevelC = languageBasedFeatures[ELanguageBasedDataType.eNegativeAuthorWordsLevelC];
		return CalculateTextFeature(unitTextUpper, wordsStartPos, pWordsLevelA, pWordsLevelB, pWordsLevelC);
	}

	private static bool GetCapitalFeature(string unitText, List<Tuple<int, int>> arrayofWords)
	{
		bool result = true;
		for (int i = 0; i < arrayofWords.Count; i++)
		{
			string text = unitText.Substring(arrayofWords[i].Item1, arrayofWords[i].Item2);
			if (text.Length > 0 && char.IsLower(text[0]))
			{
				result = false;
			}
		}
		return result;
	}

	private static int GetAverageWordCountFeature(string unitText, List<Tuple<int, int>> arrayofWords)
	{
		int count = arrayofWords.Count;
		if (count < 1)
		{
			return 0;
		}
		int num = 0;
		foreach (char c in unitText)
		{
			if (c == ',')
			{
				num++;
			}
		}
		if (unitText.Length < 1 || unitText.Last() != ',')
		{
			num++;
		}
		if (num == 0)
		{
			num = 1;
		}
		if (num <= 0)
		{
			return count;
		}
		return (int)(0.5 + (double)count / (double)num);
	}

	private static bool GetDotFeature(string unitText)
	{
		bool result = false;
		for (int num = unitText.IndexOf('.'); num > 0; num = unitText.IndexOf('.', num + 2))
		{
			char c = unitText[num - 1];
			char c2 = ((num < unitText.Length - 1) ? unitText[num + 1] : '\0');
			if (char.IsUpper(c) && (c2 == '\0' || char.IsWhiteSpace(c2)) && c != 'I' && c != 'V' && c != 'X')
			{
				result = true;
				break;
			}
			if (num + 2 >= unitText.Length)
			{
				break;
			}
		}
		return result;
	}

	private bool GetEndWithMarkFeature(string unitText)
	{
		bool result = false;
		if (unitText.Length > 0)
		{
			CLanguageBasedFeatures languageBasedFeatures = CLanguageBasedFeatures.GetLanguageBasedFeatures(cu);
			if (languageBasedFeatures.MatchEnd(ELanguageBasedDataType.eEndMarks, unitText))
			{
				result = true;
			}
		}
		return result;
	}

	private static int GetCapitalWordCountFeature(string unitText, List<Tuple<int, int>> arrayofWords)
	{
		int num = 0;
		for (int i = 0; i < arrayofWords.Count; i++)
		{
			if (char.IsUpper(unitText[arrayofWords[i].Item1]))
			{
				num++;
			}
		}
		return num;
	}

	private static double GetWordLengthRatioFeature(List<Tuple<int, int>> arrayOfWords, List<Tuple<string, int, int>> arrayOfPerson)
	{
		int count = arrayOfWords.Count;
		int i = 0;
		int num = 0;
		for (int j = 0; j < arrayOfPerson.Count; j++)
		{
			int item = arrayOfPerson[j].Item2;
			int item2 = arrayOfPerson[j].Item3;
			for (; i < arrayOfWords.Count && arrayOfWords[i].Item1 + arrayOfWords[i].Item2 < item; i++)
			{
			}
			if (i != arrayOfWords.Count)
			{
				while (i < arrayOfWords.Count && arrayOfWords[i].Item1 < item + item2)
				{
					i++;
					num++;
				}
			}
		}
		if (count <= 0)
		{
			return num;
		}
		return (double)num / (double)count;
	}

	private static double GetCharLengthRatioFeature(int iCharCount, List<Tuple<string, int, int>> arrayofPerson)
	{
		if (arrayofPerson.Count() == 0)
		{
			return 0.0;
		}
		int num = 0;
		for (int i = 0; i < arrayofPerson.Count(); i++)
		{
			num += arrayofPerson[i].Item3;
		}
		if (iCharCount <= 0)
		{
			return num;
		}
		return (double)num / (double)iCharCount;
	}

	private static int TokenCalculation(string unitText, string separator)
	{
		int num = 0;
		int length = unitText.Length;
		if (length <= 0)
		{
			return 0;
		}
		int num2 = 0;
		for (int i = 0; i < length; i++)
		{
			char value = unitText[i];
			if (separator.IndexOf(value) >= 0)
			{
				if (i > num2)
				{
					num++;
				}
				num2 = i + 1;
			}
		}
		if (num2 < length)
		{
			num++;
		}
		return num;
	}

	private static void CalculateUnits(TextContent textContent, List<COfficeAuthorUnit> units)
	{
		List<TextMetadata> metadataArray = textContent.GetMetadataArray(EMetadataType.ELine);
		textContent.GetMetadataArray(EMetadataType.EParagraph);
		for (int i = 0; i < metadataArray.Count; i++)
		{
			MetaLine metaLine = metadataArray[i] as MetaLine;
			int offset = metaLine.Offset;
			int length = metaLine.Length;
			string text = textContent.GetText(offset, length);
			if (length == 0)
			{
				COfficeAuthorUnit cOfficeAuthorUnit = new COfficeAuthorUnit();
				cOfficeAuthorUnit.Offset = offset;
				cOfficeAuthorUnit.Length = 0;
				cOfficeAuthorUnit.CharacterCount = 0;
				cOfficeAuthorUnit.Index = units.Count;
				units.Add(cOfficeAuthorUnit);
			}
			List<int> list = new List<int>();
			list.Add(offset);
			for (int j = 0; j < text.Length; j++)
			{
				if (text[j] == '\t' || text[j] == '\r' || text[j] == '\v')
				{
					list.Add(offset + j);
				}
			}
			list.Add(offset + length);
			for (int k = 1; k < list.Count; k++)
			{
				int offset2 = list[k - 1];
				int num = list[k] - list[k - 1];
				int num2 = 0;
				int num3 = 0;
				if (num <= 2)
				{
					continue;
				}
				foreach (TextMetadata metadatum in textContent.GetMetadata(offset2, num, EMetadataType.EWord))
				{
					num2 += metadatum.Length;
					num3++;
				}
				if (num2 > 256 || num3 > 32)
				{
					continue;
				}
				COfficeAuthorUnit cOfficeAuthorUnit2 = new COfficeAuthorUnit();
				cOfficeAuthorUnit2.Offset = offset2;
				cOfficeAuthorUnit2.Length = num;
				cOfficeAuthorUnit2.CharacterCount = num2;
				cOfficeAuthorUnit2.AbsoluteLineNum = i;
				int num4 = 0;
				foreach (TextMetadata metadatum2 in textContent.GetMetadata(offset2, num, EMetadataType.EFontSize))
				{
					FontSize fontSize = metadatum2 as FontSize;
					if (fontSize.Size > num4)
					{
						num4 = fontSize.Size;
					}
				}
				cOfficeAuthorUnit2.Index = units.Count;
				units.Add(cOfficeAuthorUnit2);
			}
		}
	}

	private static void NormalizeFeature(List<bool> featureVector, int start, int[] thresholdVector, int length, int value)
	{
		int num = start;
		if (value < thresholdVector[0])
		{
			featureVector[num] = true;
		}
		num++;
		for (int i = 1; i < length; i++)
		{
			int num2 = thresholdVector[i];
			int num3 = thresholdVector[i - 1];
			if (value >= num3 && value < num2)
			{
				featureVector[num] = true;
			}
			else
			{
				featureVector[num] = false;
			}
			num++;
		}
		if (value >= thresholdVector[length - 1])
		{
			featureVector[num] = true;
		}
	}

	private static void NormalizeFeature(List<bool> featureVector, int start, double[] thresholdVector, int length, double value)
	{
		int num = start;
		if (value < thresholdVector[0])
		{
			featureVector[num] = true;
		}
		num++;
		for (int i = 1; i < length; i++)
		{
			double num2 = thresholdVector[i];
			double num3 = thresholdVector[i - 1];
			if (value >= num3 && value < num2)
			{
				featureVector[num] = true;
			}
			else
			{
				featureVector[num] = false;
			}
			num++;
		}
		if (value >= thresholdVector[length - 1])
		{
			featureVector[num] = true;
		}
	}

	private static void DumpResult(StreamWriter dump, TextContent textContent, List<COfficeAuthorUnit> arrayOfficeAuthorUnit, List<AuthorUnitData> docUnitDataVector)
	{
		XElement xElement = new XElement("AuthorClassifier");
		XElement xElement2 = new XElement("Units");
		xElement2.Add(new XElement("fSorted", "false"));
		xElement2.Add(new XElement("Count", arrayOfficeAuthorUnit.Count));
		for (int i = 0; i < arrayOfficeAuthorUnit.Count; i++)
		{
			xElement2.Add(arrayOfficeAuthorUnit[i].GetUnitXml(textContent.GetText(), i));
		}
		xElement.Add(xElement2);
		for (int j = 0; j < docUnitDataVector.Count; j++)
		{
			xElement.Add(docUnitDataVector[j].getPUnitXml(j));
		}
		XElement xElement3 = new XElement("docUnitDataVector");
		for (int k = 0; k < docUnitDataVector.Count; k++)
		{
			xElement3.Add(docUnitDataVector[k].getFeatureXml(k));
		}
		xElement.Add(xElement3);
		xElement.Save(dump);
	}

	internal bool Classify(Guid tenantId, IAliasLookupService als, TextContent textContent, FormatType docType, List<string> classifiedStrings, StreamWriter dump)
	{
		List<COfficeAuthorUnit> list = new List<COfficeAuthorUnit>();
		List<AuthorUnitData> list2 = new List<AuthorUnitData>();
		List<int> list3 = new List<int>();
		List<int> list4 = new List<int>();
		CalculateUnits(textContent, list);
		bool bIsPosA = false;
		bool bIsPosB = false;
		bool bIsNegA = false;
		bool bIsNegB = false;
		for (int i = 0; i < list.Count; i++)
		{
			AuthorUnitData authorUnitData = GenerateUnit(tenantId, als, textContent, list, ref bIsPosA, ref bIsPosB, ref bIsNegA, ref bIsNegB, i);
			int item = list2.Count();
			list2.Add(authorUnitData);
			if (authorUnitData.features[1] || authorUnitData.features[15])
			{
				list3.Add(item);
			}
			list4.Add(item);
		}
		GlobalFeatureCalculation(list3, list4, list2);
		DocBasedClassify(list2, classifiedStrings, docType);
		if (dump != null)
		{
			DumpResult(dump, textContent, list, list2);
		}
		return classifiedStrings.Count > 0;
	}

	private AuthorUnitData GenerateUnit(Guid tenantId, IAliasLookupService als, TextContent textContent, List<COfficeAuthorUnit> arrayOfficeAuthorUnit, ref bool bIsPosA, ref bool bIsPosB, ref bool bIsNegA, ref bool bIsNegB, int i)
	{
		AuthorUnitData authorUnitData = new AuthorUnitData();
		List<bool> features = authorUnitData.features;
		COfficeAuthorUnit cOfficeAuthorUnit = arrayOfficeAuthorUnit[i];
		string text = textContent.GetText(cOfficeAuthorUnit.Offset, cOfficeAuthorUnit.Length);
		int length = text.Length;
		text = text.TrimEnd();
		int length2 = text.Length;
		text = text.TrimStart();
		int num = length2 - text.Length;
		int num2 = cOfficeAuthorUnit.Offset + num;
		string text2 = cu.TextInfo.ToUpper(text);
		List<Tuple<string, int, int>> list = new List<Tuple<string, int, int>>();
		List<Tuple<int, int>> list2 = new List<Tuple<int, int>>();
		foreach (TextMetadata metadatum in textContent.GetMetadata(num2, text.Length, EMetadataType.EWord))
		{
			int num3 = metadatum.Offset - num2;
			int length3 = metadatum.Length;
			if (num3 + length3 <= text.Length && num3 >= 0)
			{
				list2.Add(new Tuple<int, int>(num3, length3));
			}
		}
		GetNameAndliasFeatureEx(tenantId, text, list2, list, als);
		features[1] = list.Count() > 0;
		features[15] = false;
		features[2] = !GetCapitalFeature(text, list2);
		authorUnitData.nPosLevel = -1;
		if (!bIsPosA && !bIsPosB)
		{
			authorUnitData.nPosLevel = GetTextPosFeature(text2, list2);
		}
		if (bIsPosA)
		{
			authorUnitData.nPosLevel = 0;
			bIsPosA = false;
		}
		if (bIsPosB)
		{
			authorUnitData.nPosLevel = 1;
			bIsPosB = false;
		}
		if (authorUnitData.nPosLevel > -1 && authorUnitData.nPosLevel < 3)
		{
			features[3 + authorUnitData.nPosLevel] = true;
		}
		else
		{
			if (authorUnitData.nPosLevel == 3)
			{
				bIsPosA = true;
			}
			if (authorUnitData.nPosLevel == 4)
			{
				bIsPosB = true;
			}
		}
		authorUnitData.nNegLevel = -1;
		if (!bIsNegA && !bIsNegB)
		{
			authorUnitData.nNegLevel = GetTextNegFeature(text2, list2);
		}
		if (bIsNegA)
		{
			authorUnitData.nNegLevel = 0;
			bIsNegA = false;
		}
		if (bIsNegB)
		{
			authorUnitData.nNegLevel = 1;
			bIsNegB = false;
		}
		if (authorUnitData.nNegLevel > -1 && authorUnitData.nNegLevel < 3)
		{
			features[6 + authorUnitData.nNegLevel] = true;
		}
		else if (authorUnitData.nNegLevel == 3)
		{
			bIsNegA = true;
		}
		else if (authorUnitData.nNegLevel == 4)
		{
			bIsNegB = true;
		}
		authorUnitData.nCharCount = cOfficeAuthorUnit.CharacterCount;
		if (authorUnitData.nCharCount > 64 && authorUnitData.nCharCount <= 108)
		{
			features[9] = true;
		}
		else if (authorUnitData.nCharCount > 108)
		{
			features[10] = true;
		}
		authorUnitData.nAverageWordCount = GetAverageWordCountFeature(text, list2);
		if (authorUnitData.nAverageWordCount > 1 && authorUnitData.nAverageWordCount <= 3)
		{
			features[11] = true;
		}
		else if (authorUnitData.nAverageWordCount > 4)
		{
			features[12] = true;
		}
		features[13] = GetDotFeature(text);
		features[14] = !bIsPosA && !bIsPosB && GetEndWithMarkFeature(text2);
		authorUnitData.iWordCount = list2.Count;
		int[] thresholdVector = new int[8] { 1, 2, 3, 5, 8, 10, 15, 20 };
		NormalizeFeature(features, 16, thresholdVector, 8, authorUnitData.iWordCount);
		authorUnitData.iCapWordCount = GetCapitalWordCountFeature(text, list2);
		int[] thresholdVector2 = new int[10] { 0, 1, 2, 3, 4, 5, 7, 10, 15, 20 };
		NormalizeFeature(features, 25, thresholdVector2, 10, authorUnitData.iCapWordCount);
		authorUnitData.dWordLenRatio = GetWordLengthRatioFeature(list2, list);
		double[] thresholdVector3 = new double[11]
		{
			0.01, 0.05, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8,
			0.9
		};
		NormalizeFeature(features, 36, thresholdVector3, 11, authorUnitData.dWordLenRatio);
		authorUnitData.dCharLenRatio = GetCharLengthRatioFeature(authorUnitData.nCharCount, list);
		double[] thresholdVector4 = new double[11]
		{
			0.01, 0.05, 0.1, 0.2, 0.3, 0.4, 0.5, 0.6, 0.7, 0.8,
			0.9
		};
		NormalizeFeature(features, 48, thresholdVector4, 11, authorUnitData.dCharLenRatio);
		authorUnitData.iAbsoluteLineNum = cOfficeAuthorUnit.AbsoluteLineNum;
		int[] thresholdVector5 = new int[13]
		{
			5, 10, 15, 20, 25, 30, 40, 50, 60, 70,
			80, 90, 100
		};
		NormalizeFeature(features, 60, thresholdVector5, 13, authorUnitData.iAbsoluteLineNum);
		authorUnitData.iCharCount = cOfficeAuthorUnit.CharacterCount;
		int[] thresholdVector6 = new int[6] { 5, 10, 20, 50, 80, 110 };
		NormalizeFeature(features, 74, thresholdVector6, 6, authorUnitData.iCharCount);
		authorUnitData.iWordNumber = TokenCalculation(text, " \t,()/&0123456789:\v");
		int[] thresholdVector7 = new int[6] { 2, 3, 4, 5, 10, 15 };
		NormalizeFeature(features, 81, thresholdVector7, 6, authorUnitData.iWordNumber);
		authorUnitData.iTokenNumber = TokenCalculation(text, "\t,()/&0123456789:\v");
		int[] thresholdVector8 = new int[6] { 2, 3, 4, 5, 10, 15 };
		NormalizeFeature(features, 88, thresholdVector8, 6, authorUnitData.iTokenNumber);
		authorUnitData.dAvgWordInToken = (double)authorUnitData.iWordNumber / (double)authorUnitData.iTokenNumber;
		double[] thresholdVector9 = new double[9] { 1.0001, 2.0001, 3.0001, 4.0001, 5.0001, 6.0001, 10.0001, 15.0001, 20.0001 };
		NormalizeFeature(features, 95, thresholdVector9, 9, authorUnitData.dAvgWordInToken);
		authorUnitData.unitText = text;
		authorUnitData.fullCharLength = length;
		foreach (Tuple<string, int, int> item in list)
		{
			authorUnitData.names.Add(item.Item1);
		}
		return authorUnitData;
	}

	private static void GlobalFeatureCalculation(List<int> withNameUnitVector, List<int> documentUnitVector, List<AuthorUnitData> docUnitDataVector)
	{
		int num = withNameUnitVector.Count();
		int num2 = documentUnitVector.Count();
		int num3 = 0;
		for (int i = 0; i < num; i++)
		{
			num3 = withNameUnitVector[i];
			AuthorUnitData authorUnitData = docUnitDataVector[num3];
			int num4 = num3 + 1;
			int[] thresholdVector = new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
			NormalizeFeature(authorUnitData.features, 105, thresholdVector, 10, num4);
			NormalizeFeature(authorUnitData.features, 417, thresholdVector, 10, i + 1);
			double value = (double)num4 / (double)documentUnitVector.Count();
			double[] thresholdVector2 = new double[9] { 0.1001, 0.2001, 0.3001, 0.4001, 0.5001, 0.6001, 0.7001, 0.8001, 0.9001 };
			NormalizeFeature(authorUnitData.features, 116, thresholdVector2, 9, value);
			double value2 = (double)(i + 1) / (double)num;
			NormalizeFeature(authorUnitData.features, 428, thresholdVector2, 9, value2);
			int value3 = num - i;
			int[] thresholdVector3 = new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
			NormalizeFeature(authorUnitData.features, 126, thresholdVector3, 10, value3);
		}
		for (int j = 1; j < num; j++)
		{
			int index = withNameUnitVector[j];
			int index2 = withNameUnitVector[j - 1];
			AuthorUnitData authorUnitData2 = docUnitDataVector[index2];
			AuthorUnitData authorUnitData3 = docUnitDataVector[index];
			if (authorUnitData3.names.Count() > 0)
			{
				for (int k = 0; k < 6; k++)
				{
					authorUnitData3.features[137 + k] = authorUnitData2.features[3 + k];
				}
			}
		}
		for (int l = 1; l < num; l++)
		{
			num3 = withNameUnitVector[l];
			int index3 = withNameUnitVector[l - 1];
			AuthorUnitData authorUnitData4 = docUnitDataVector[index3];
			AuthorUnitData authorUnitData5 = docUnitDataVector[num3];
			for (int m = 0; m < 137; m++)
			{
				authorUnitData5.features[143 + m] = authorUnitData4.features[m];
			}
			if (l != withNameUnitVector.Count() - 1)
			{
				int index4 = withNameUnitVector[l + 1];
				AuthorUnitData authorUnitData6 = docUnitDataVector[index4];
				for (int n = 0; n < 137; n++)
				{
					authorUnitData5.features[280 + n] = authorUnitData6.features[n];
				}
			}
		}
		double value4 = (double)num / (double)num2;
		double[] thresholdVector4 = new double[15]
		{
			0.05, 0.07, 0.09, 0.1, 0.11, 0.13, 0.15, 0.17, 0.19, 0.2,
			0.25, 0.3, 0.4, 0.5, 0.6
		};
		double[] thresholdVector5 = new double[10] { 1.0001, 3.0001, 5.0001, 6.0001, 7.0001, 8.0001, 9.0001, 10.0001, 15.0001, 20.0001 };
		int num5 = 0;
		double num6 = 0.0;
		if (num >= 2)
		{
			num5 = withNameUnitVector[num - 1] - withNameUnitVector[0];
			num6 = (double)num5 / (double)(num - 1);
		}
		for (int num7 = 0; num7 < num; num7++)
		{
			int index5 = withNameUnitVector[num7];
			AuthorUnitData authorUnitData7 = docUnitDataVector[index5];
			NormalizeFeature(authorUnitData7.features, 438, thresholdVector4, 15, value4);
			NormalizeFeature(authorUnitData7.features, 454, thresholdVector5, 10, num6);
		}
		double[] thresholdVector6 = new double[10] { 0.11, 0.31, 0.51, 0.71, 0.91, 0.95, 1.01, 1.11, 1.21, 1.5 };
		double num8 = 0.0;
		for (int num9 = 0; num9 < num; num9++)
		{
			int index6 = withNameUnitVector[num9];
			AuthorUnitData authorUnitData8 = docUnitDataVector[index6];
			NormalizeFeature(value: (num9 <= 0) ? 1.0 : ((double)(withNameUnitVector[num9] - withNameUnitVector[num9 - 1]) / num6), featureVector: authorUnitData8.features, start: 465, thresholdVector: thresholdVector6, length: 10);
		}
		int num10 = 0;
		int[] thresholdVector7 = new int[12]
		{
			10, 20, 30, 50, 80, 100, 150, 200, 250, 300,
			400, 1000
		};
		for (int num11 = 0; num11 < num2; num11++)
		{
			int index7 = documentUnitVector[num11];
			AuthorUnitData authorUnitData9 = docUnitDataVector[index7];
			if (authorUnitData9.names.Count == 0)
			{
				num10 += authorUnitData9.fullCharLength;
				continue;
			}
			NormalizeFeature(authorUnitData9.features, 476, thresholdVector7, 12, num10);
			num10 = authorUnitData9.fullCharLength;
		}
	}

	internal static string NormalizeString(string input)
	{
		string source = input.Normalize(NormalizationForm.FormKD);
		return new string((from c in source
			where char.IsLetter(c)
			select char.ToLowerInvariant(c)).ToArray());
	}

	private static void DocBasedClassify(List<AuthorUnitData> docUnitDataVector, List<string> classifiedStrings, FormatType doctype)
	{
		int count = docUnitDataVector.Count;
		List<string> list = new List<string>();
		for (int i = 0; i < count; i++)
		{
			AuthorUnitData authorUnitData = docUnitDataVector[i];
			double num = 0.0;
			double[] array = null;
			if (doctype == FormatType.Word || doctype == FormatType.WordX)
			{
				num = AuthorModel.WORD_AUTHOR_THRESHOLD;
				array = AuthorModel.WORD_AUTHOR_LINE_MODEL;
			}
			else
			{
				num = AuthorModel.PPT_AUTHOR_THRESHOLD;
				array = AuthorModel.PPT_AUTHOR_LINE_MODEL;
			}
			for (int j = 0; j < authorUnitData.features.Count; j++)
			{
				if (authorUnitData.features[j])
				{
					num += array[j];
				}
			}
			if (num > 0.0)
			{
				for (int k = 0; k < authorUnitData.names.Count; k++)
				{
					list.Add(authorUnitData.names[k]);
				}
			}
		}
		HashSet<string> hashSet = new HashSet<string>();
		if (list.Count <= 0)
		{
			return;
		}
		for (int l = 0; l < list.Count; l++)
		{
			string item = NormalizeString(list[l]);
			if (!hashSet.Contains(item))
			{
				hashSet.Add(item);
				classifiedStrings.Add(list[l]);
			}
		}
	}

	private static AuthorClassifier getExtractor(int lcid)
	{
		lock (l)
		{
			CultureInfo c = new CultureInfo(lcid);
			if (!dict.ContainsKey(lcid))
			{
				dict.Add(lcid, new AuthorClassifier(c));
			}
			return dict[lcid];
		}
	}

	internal static string Classify(Guid tenantId, IAliasLookupService als, TextContent textContent, int lcid, FormatType documentType, StreamWriter dump)
	{
		AuthorClassifier extractor = getExtractor(lcid);
		List<string> list = new List<string>();
		if (extractor.Classify(tenantId, als, textContent, documentType, list, dump))
		{
			return string.Join(";", list) + ";";
		}
		return string.Empty;
	}
}
