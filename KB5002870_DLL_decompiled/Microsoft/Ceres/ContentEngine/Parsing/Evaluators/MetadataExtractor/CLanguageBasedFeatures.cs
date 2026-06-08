using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class CLanguageBasedFeatures : Dictionary<ELanguageBasedDataType, CFeatureEntry>
{
	private static CLanguageBasedFeatures i = createItem();

	public bool MatchBegin(ELanguageBasedDataType type, string text)
	{
		if (ContainsKey(type))
		{
			return base[type].MatchBegin(text);
		}
		return false;
	}

	public bool MatchEnd(ELanguageBasedDataType type, string text)
	{
		if (ContainsKey(type))
		{
			return base[type].MatchEnd(text);
		}
		return false;
	}

	public bool MatchExact(ELanguageBasedDataType type, string text)
	{
		if (ContainsKey(type))
		{
			return base[type].MatchExact(text);
		}
		return false;
	}

	public bool MatchAnyWhere(ELanguageBasedDataType type, string text, List<Tuple<int, int>> words)
	{
		if (ContainsKey(type))
		{
			return base[type].MatchAnyWhere(text, words);
		}
		return false;
	}

	public static CLanguageBasedFeatures GetLanguageBasedFeatures(CultureInfo c)
	{
		return i;
	}

	private static CLanguageBasedFeatures createItem()
	{
		i = new CLanguageBasedFeatures();
		i.Add(ELanguageBasedDataType.ePostiveAuthorWordsLevelA, new CFeatureEntry(new string[7] { "author:", "authors:", "owner:", "owners:", "contact:", "from:", "by:" }));
		i.Add(ELanguageBasedDataType.ePostiveAuthorWordsLevelB, new CFeatureEntry(new string[8] { "consultant:", "speaker:", "present by", "pm ", "dev ", "test ", "developer ", "manager " }));
		i.Add(ELanguageBasedDataType.ePostiveAuthorWordsLevelC, new CFeatureEntry(new string[8] { "updated by", "by:", "owner:", "owners:", "contact:", "consultant:", "lead ", "author " }));
		i.Add(ELanguageBasedDataType.eNegativeAuthorWordsLevelA, new CFeatureEntry(new string[6] { "re:", "cc:", "to:", "copy:", "sent:", "time:" }));
		i.Add(ELanguageBasedDataType.eNegativeAuthorWordsLevelB, new CFeatureEntry(new string[4] { "last updated:", "title:", "subject:", "subject line:" }));
		i.Add(ELanguageBasedDataType.eNegativeAuthorWordsLevelC, new CFeatureEntry(new string[35]
		{
			"microsoft", "document", "conference", "group", "office", "windows", ".net", "manage", "program", "develop",
			"solution", "test", "from ", "et al ", "xp ", "to ", "for ", "in ", "on ", "the ",
			"a ", "an ", "service", "january ", "february ", "march ", "april ", "may ", "june ", "july ",
			"august ", "september ", "october ", "november ", "december "
		}));
		i.Add(ELanguageBasedDataType.eEndMarks, new CFeatureEntry(new string[3] { ":", ";", "," }));
		i.Add(ELanguageBasedDataType.ePostiveWordsLevelA, new CFeatureEntry(new string[3] { "title:", "subject:", "subject line:" }));
		i.Add(ELanguageBasedDataType.ePostiveWordsLevelB, new CFeatureEntry(new string[0]));
		i.Add(ELanguageBasedDataType.ePostiveWordsLevelC, new CFeatureEntry(new string[0]));
		i.Add(ELanguageBasedDataType.eNegativeWordsLevelA, new CFeatureEntry(new string[18]
		{
			"overview:", "brief", "introduction", "summary", "proposal", "white paper", "whitepaper", "draft", "overview", "spec:",
			"contents", "content", "confidential", "microsoft confidential", "vti_encoding:sr|utf8-nl", "from:", "abstract", "windows"
		}));
		i.Add(ELanguageBasedDataType.eNegativeWordsLevelB, new CFeatureEntry(new string[42]
		{
			"abstract", "from:", "from L", "vti_encoding:", "updated:", "consultant:", "speaker:", "by:", "created by", "updated by",
			"owner:", "re:", "cc:", "to:", "sent:", "pm:", "dev:", "test:", "author:", "authors:",
			"owner:", "contact:", "ph.d:", "present by", "date:", "consultant:", "overview:", "this week:", "http:", "1.",
			"2.", "3.", "0", "1", "2", "3", "\\\\", "by", "updated by", "#",
			"______", "------"
		}));
		i.Add(ELanguageBasedDataType.eNegativeWordsLevelC, new CFeatureEntry(new string[14]
		{
			"summary", "january", "february", "march", "april", "may", "june", "july", "august", "september",
			"october", "november", "december", "definition "
		}));
		return i;
	}
}
