using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.Database;

[DataContract]
[XmlType(TypeName = "Collation")]
public class CollationInfo
{
	private CultureInfo m_culture;

	private static Dictionary<int, int> s_UnsupportedSqlCultureRemapDictionary = new Dictionary<int, int> { { 1087, 1049 } };

	[XmlIgnore]
	internal CultureInfo Culture => m_culture;

	[DataMember]
	[XmlAttribute(AttributeName = "Culture")]
	public string CultureName
	{
		get
		{
			return m_culture.Name;
		}
		set
		{
			m_culture = new CultureInfo(value);
		}
	}

	[DataMember]
	[XmlAttribute(AttributeName = "CaseSensitive")]
	public bool IsCaseSensitive { get; set; }

	[XmlIgnore]
	public bool DefaultCaseSensitivity => 0 == (ServerCollationInfo.GetDefaultComparisonStyles(CultureName) & ComparisonStyles.CaseInsensitive);

	[DataMember]
	[XmlIgnore]
	public bool IsCaseSensitiveSpecified { get; set; }

	[DataMember]
	[XmlAttribute(AttributeName = "AccentSensitive")]
	public bool IsAccentSensitive { get; set; }

	[XmlIgnore]
	public bool DefaultAccentSensitivity => 0 == (ServerCollationInfo.GetDefaultComparisonStyles(CultureName) & ComparisonStyles.AccentInsensitive);

	[DataMember]
	[SoapIgnore]
	[XmlIgnore]
	public bool IsAccentSensitiveSpecified { get; set; }

	[DataMember]
	[XmlAttribute(AttributeName = "KanaSensitive")]
	public bool IsKanaSensitive { get; set; }

	[XmlIgnore]
	public bool DefaultKanaSensitivity => 0 == (ServerCollationInfo.GetDefaultComparisonStyles(CultureName) & ComparisonStyles.KanaInsensitive);

	[DataMember]
	[XmlIgnore]
	public bool IsKanaSensitiveSpecified { get; set; }

	[DataMember]
	[XmlAttribute(AttributeName = "WidthSensitive")]
	public bool IsWidthSensitive { get; set; }

	[XmlIgnore]
	public bool DefaultWidthSensitivity => 0 == (ServerCollationInfo.GetDefaultComparisonStyles(CultureName) & ComparisonStyles.WidthInsensitive);

	[DataMember]
	[XmlIgnore]
	public bool IsWidthSensitiveSpecified { get; set; }

	[DataMember]
	[XmlAttribute(AttributeName = "UseSupplementaryCharacters")]
	public bool SupportsSupplementaryCharacters { get; set; }

	public CollationInfo()
		: this(CultureInfo.CurrentCulture)
	{
	}

	public CollationInfo(CultureInfo culture)
		: this(culture, ServerCollationInfo.GetDefaultComparisonStyles(culture.Name))
	{
	}

	public CollationInfo(CultureInfo culture, bool caseSensitive, bool accentSensitive, bool kanaSensitive, bool widthSensitive, bool supplementary)
	{
		Initialize(culture, caseSensitive, accentSensitive, kanaSensitive, widthSensitive, supplementary);
	}

	public CollationInfo(CultureInfo culture, ComparisonStyles comparisonStyles)
	{
		ExpandComparisonStyles(comparisonStyles, out var caseSensitive, out var accentSensitive, out var kanaSensitive, out var widthSensitive, out var supplementary);
		Initialize(culture, caseSensitive, accentSensitive, kanaSensitive, widthSensitive, supplementary);
	}

	private void Initialize(CultureInfo culture, bool caseSensitive, bool accentSensitive, bool kanaSensitive, bool widthSensitive, bool supplementary)
	{
		if ((m_culture = culture) == null)
		{
			throw new ArgumentNullException("culture");
		}
		IsCaseSensitive = caseSensitive;
		IsAccentSensitive = accentSensitive;
		IsKanaSensitive = kanaSensitive;
		IsWidthSensitive = widthSensitive;
		SupportsSupplementaryCharacters = supplementary;
	}

	internal static string GetBestSupportedCultureNameForSQL(CultureInfo culture)
	{
		if (!s_UnsupportedSqlCultureRemapDictionary.TryGetValue(culture.LCID, out var value))
		{
			return culture.Name;
		}
		return new CultureInfo(value).Name;
	}

	internal void ResetUnspecifiedComparisonStyles(bool markSpecified)
	{
		if (!IsCaseSensitiveSpecified)
		{
			IsCaseSensitive = DefaultCaseSensitivity;
			IsCaseSensitiveSpecified = markSpecified;
		}
		if (!IsAccentSensitiveSpecified)
		{
			IsAccentSensitive = DefaultAccentSensitivity;
			IsAccentSensitiveSpecified = markSpecified;
		}
		if (!IsKanaSensitiveSpecified)
		{
			IsKanaSensitive = DefaultKanaSensitivity;
			IsKanaSensitiveSpecified = markSpecified;
		}
		if (!IsWidthSensitiveSpecified)
		{
			IsWidthSensitive = DefaultWidthSensitivity;
			IsWidthSensitiveSpecified = markSpecified;
		}
	}

	internal void MarkComparisonStylesAsSpecified()
	{
		IsCaseSensitiveSpecified = true;
		IsAccentSensitiveSpecified = true;
		IsKanaSensitiveSpecified = true;
		IsWidthSensitiveSpecified = true;
	}

	internal static ComparisonStyles ConvertSqlComparisonStyles(int comparisonStyles)
	{
		return (ComparisonStyles)(comparisonStyles & 0x30003);
	}

	internal static ComparisonStyles GetComparisonStyles(bool caseSensitive, bool accentSensitive, bool kanaSensitive, bool widthSensitive, bool supplementary)
	{
		return (ComparisonStyles)((int)(((!caseSensitive) ? 1u : 0u) | (uint)((!accentSensitive) ? 2 : 0) | (uint)((!kanaSensitive) ? 65536 : 0) | (uint)((!widthSensitive) ? 131072 : 0)) | (supplementary ? 0 : 0));
	}

	internal static void ExpandComparisonStyles(ComparisonStyles comparisonStyles, out bool caseSensitive, out bool accentSensitive, out bool kanaSensitive, out bool widthSensitive, out bool supplementary)
	{
		caseSensitive = !IsComparisonStyleSet(comparisonStyles, ComparisonStyles.CaseInsensitive);
		accentSensitive = !IsComparisonStyleSet(comparisonStyles, ComparisonStyles.AccentInsensitive);
		kanaSensitive = !IsComparisonStyleSet(comparisonStyles, ComparisonStyles.KanaInsensitive);
		widthSensitive = !IsComparisonStyleSet(comparisonStyles, ComparisonStyles.WidthInsensitive);
		supplementary = IsComparisonStyleSet(comparisonStyles, ComparisonStyles.Supplementary);
	}

	private static bool IsComparisonStyleSet(ComparisonStyles value, ComparisonStyles bit)
	{
		return (value & bit) != 0;
	}
}
