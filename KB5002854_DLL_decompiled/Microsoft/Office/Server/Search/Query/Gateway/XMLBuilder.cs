using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Common;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Query.Gateway;

internal class XMLBuilder
{
	private const string MultiValPostFix = "_multival";

	internal const string XML_ELEMENT_ALL_RESULTS = "All_Results";

	internal const string XML_ELEMENT_BESTBETRESULTS = "BestBetResults";

	internal const string XML_ELEMENT_VISUAL_BEST_BETS_RESULTS = "VisualBestBetsResults";

	internal const string XML_ELEMENT_RESULTS = "Results";

	internal const string XML_ELEMENT_SPECIAL_TERM_INFORMATION = "SpecialTermInformation";

	internal const string XML_ELEMENT_TOTAL_RESULTS = "TotalResults";

	internal const string XML_ELEMENT_NUMBER_OF_RESULTS = "NumberOfResults";

	private const string HITHIGHLITED_PROPERTIES = "hithighlightedproperties";

	private const string HITHIGHLITED_SUMMARY = "hithighlightedsummary";

	private const string ISO8601_DATETIMEFORMAT = "yyyy'-'MM'-'dd'T'HH':'mm':'ss'Z'";

	private const string LASTMODIFIED_MANAGEDPROPERTY = "write";

	private XMLBuilder()
	{
	}

	internal static void BuildXMLResultDom(XmlDocument xmlDoc, ResultTableCollection rtc, ResultType requestedResultTypes, CultureInfo siteCulture, out int ReturnedTotalResults, out int ReturnedNumberOfResults, out int ReturnedTotalResultsIncludingDuplicates)
	{
		XmlElement xmlElement = xmlDoc.CreateElement("All_Results");
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		if ((requestedResultTypes & ResultType.RelevantResults) != ResultType.None)
		{
			try
			{
				if (rtc.Exists(ResultType.RelevantResults))
				{
					using ResultTable resultTable = rtc[ResultType.RelevantResults];
					num += resultTable.TotalRows;
					num2 += resultTable.RowCount;
					num3 += resultTable.TotalRowsIncludingDuplicates;
					XmlElement xmlElement2 = BuildSharePointXmlResult(xmlDoc, "Results", resultTable, siteCulture);
					while (xmlElement2.HasChildNodes)
					{
						appendChildElementIfNotNull(xmlElement, xmlElement2.FirstChild as XmlElement);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1684814200u, ULSCat.msoulscat_SEARCH_Query, ex, string.Concat("XMLBuilder::BuildXMLResultDom--Exception generating core result XML ", ex.GetType(), "-", ex.StackTrace));
				throw;
			}
		}
		XmlElement xmlElement3 = xmlDoc.CreateElement("TotalResults");
		xmlElement3.InnerText = string.Concat(num);
		xmlElement.AppendChild(xmlElement3);
		XmlElement xmlElement4 = xmlDoc.CreateElement("NumberOfResults");
		xmlElement4.InnerText = string.Concat(num2);
		xmlElement.AppendChild(xmlElement4);
		xmlDoc.AppendChild(xmlElement);
		ReturnedNumberOfResults = num2;
		ReturnedTotalResults = num;
		ReturnedTotalResultsIncludingDuplicates = num3;
	}

	internal static void BuildSpecialTermsDom(XmlDocument xmlDoc, ResultTableCollection rtc, CultureInfo siteCulture, out int ReturnedTotalResults, out int ReturnedNumberOfResults)
	{
		int num = 0;
		int num2 = 0;
		XElement xElement = new XElement("All_Results");
		try
		{
			XElement xElement2 = new XElement("SpecialTermInformation");
			if (!string.IsNullOrEmpty(rtc.KeywordInformation.Keyword) && !string.IsNullOrEmpty(rtc.KeywordInformation.Definition))
			{
				XElement xElement3 = new XElement("Keyword");
				xElement3.Value = rtc.KeywordInformation.Keyword;
				XElement content = xElement3;
				xElement2.Add(content);
				XElement xElement4 = new XElement("Description");
				xElement4.Value = rtc.KeywordInformation.Definition;
				XElement content2 = xElement4;
				xElement2.Add(content2);
				xElement.Add(xElement2);
			}
			if (rtc.Exists(ResultType.SpecialTermResults))
			{
				using ResultTable resultTable = rtc[ResultType.SpecialTermResults];
				if (resultTable != null)
				{
					num += resultTable.TotalRows;
					num2 += resultTable.RowCount;
					XmlElement xmlElement = BuildSharePointXmlResult(xmlDoc, "BestBetResults", resultTable, siteCulture);
					if (xmlElement != null && xmlElement.HasChildNodes)
					{
						XElement xElement5 = XElement.Parse(xmlElement.OuterXml);
						IEnumerable<XElement> source = from results in xElement5.Descendants("Result")
							select (results);
						if (source.Count() > 0)
						{
							IEnumerable<XElement> enumerable = source.Select((XElement result) => new XElement("Result", new XElement("id")
							{
								Value = result.Element("id").Value
							}, new XElement("title")
							{
								Value = result.Element("name").Value
							}, new XElement("description")
							{
								Value = result.Element("description").Value
							}, new XElement("url")
							{
								Value = result.Element("uri").Value
							}, new XElement("urlEncoded")
							{
								Value = SPHttpUtility.UrlPathEncode(result.Element("uri").Value, true)
							}, new XElement("teaserContentType")
							{
								Value = result.Element("teasercontenttype").Value
							}, new XElement("FS14Description")
							{
								Value = result.Element("description").Value
							}, new XElement("keyword")
							{
								Value = result.Element("keyword").Value
							}));
							XElement xElement6 = new XElement("BestBetResults");
							xElement.Add(xElement6);
							foreach (XElement item in enumerable)
							{
								xElement6.Add(item);
							}
						}
					}
				}
			}
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.CloseInput = true;
			xmlReaderSettings.XmlResolver = null;
			XmlReaderSettings settings = xmlReaderSettings;
			using XmlReader reader = XmlReader.Create(new StringReader(xElement.ToString()), settings);
			xmlDoc.Load(reader);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684814201u, ULSCat.msoulscat_SEARCH_Query, ex, string.Concat("XMLBuilder::BuildSpecialTermsDom--Exception generating best bets XML ", ex.GetType(), "-", ex.StackTrace));
			throw;
		}
		ReturnedNumberOfResults = num2;
		ReturnedTotalResults = num;
	}

	internal static void BuildListVisualBestBets(IList<VisualBestBetHelper> visualBestBets, ResultTableCollection rtc, CultureInfo siteCulture, out int ReturnedTotalResults, out int ReturnedNumberOfResults)
	{
		int num = 0;
		int num2 = 0;
		try
		{
			if (rtc.Exists(ResultType.VisualBestBetsResults))
			{
				using ResultTable resultTable = rtc[ResultType.VisualBestBetsResults];
				num += resultTable.TotalRows;
				num2 += resultTable.RowCount;
				XmlDocument xmlDoc = new XmlDocument();
				XmlElement xmlElement = BuildSharePointXmlResult(xmlDoc, "VisualBestBetsResults", resultTable, siteCulture);
				if (xmlElement != null && xmlElement.HasChildNodes)
				{
					XElement xElement = XElement.Parse(xmlElement.OuterXml);
					IEnumerable<XElement> source = from fcresult in xElement.Descendants("Result")
						select (fcresult);
					if (source.Count() > 0)
					{
						IEnumerable<VisualBestBetHelper> enumerable = source.Select((XElement fcresult) => new VisualBestBetHelper
						{
							Id = int.Parse(fcresult.Element("id").Value),
							Uri = fcresult.Element("uri").Value,
							Description = fcresult.Element("description").Value,
							KeywordTerm = fcresult.Element("keyword").Value,
							Name = fcresult.Element("name").Value,
							Teaser = fcresult.Element("teaser").Value,
							TeaserContentType = fcresult.Element("teasercontenttype").Value
						});
						if (enumerable.Count() > 0)
						{
							foreach (VisualBestBetHelper item in enumerable)
							{
								visualBestBets.Add(item);
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684814202u, ULSCat.msoulscat_SEARCH_Query, ex, string.Concat("XMLBuilder::BuildListVisualBestBets--Exception generating visual best bet XML ", ex.GetType(), "-", ex.StackTrace));
			throw;
		}
		ReturnedNumberOfResults = num2;
		ReturnedTotalResults = num;
	}

	private static void appendChildElementIfNotNull(XmlElement parentResult, XmlElement childElement)
	{
		parentResult?.AppendChild(childElement);
	}

	internal static XmlElement BuildSharePointXmlResult(XmlDocument xmlDoc, string newElement, ResultTable resultTable, CultureInfo siteCulture)
	{
		if (resultTable == null)
		{
			return null;
		}
		XmlElement xmlElement = xmlDoc.CreateElement(newElement);
		int num = 0;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("b", "c0");
		dictionary.Add("key", "c0");
		while (resultTable.Read())
		{
			num++;
			XmlElement xmlElement2 = xmlDoc.CreateElement("id");
			xmlElement2.InnerText = Convert.ToString(num, siteCulture);
			XmlElement xmlElement3 = xmlDoc.CreateElement("Result");
			xmlElement3.AppendChild(xmlElement2);
			for (int i = 0; i < resultTable.FieldCount; i++)
			{
				string name = resultTable.GetName(i);
				if (string.IsNullOrEmpty(name))
				{
					ULS.SendTraceTag(1684824368u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "XMLBuilder::BuildSharePointXmlResult--Encountered an empty column name when constructing result xml from ResultTable. Skipping...");
					continue;
				}
				XmlElement xmlElement4 = xmlDoc.CreateElement(name.ToLowerInvariant());
				if (xmlElement4.Name.ToUpperInvariant().Equals("hithighlightedproperties".ToUpperInvariant()) || xmlElement4.Name.ToUpperInvariant().Equals("hithighlightedsummary".ToUpperInvariant()) || xmlElement4.Name.ToUpperInvariant().Equals("title".ToUpperInvariant()) || xmlElement4.Name.ToUpperInvariant().Equals("body".ToUpperInvariant()))
				{
					string propertyValue = GetPropertyValue(xmlDoc, xmlElement3, resultTable, i, siteCulture);
					XmlDocumentFragment xmlDocumentFragment = xmlDoc.CreateDocumentFragment();
					try
					{
						xmlDocumentFragment.InnerXml = propertyValue;
						xmlElement4.AppendChild(xmlDocumentFragment);
					}
					catch (XmlException ex)
					{
						ULS.SendTraceTag(1731487860u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "XMLBuilder::BuildSharePointXmlResult--Encountered an invalid hithighlighted element (Not valid XML content). Encoding fragment instead. Ex: {0}", ex.GetType());
						xmlElement4.InnerText = propertyValue;
					}
					xmlElement3.AppendChild(xmlElement4);
				}
				else if (xmlElement4.Name.ToUpperInvariant().Equals("contentclass".ToUpperInvariant()))
				{
					XmlElement xmlElement5 = xmlDoc.CreateElement("imageurl");
					string strIconDescription = "";
					bool isDocument = resultTable["isdocument"] as string == "1";
					if (HttpContext.Current != null)
					{
						string strFileName = string.Empty;
						if (resultTable.Table.Columns.Contains("url"))
						{
							strFileName = resultTable["url"] as string;
						}
						xmlElement5.InnerText = SearchCommon.GetItemIconUrl(HttpContext.Current.Cache, GetPropertyValue(xmlDoc, xmlElement3, resultTable, i, siteCulture), strFileName, isDocument, 16, out strIconDescription);
					}
					XmlAttribute xmlAttribute = xmlDoc.CreateAttribute("imageurldescription");
					xmlAttribute.Value = strIconDescription;
					xmlElement5.Attributes.Append(xmlAttribute);
					xmlElement3.AppendChild(xmlElement5);
					xmlElement4.InnerText = GetPropertyValue(xmlDoc, xmlElement3, resultTable, i, siteCulture);
					xmlElement3.AppendChild(xmlElement4);
				}
				else
				{
					xmlElement4.InnerText = GetPropertyValue(xmlDoc, xmlElement3, resultTable, i, siteCulture);
					xmlElement3.AppendChild(xmlElement4);
				}
			}
			xmlElement.AppendChild(xmlElement3);
		}
		return xmlElement;
	}

	internal static string GetPropertyValue(XmlDocument xmlDoc, XmlElement resultElement, ResultTable result, int i, CultureInfo siteCulture)
	{
		string text = string.Empty;
		string name = result.GetName(i);
		Type fieldType = result.GetFieldType(i);
		if (!result.IsDBNull(i))
		{
			if (fieldType == typeof(DateTime))
			{
				DateTime dateTimeUtc = result.GetDateTimeUtc(i);
				if (dateTimeUtc != DateTime.MinValue)
				{
					if (HttpContext.Current != null)
					{
						SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
						text = SPUtility.FormatDate(contextWeb, dateTimeUtc, (SPDateFormat)1);
					}
					else
					{
						text = result.GetDateTime(i).ToString("d", siteCulture);
					}
				}
			}
			else if (fieldType == typeof(long))
			{
				text = result.GetInt64(i).ToString(siteCulture);
			}
			else if (fieldType == typeof(double))
			{
				text = result.GetDouble(i).ToString(siteCulture);
			}
			else if (fieldType == typeof(string))
			{
				text = MakeValidXml(result.GetString(i));
				if ("write".ToUpperInvariant().Equals(name.ToUpperInvariant()))
				{
					text = GetDateTimeValue(text, siteCulture);
				}
			}
			else if (fieldType == typeof(bool))
			{
				text = result.GetBoolean(i).ToString(siteCulture);
			}
			else if (fieldType == typeof(string[]))
			{
				string[] array = (string[])result.GetValue(i);
				text = MakeValidXml(string.Join(";", array));
				if (array != null && array.Length > 0)
				{
					string[] array2 = array;
					foreach (string xmlText in array2)
					{
						XmlElement xmlElement = xmlDoc.CreateElement(name.ToLower(CultureInfo.CurrentUICulture) + "_multival");
						xmlElement.InnerText = MakeValidXml(xmlText);
						resultElement.AppendChild(xmlElement);
					}
				}
			}
			else
			{
				object value = result.GetValue(i);
				text = Convert.ToString(value, siteCulture);
			}
		}
		return text;
	}

	internal static string GetDateTimeValue(string innerText, CultureInfo siteCulture)
	{
		if (!string.IsNullOrEmpty(innerText))
		{
			try
			{
				if (innerText.Contains('.'))
				{
					innerText = innerText.Substring(0, innerText.LastIndexOf('.')) + "Z";
				}
				DateTime dateTime = DateTime.ParseExact(innerText, "yyyy'-'MM'-'dd'T'HH':'mm':'ss'Z'", CultureInfo.InvariantCulture);
				if (dateTime != DateTime.MinValue)
				{
					if (HttpContext.Current != null)
					{
						SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
						innerText = SPUtility.FormatDate(contextWeb, dateTime, (SPDateFormat)1);
					}
					else
					{
						innerText = dateTime.ToString("d", siteCulture);
					}
				}
			}
			catch (ArgumentNullException ex)
			{
				ULS.SendTraceTag(1717974378u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "XMLBuilder::Could not create localized time string from {0} property: {1}", "write", ex.GetType());
			}
			catch (FormatException ex2)
			{
				ULS.SendTraceTag(1717974379u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "XMLBuilder::Could not create localized time string from {0} property: {1}", "write", ex2.GetType());
			}
		}
		else
		{
			innerText = " ";
		}
		return innerText;
	}

	private static string MakeValidXml(string xmlText)
	{
		char[] array = xmlText.ToCharArray();
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			char c = array[i];
			if (c != '\n' && c != '\r' && c != '\t' && (c < ' ' || c > '\ud7ff') && (c < '\ue000' || c > '\ufffd'))
			{
				array[i] = ' ';
			}
		}
		return new string(array);
	}
}
