using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal class VGSApp : VGSXmlParser
{
	private static string[] dataTypeNames = new string[3] { "Properties", "PagesMetaData", "PageMetaData" };

	private static string[] propertiesFields = new string[7] { "Application", "Company", "AppVersion", "DocumentVersion", "DocumentLanguage", "DocumentMeasurementSystem", "DocumentCurrencyID" };

	private static string[] pageMetaDataFields = new string[2] { "ID", "Name" };

	private string application;

	private string company;

	private string appVersion;

	private string docVersion = "14.0.0";

	private CultureInfo docCulture;

	private bool isMetric;

	private VisioCurrency defaultCurrencyID;

	private SortedDictionary<ulong, string> pagesMetaData = new SortedDictionary<ulong, string>();

	private string currentPageMetaDataAttribute;

	private string currentComplexDataName;

	public static string[] DataTypeNames => dataTypeNames;

	public static string[] PropertiesFields => propertiesFields;

	public static string[] PageMetaDataFields => pageMetaDataFields;

	public string Application => application;

	public string Company => company;

	public string AppVersion => appVersion;

	public string DocVersion => docVersion;

	public CultureInfo DocCulture => docCulture;

	public bool IsMetric => isMetric;

	public VisioCurrency DefaultCurrencyID => defaultCurrencyID;

	public SortedDictionary<ulong, string> PagesMetaData => pagesMetaData;

	protected override void SetCurrentComplexDataName(string complexDataName)
	{
		if (complexDataName == DataTypeNames[0])
		{
			currentComplexDataName = DataTypeNames[0];
		}
		else if (complexDataName == DataTypeNames[2])
		{
			currentComplexDataName = DataTypeNames[2];
		}
	}

	protected override void SetAttributeValue(string attributeName, string attributeValue)
	{
		if (!(currentComplexDataName == DataTypeNames[2]))
		{
			return;
		}
		if (attributeName == PageMetaDataFields[0])
		{
			if (currentPageMetaDataAttribute != null && currentPageMetaDataAttribute.Length > 0)
			{
				PagesMetaData.Add(ulong.Parse(attributeValue, null), currentPageMetaDataAttribute);
				currentPageMetaDataAttribute = null;
			}
			else
			{
				currentPageMetaDataAttribute = attributeValue;
			}
		}
		else if (attributeName == PageMetaDataFields[1])
		{
			if (currentPageMetaDataAttribute != null && currentPageMetaDataAttribute.Length > 0)
			{
				PagesMetaData.Add(ulong.Parse(currentPageMetaDataAttribute, null), attributeValue);
				currentPageMetaDataAttribute = null;
			}
			else
			{
				currentPageMetaDataAttribute = attributeValue;
			}
		}
	}

	protected override void SetElementValue(string elementName, string elementValue)
	{
		if (!(currentComplexDataName == DataTypeNames[0]))
		{
			return;
		}
		if (elementName == PropertiesFields[0])
		{
			application = elementValue;
		}
		else if (elementName == PropertiesFields[1])
		{
			company = elementValue;
		}
		else if (elementName == PropertiesFields[2])
		{
			appVersion = elementValue;
		}
		else if (elementName == PropertiesFields[3])
		{
			docVersion = elementValue;
		}
		else if (elementName == PropertiesFields[4])
		{
			docCulture = new CultureInfo(Convert.ToInt32(elementValue, CultureInfo.InvariantCulture));
		}
		else if (elementName == PropertiesFields[5])
		{
			if (elementValue == "Metric")
			{
				isMetric = true;
			}
			else
			{
				isMetric = false;
			}
		}
		else if (elementName == PropertiesFields[6])
		{
			defaultCurrencyID = (VisioCurrency)Convert.ToInt32(elementValue, CultureInfo.InvariantCulture);
		}
	}
}
