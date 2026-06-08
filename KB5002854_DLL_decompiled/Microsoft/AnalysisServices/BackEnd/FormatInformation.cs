using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml;
using Microsoft.AnalysisServices.BackEnd.Helpers;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class FormatInformation
{
	private const string NODE_FORMAT = "Format";

	private const string NODE_CURRENCY = "Currency";

	private const string NODE_DATETIME_COLLECTION = "DateTimes";

	private const string NODE_DATETIME = "DateTime";

	private const string FORMATTING_FORMAT = "Format";

	private const string FORMATTING_ACCURACY = "Accuracy";

	private const string FORMATTING_THOUSAND_SEPARATOR = "ThousandSeparator";

	private const string FORMATTING_CULTURE_ID = "LCID";

	private const string FORMATTING_DATETIME_FORMAT_STRING = "FormatString";

	private const string FORMATTING_DATETIME_FORMAT_GROUP = "Group";

	private const string FORMATTING_CURRENCY_DISPLAY_NAME = "DisplayName";

	private const string FORMATTING_CURRENCY_SYMBOL = "Symbol";

	private const string FORMATTING_CURRENCY_POSITIVE_PATTERN = "PositivePattern";

	private const string FORMATTING_CURRENCY_NEGATIVE_PATTERN = "NegativePattern";

	private List<DateTimeCustomFormatting> dateTimeFormattingCollection;

	public static readonly FormatInformation DefaultFormating = new FormatInformation(Format.General, 0, thousandSeparator: false);

	public string FormatString { get; private set; }

	public string FormatStringForCaptions { get; private set; }

	public string FormatStringForMeasures { get; private set; }

	public Format Format { get; private set; }

	public int Accuracy { get; private set; }

	public bool ThousandSeparator { get; private set; }

	public CurrencyFormatting CurrencyFormatting { get; private set; }

	public IEnumerable<DateTimeCustomFormatting> DateTimeFormattingCollection => dateTimeFormattingCollection;

	public FormatInformation(Format format, DateTimeCustomFormatGroup dateTimeFormatGroup, string formatString)
	{
		Format = format;
		dateTimeFormattingCollection = new List<DateTimeCustomFormatting>();
		dateTimeFormattingCollection.Add(new DateTimeCustomFormatting(CultureInfo.CurrentCulture.LCID, dateTimeFormatGroup, formatString));
		FormatStringForMeasures = ConvertToMeasureFormat(ConvertToCaptionFormat(formatString));
		FormatStringForCaptions = ConvertToCaptionFormat(formatString);
		FormatString = formatString;
	}

	public FormatInformation(string formatString)
	{
		Format = Format.Custom;
		FormatStringForMeasures = ConvertToMeasureFormat(ConvertToCaptionFormat(formatString, forceExcelFormatting: false));
		FormatStringForCaptions = ConvertToCaptionFormat(formatString, forceExcelFormatting: false);
		FormatString = formatString;
	}

	public FormatInformation(Format format, List<DateTimeCustomFormatting> dateTimeFormattingCollection)
	{
		if (dateTimeFormattingCollection == null || dateTimeFormattingCollection.Count == 0)
		{
			throw new ArgumentException("Date/Time Formatting collection should not be empty");
		}
		DateTimeCustomFormatting dateTimeCustomFormatting = dateTimeFormattingCollection.FirstOrDefault((DateTimeCustomFormatting item) => item.LCID == CultureInfo.CurrentCulture.LCID);
		Format = format;
		this.dateTimeFormattingCollection = dateTimeFormattingCollection;
		if (dateTimeCustomFormatting != null)
		{
			FormatStringForMeasures = ConvertToMeasureFormat(ConvertToCaptionFormat(dateTimeCustomFormatting.FormatString));
			FormatStringForCaptions = ConvertToCaptionFormat(dateTimeCustomFormatting.FormatString);
			FormatString = dateTimeCustomFormatting.FormatString;
		}
	}

	public FormatInformation(Format format, int accuracy, bool thousandSeparator, int lcid, string displayName, string currencySymbol, int positivePattern, int negativePattern)
		: this(format, accuracy, thousandSeparator, new CurrencyFormatting(lcid, displayName, currencySymbol, positivePattern, negativePattern))
	{
	}

	public FormatInformation(Format format, int accuracy, bool thousandSeparator, CurrencyFormatting currencyFormatting)
	{
		Format = format;
		Accuracy = accuracy;
		ThousandSeparator = thousandSeparator;
		CurrencyFormatting = currencyFormatting;
		FormatStringForMeasures = ConvertToMeasureFormat(FormattingUtils.GetFormatterForExcel(this));
		FormatStringForCaptions = FormattingUtils.GetFormatterForExcel(this);
		FormatString = FormattingUtils.GetFormatter(this);
	}

	public FormatInformation(Format format, int accuracy, bool thousandSeparator)
	{
		Format = format;
		Accuracy = accuracy;
		ThousandSeparator = thousandSeparator;
		FormatStringForMeasures = ConvertToMeasureFormat(FormattingUtils.GetFormatterForExcel(this));
		FormatStringForCaptions = FormattingUtils.GetFormatterForExcel(this);
		FormatString = FormattingUtils.GetFormatter(this);
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as FormatInformation);
	}

	public bool Equals(FormatInformation otherObject)
	{
		if (otherObject == null)
		{
			return false;
		}
		if (otherObject.Format != Format)
		{
			return false;
		}
		if (FormattingUtils.IsCurrency(Format) && string.CompareOrdinal(CurrencyFormatting.DisplayName, otherObject.CurrencyFormatting.DisplayName) != 0)
		{
			return false;
		}
		if (FormattingUtils.IsDateTime(Format) && string.CompareOrdinal(FormatString, otherObject.FormatString) != 0)
		{
			return false;
		}
		if (FormattingUtils.IsAccuracyApplicableForFormat(Format) && Accuracy != otherObject.Accuracy)
		{
			return false;
		}
		if (FormattingUtils.IsThousandSeparatorApplicableForFormat(Format) && ThousandSeparator != otherObject.ThousandSeparator)
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return FormatString.GetHashCode();
	}

	public static FormatInformation ChangeFormat(CultureInfo culture, FormatInformation oldFormatInformation, Format format)
	{
		return ChangeFormatAndAccuracy(culture, oldFormatInformation, format, oldFormatInformation.Accuracy);
	}

	public static FormatInformation ChangeFormatAndAccuracy(CultureInfo culture, FormatInformation oldFormatInformation, Format format, int accuracy)
	{
		if (oldFormatInformation.Format == format && oldFormatInformation.Accuracy == accuracy)
		{
			return oldFormatInformation;
		}
		if (FormattingUtils.IsCurrency(format))
		{
			if (oldFormatInformation.CurrencyFormatting == null || format == Format.CurrencyGeneral)
			{
				return new FormatInformation(format, oldFormatInformation.Accuracy, oldFormatInformation.ThousandSeparator, culture.LCID, FormattingUtils.GetCurrencyName(culture), culture.NumberFormat.CurrencySymbol, culture.NumberFormat.CurrencyPositivePattern, culture.NumberFormat.CurrencyNegativePattern);
			}
			return new FormatInformation(format, accuracy, oldFormatInformation.ThousandSeparator, oldFormatInformation.CurrencyFormatting);
		}
		return new FormatInformation(format, accuracy, oldFormatInformation.ThousandSeparator);
	}

	public FormatInformation Clone()
	{
		if (FormattingUtils.IsCurrency(Format))
		{
			return new FormatInformation(Format, Accuracy, ThousandSeparator, CurrencyFormatting);
		}
		return new FormatInformation(Format, Accuracy, ThousandSeparator);
	}

	public static FormatInformation ChangeThousandSeparator(CultureInfo culture, FormatInformation oldFormatInformation, bool thousandSeparator)
	{
		Format format = oldFormatInformation.Format;
		int accuracy = oldFormatInformation.Accuracy;
		switch (format)
		{
		case Format.General:
		case Format.Scientific:
			format = Format.NumberDecimal;
			accuracy = culture.NumberFormat.NumberDecimalDigits;
			break;
		case Format.CurrencyGeneral:
			format = Format.Currency;
			accuracy = culture.NumberFormat.NumberDecimalDigits;
			break;
		}
		if (FormattingUtils.IsCurrency(format))
		{
			return new FormatInformation(format, accuracy, thousandSeparator, oldFormatInformation.CurrencyFormatting);
		}
		return new FormatInformation(format, accuracy, thousandSeparator);
	}

	public static FormatInformation ChangeAccuracy(CultureInfo culture, FormatInformation oldFormatInformation, int accuracy)
	{
		Format format = oldFormatInformation.Format;
		switch (format)
		{
		case Format.General:
		case Format.NumberWhole:
			format = Format.NumberDecimal;
			break;
		case Format.CurrencyGeneral:
			format = Format.Currency;
			break;
		}
		if (FormattingUtils.IsCurrency(format))
		{
			return new FormatInformation(format, accuracy, oldFormatInformation.ThousandSeparator, oldFormatInformation.CurrencyFormatting);
		}
		return new FormatInformation(format, accuracy, oldFormatInformation.ThousandSeparator);
	}

	public static FormatInformation ChangeCurrency(CultureInfo culture, FormatInformation oldFormatInformation, CurrencyFormatting cf)
	{
		return new FormatInformation(Format.Currency, oldFormatInformation.Accuracy, oldFormatInformation.ThousandSeparator, cf);
	}

	public static FormatInformation ChangeCustomDateTime(CultureInfo culture, FormatInformation oldFormatInformation, string formatString)
	{
		DateTimeCustomFormatGroup mygroup = DateTimeCustomFormatGroup.GeneralLongDateTime;
		if (!DateTimeCustomFormatting.TryGetDateFormatCategoryPerFormatString(formatString, CultureInfo.CurrentCulture, ref mygroup))
		{
			return new FormatInformation(Format.DateTimeGeneral, 0, thousandSeparator: false);
		}
		return new FormatInformation(Format.DateTimeCustom, mygroup, formatString);
	}

	internal static bool ChangeFormatInformationLocale(FormatInformation formatInformation, CultureInfo cultureInfo, out FormatInformation newFormatInformation)
	{
		newFormatInformation = null;
		if (FormattingUtils.IsCustomDateTime(formatInformation.Format))
		{
			IEnumerable<DateTimeCustomFormatting> enumerable = formatInformation.DateTimeFormattingCollection;
			if (enumerable == null)
			{
				throw new ArgumentException("Date/Time Formatting collection should not be empty");
			}
			DateTimeCustomFormatting dateTimeCustomFormatting = enumerable.FirstOrDefault((DateTimeCustomFormatting item) => item.LCID == cultureInfo.LCID);
			if (dateTimeCustomFormatting == null)
			{
				string originalFormatString = enumerable.ElementAt(0).FormatString;
				DateTimeCustomFormatGroup dateTimeCustomFormatGroup = enumerable.ElementAt(0).FormatGroup;
				string[] dateTimeFormatPatternsPerGroup = DateTimeCustomFormatting.GetDateTimeFormatPatternsPerGroup(dateTimeCustomFormatGroup, CultureInfo.CurrentCulture);
				if (dateTimeFormatPatternsPerGroup.Length == 0)
				{
					dateTimeCustomFormatGroup = DateTimeCustomFormatGroup.GeneralLongDateTime;
					dateTimeFormatPatternsPerGroup = DateTimeCustomFormatting.GetDateTimeFormatPatternsPerGroup(dateTimeCustomFormatGroup, CultureInfo.CurrentCulture);
				}
				dateTimeCustomFormatting = ((!dateTimeFormatPatternsPerGroup.Any((string item) => string.CompareOrdinal(item, originalFormatString) == 0)) ? new DateTimeCustomFormatting(CultureInfo.CurrentCulture.LCID, dateTimeCustomFormatGroup, dateTimeFormatPatternsPerGroup[0]) : new DateTimeCustomFormatting(CultureInfo.CurrentCulture.LCID, dateTimeCustomFormatGroup, originalFormatString));
				List<DateTimeCustomFormatting> list = enumerable.ToList();
				list.Add(dateTimeCustomFormatting);
				newFormatInformation = new FormatInformation(Format.DateTimeCustom, list);
				return true;
			}
		}
		return false;
	}

	public static bool TryLoadFormatInfoFromDataTypeAndFormatString(DataType dataType, string formatString, CultureInfo culture, out FormatInformation formatInformation)
	{
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Invalid comparison between Unknown and I4
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Invalid comparison between Unknown and I4
		if (string.IsNullOrEmpty(formatString))
		{
			formatInformation = null;
			return false;
		}
		if (string.Equals(formatString, "general date", StringComparison.OrdinalIgnoreCase))
		{
			formatInformation = new FormatInformation(Format.DateTimeGeneral, 0, thousandSeparator: false);
			return true;
		}
		if (string.Equals(formatString, "\"TRUE\";\"TRUE\";\"FALSE\"", StringComparison.OrdinalIgnoreCase))
		{
			formatInformation = new FormatInformation(Format.Boolean, 0, thousandSeparator: false);
			return true;
		}
		if (IsScientificFormatString(formatString))
		{
			formatInformation = new FormatInformation(Format.Scientific, GetAccuracyValue(formatString), thousandSeparator: false);
			return true;
		}
		if (IsPercentFormatString(formatString))
		{
			formatInformation = new FormatInformation(Format.Percentage, GetAccuracyValue(formatString), formatString.Contains(','));
			return true;
		}
		if (formatString.Split(';').All((string x) => x.Contains("#,0.###############") && formatString.Contains(culture.NumberFormat.CurrencySymbol)))
		{
			formatInformation = new FormatInformation(Format.CurrencyGeneral, 0, !string.IsNullOrEmpty(culture.NumberFormat.CurrencyGroupSeparator), culture.LCID, culture.DisplayName, culture.NumberFormat.CurrencySymbol, culture.NumberFormat.CurrencyPositivePattern, culture.NumberFormat.CurrencyNegativePattern);
			return true;
		}
		if (IsSimpleNumericFormatString(formatString) || IsFormatStringWithSeparator(formatString))
		{
			int accuracyValue = GetAccuracyValue(formatString);
			if ((int)dataType == 6)
			{
				formatInformation = new FormatInformation(Format.NumberWhole, 0, formatString.Contains(','));
			}
			else if ((int)dataType == 8)
			{
				formatInformation = new FormatInformation(Format.NumberDecimal, accuracyValue, formatString.Contains(','));
			}
			else
			{
				formatInformation = new FormatInformation((accuracyValue == 0) ? Format.NumberWhole : Format.NumberDecimal, accuracyValue, formatString.Contains(','));
			}
			return true;
		}
		formatInformation = null;
		return false;
	}

	private static int GetAccuracyValue(string numericFormatString)
	{
		int num = 0;
		bool flag = false;
		foreach (char c in numericFormatString)
		{
			if (flag && c != '0')
			{
				break;
			}
			if (c == '.')
			{
				flag = true;
			}
			if (flag && c == '0')
			{
				num++;
			}
		}
		return num;
	}

	private static bool IsSimpleNumericFormatString(string formatString)
	{
		if (formatString.All((char x) => x == '0' || x == '.'))
		{
			return formatString.Count((char x) => x == '.') <= 1;
		}
		return false;
	}

	private static bool IsFormatStringWithSeparator(string formatString)
	{
		if (formatString.StartsWith("#,"))
		{
			return IsSimpleNumericFormatString(formatString.Substring(2));
		}
		return false;
	}

	private static bool IsScientificFormatString(string formatString)
	{
		string[] array = formatString.Split(new string[2] { "E+", "e+" }, StringSplitOptions.None);
		if (array.Length != 2)
		{
			return false;
		}
		if (IsSimpleNumericFormatString(array[0]))
		{
			return array[1].All((char x) => x == '0');
		}
		return false;
	}

	private static bool IsPercentFormatString(string formatString)
	{
		string[] array = formatString.Split(';');
		foreach (string text in array)
		{
			if (!text.EndsWith("%", StringComparison.OrdinalIgnoreCase) || text.Length < 2)
			{
				return false;
			}
			string formatString2 = text.Substring(text.StartsWith("-", StringComparison.OrdinalIgnoreCase) ? 1 : 0, text.Length - 2).Trim();
			if (!IsSimpleNumericFormatString(formatString2) && !IsFormatStringWithSeparator(formatString2))
			{
				return false;
			}
		}
		return true;
	}

	internal static string ConvertToXmlString(FormatInformation formatInformation)
	{
		XmlNode xmlNode = ConvertToXmlNode(formatInformation);
		if (xmlNode == null)
		{
			return string.Empty;
		}
		return xmlNode.OuterXml;
	}

	internal static FormatInformation ConvertFromXmlString(string outerXml)
	{
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(outerXml);
		}
		catch (XmlException)
		{
			xmlDocument.LoadXml("<Format Format=\"" + outerXml + "\" xmlns=\"\" />");
		}
		XmlNode documentElement = xmlDocument.DocumentElement;
		return ConvertFromXmlNode(documentElement);
	}

	internal static bool TryLoadFromAnnotations<P>(NamedMetadataObjectCollection<Annotation, P> annotations, out FormatInformation formatInformation) where P : MetadataObject
	{
		formatInformation = null;
		string annotationValue = annotations.GetAnnotationValue<P>("Format");
		if (!string.IsNullOrEmpty(annotationValue))
		{
			formatInformation = ConvertFromXmlString(annotationValue);
		}
		return formatInformation != null;
	}

	internal static bool TryLoadFromAnnotations(AnnotationCollection annotations, out FormatInformation formatInformation)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		XmlNode xmlNode = null;
		foreach (Annotation item in (IEnumerable)annotations)
		{
			Annotation val = item;
			if (val.Name == "Format")
			{
				try
				{
					xmlNode = val.Value;
				}
				catch (ArgumentException)
				{
					xmlNode = null;
				}
				break;
			}
		}
		if (xmlNode == null)
		{
			formatInformation = null;
			return false;
		}
		formatInformation = ConvertFromXmlNode(xmlNode);
		return formatInformation != null;
	}

	internal static void WriteToAnnotation(AnnotationCollection annotations, FormatInformation formatInformation)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		if (formatInformation != null)
		{
			XmlNode xmlNode = ConvertToXmlNode(formatInformation);
			annotations.Add(new Annotation("Format", xmlNode));
		}
	}

	internal static void WriteToAnnotation<P>(NamedMetadataObjectCollection<Annotation, P> annotations, FormatInformation formatInformation) where P : MetadataObject
	{
		bool flag = false;
		if (!RequiresSerializationToAnnotation(formatInformation))
		{
			if (annotations.Contains("Format"))
			{
				annotations.Remove("Format");
				flag = true;
			}
		}
		else
		{
			string text = null;
			if (formatInformation != null)
			{
				text = ConvertToXmlString(formatInformation);
				if (string.IsNullOrEmpty(text))
				{
					text = null;
				}
			}
			if (!string.Equals(annotations.GetAnnotationValue<P>("Format"), text, StringComparison.OrdinalIgnoreCase))
			{
				annotations.SetAnnotationValue<P>("Format", text);
				flag = true;
			}
		}
		if (flag && ((MetadataObject)((MetadataObjectCollection<Annotation, P>)(object)annotations).Parent).Model != null)
		{
			((MetadataObject)((MetadataObjectCollection<Annotation, P>)(object)annotations).Parent).Model.SaveChanges();
		}
	}

	internal static bool RequiresSerializationToAnnotation(FormatInformation formatInformation)
	{
		if (formatInformation == null)
		{
			return false;
		}
		switch (formatInformation.Format)
		{
		case Format.Text:
		case Format.General:
		case Format.NumberDecimal:
		case Format.NumberWhole:
		case Format.CurrencyGeneral:
		case Format.Percentage:
		case Format.Scientific:
		case Format.DateTimeGeneral:
		case Format.Boolean:
		case Format.Custom:
			return false;
		default:
			return true;
		}
	}

	internal static bool IsFormatAnnotation(string annotationName)
	{
		return string.Equals(annotationName, "Format", StringComparison.Ordinal);
	}

	private static XmlNode ConvertToXmlNode(FormatInformation formatInformation)
	{
		if (formatInformation == null)
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "Format", string.Empty);
		XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("Format");
		xmlAttribute.Value = formatInformation.Format.ToString();
		xmlNode.Attributes.Append(xmlAttribute);
		if (formatInformation.Accuracy > 0)
		{
			XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("Accuracy");
			xmlAttribute2.Value = formatInformation.Accuracy.ToString(CultureInfo.InvariantCulture);
			xmlNode.Attributes.Append(xmlAttribute2);
		}
		if (formatInformation.ThousandSeparator)
		{
			XmlAttribute xmlAttribute3 = xmlDocument.CreateAttribute("ThousandSeparator");
			xmlAttribute3.Value = formatInformation.ThousandSeparator.ToString(CultureInfo.InvariantCulture);
			xmlNode.Attributes.Append(xmlAttribute3);
		}
		if (FormattingUtils.IsCurrency(formatInformation.Format))
		{
			XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "Currency", string.Empty);
			XmlAttribute xmlAttribute4 = xmlDocument.CreateAttribute("LCID");
			xmlAttribute4.Value = formatInformation.CurrencyFormatting.LCID.ToString(CultureInfo.InvariantCulture);
			xmlNode2.Attributes.Append(xmlAttribute4);
			XmlAttribute xmlAttribute5 = xmlDocument.CreateAttribute("DisplayName");
			xmlAttribute5.Value = formatInformation.CurrencyFormatting.DisplayName;
			xmlNode2.Attributes.Append(xmlAttribute5);
			XmlAttribute xmlAttribute6 = xmlDocument.CreateAttribute("Symbol");
			xmlAttribute6.Value = formatInformation.CurrencyFormatting.CurrencySymbol;
			xmlNode2.Attributes.Append(xmlAttribute6);
			XmlAttribute xmlAttribute7 = xmlDocument.CreateAttribute("PositivePattern");
			xmlAttribute7.Value = formatInformation.CurrencyFormatting.PositivePattern.ToString(CultureInfo.InvariantCulture);
			xmlNode2.Attributes.Append(xmlAttribute7);
			XmlAttribute xmlAttribute8 = xmlDocument.CreateAttribute("NegativePattern");
			xmlAttribute8.Value = formatInformation.CurrencyFormatting.NegativePattern.ToString(CultureInfo.InvariantCulture);
			xmlNode2.Attributes.Append(xmlAttribute8);
			xmlNode.AppendChild(xmlNode2);
		}
		if (FormattingUtils.IsCustomDateTime(formatInformation.Format))
		{
			XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "DateTimes", string.Empty);
			foreach (DateTimeCustomFormatting item in formatInformation.DateTimeFormattingCollection)
			{
				XmlNode xmlNode4 = xmlDocument.CreateNode(XmlNodeType.Element, "DateTime", string.Empty);
				XmlAttribute xmlAttribute9 = xmlDocument.CreateAttribute("LCID");
				xmlAttribute9.Value = item.LCID.ToString(CultureInfo.InvariantCulture);
				xmlNode4.Attributes.Append(xmlAttribute9);
				XmlAttribute xmlAttribute10 = xmlDocument.CreateAttribute("Group");
				xmlAttribute10.Value = item.FormatGroup.ToString();
				xmlNode4.Attributes.Append(xmlAttribute10);
				XmlAttribute xmlAttribute11 = xmlDocument.CreateAttribute("FormatString");
				xmlAttribute11.Value = item.FormatString;
				xmlNode4.Attributes.Append(xmlAttribute11);
				xmlNode3.AppendChild(xmlNode4);
			}
			xmlNode.AppendChild(xmlNode3);
		}
		return xmlNode;
	}

	private static FormatInformation ConvertFromXmlNode(XmlNode xmlNodeFormat)
	{
		if (xmlNodeFormat == null)
		{
			return null;
		}
		Format format = Format.Other;
		int accuracy = 0;
		bool thousandSeparator = false;
		CurrencyFormatting currencyFormatting = null;
		List<DateTimeCustomFormatting> list = null;
		if (xmlNodeFormat.Attributes != null)
		{
			foreach (XmlAttribute attribute in xmlNodeFormat.Attributes)
			{
				if (string.CompareOrdinal(attribute.Name, "Format") == 0)
				{
					try
					{
						format = (Format)Enum.Parse(typeof(Format), attribute.Value);
					}
					catch (ArgumentException)
					{
						format = Format.Other;
					}
				}
				else if (string.CompareOrdinal(attribute.Name, "Accuracy") == 0)
				{
					accuracy = Convert.ToInt32(attribute.Value, CultureInfo.InvariantCulture);
				}
				else if (string.CompareOrdinal(attribute.Name, "ThousandSeparator") == 0)
				{
					thousandSeparator = Convert.ToBoolean(attribute.Value, CultureInfo.InvariantCulture);
				}
			}
		}
		if (FormattingUtils.IsCurrency(format))
		{
			XmlNode xmlNode = xmlNodeFormat.ChildNodes.Cast<XmlNode>().FirstOrDefault((XmlNode node) => string.CompareOrdinal(node.Name, "Currency") == 0);
			if (xmlNode != null)
			{
				int lCID = 0;
				string displayName = null;
				string currencySymbol = null;
				int positivePattern = 0;
				int negativePattern = 0;
				foreach (XmlAttribute attribute2 in xmlNode.Attributes)
				{
					if (string.CompareOrdinal(attribute2.Name, "LCID") == 0)
					{
						lCID = Convert.ToInt32(attribute2.Value, CultureInfo.InvariantCulture);
					}
					else if (string.CompareOrdinal(attribute2.Name, "DisplayName") == 0)
					{
						displayName = attribute2.Value;
					}
					else if (string.CompareOrdinal(attribute2.Name, "Symbol") == 0)
					{
						currencySymbol = attribute2.Value;
					}
					else if (string.CompareOrdinal(attribute2.Name, "PositivePattern") == 0)
					{
						positivePattern = Convert.ToInt32(attribute2.Value, CultureInfo.InvariantCulture);
					}
					else if (string.CompareOrdinal(attribute2.Name, "NegativePattern") == 0)
					{
						negativePattern = Convert.ToInt32(attribute2.Value, CultureInfo.InvariantCulture);
					}
				}
				currencyFormatting = new CurrencyFormatting(lCID, displayName, currencySymbol, positivePattern, negativePattern);
			}
			return new FormatInformation(format, accuracy, thousandSeparator, currencyFormatting);
		}
		if (FormattingUtils.IsCustomDateTime(format))
		{
			XmlNode xmlNode2 = xmlNodeFormat.ChildNodes.Cast<XmlNode>().FirstOrDefault((XmlNode node) => string.CompareOrdinal(node.Name, "DateTimes") == 0);
			if (xmlNode2 != null)
			{
				list = new List<DateTimeCustomFormatting>();
				foreach (XmlNode childNode in xmlNode2.ChildNodes)
				{
					int lcid = 0;
					DateTimeCustomFormatGroup dateTimeFormatGroup = DateTimeCustomFormatGroup.GeneralLongDateTime;
					string formatString = string.Empty;
					foreach (XmlAttribute attribute3 in childNode.Attributes)
					{
						if (string.CompareOrdinal(attribute3.Name, "LCID") == 0)
						{
							lcid = Convert.ToInt32(attribute3.Value, CultureInfo.InvariantCulture);
						}
						else if (string.CompareOrdinal(attribute3.Name, "Group") == 0)
						{
							try
							{
								dateTimeFormatGroup = (DateTimeCustomFormatGroup)Enum.Parse(typeof(DateTimeCustomFormatGroup), attribute3.Value);
							}
							catch (ArgumentException)
							{
							}
						}
						else if (string.CompareOrdinal(attribute3.Name, "FormatString") == 0)
						{
							formatString = attribute3.Value;
						}
					}
					list.Add(new DateTimeCustomFormatting(lcid, dateTimeFormatGroup, formatString));
				}
			}
			return new FormatInformation(format, list);
		}
		if (format == Format.Other)
		{
			return null;
		}
		return new FormatInformation(format, accuracy, thousandSeparator);
	}

	private static string ConvertToMeasureFormat(string formatString)
	{
		return string.Format(CultureInfo.InvariantCulture, "'{0}'", formatString.Replace("'", "''"));
	}

	private static string ConvertToCaptionFormat(string formatString, bool forceExcelFormatting = true)
	{
		string text = (forceExcelFormatting ? formatString.Replace("tt", "AM/PM") : formatString);
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		string text2 = text;
		foreach (char c in text2)
		{
			switch (c)
			{
			case '\\':
				if (flag)
				{
					stringBuilder.Append(c);
					stringBuilder.Append(c);
				}
				flag = !flag;
				break;
			case '\'':
				if (flag)
				{
					stringBuilder.Append(c);
				}
				else
				{
					stringBuilder.Append('"');
				}
				flag = false;
				break;
			default:
				if (flag)
				{
					stringBuilder.Append('\\');
				}
				stringBuilder.Append(c);
				flag = false;
				break;
			}
		}
		return stringBuilder.ToString();
	}
}
