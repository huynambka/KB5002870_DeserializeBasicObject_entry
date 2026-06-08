using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Xml;

namespace Microsoft.AnalysisServices.Common;

public static class LocaleManager
{
	private static CultureInfo currentUICulture;

	private static string UI_CULTURE_FILE_NAME;

	private static string FORMAT_CULTURE_FILE_NAME;

	private static string UI_CULTURE_PATH;

	private static string UI_CULTURE_LIST;

	private static string FORMAT_CULTURE_PATH;

	public static CultureInfo CurrentUICulture
	{
		get
		{
			return currentUICulture;
		}
		set
		{
			if (value.LCID == 9242)
			{
				currentUICulture = CultureInfo.GetCultureInfo(2074);
			}
			else
			{
				currentUICulture = value;
			}
		}
	}

	static LocaleManager()
	{
		UI_CULTURE_FILE_NAME = "UICultureLocale.xml";
		FORMAT_CULTURE_FILE_NAME = "FormatCultureLocale.xml";
		UI_CULTURE_PATH = "//LCIDs/LCID[@value='{0}']";
		UI_CULTURE_LIST = "//LCIDs/LCID";
		FORMAT_CULTURE_PATH = "//LCIDs/LCID[@lcid='{0}']";
		CurrentUICulture = CultureInfo.CurrentUICulture;
	}

	public static string GetCollation(CultureInfo culture)
	{
		return GetDefaultCollation(FORMAT_CULTURE_FILE_NAME, FORMAT_CULTURE_PATH, Convert.ToString(culture.LCID, CultureInfo.InvariantCulture));
	}

	public static List<int> GetSupportedLanguageList()
	{
		List<int> list = new List<int>();
		string embeddedResourceContent = GetEmbeddedResourceContent(UI_CULTURE_FILE_NAME);
		if (string.IsNullOrEmpty(embeddedResourceContent))
		{
			return list;
		}
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(embeddedResourceContent);
		}
		catch (XmlException)
		{
			return list;
		}
		try
		{
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes(UI_CULTURE_LIST);
			if (xmlNodeList == null || xmlNodeList.Count == 0)
			{
				return list;
			}
			foreach (XmlNode item in xmlNodeList)
			{
				if (int.TryParse(item.Attributes["value"].Value, out var result))
				{
					list.Add(result);
				}
			}
			return list;
		}
		catch (XmlException)
		{
			return list;
		}
	}

	public static bool IsSupportedUICulture(CultureInfo culture)
	{
		return IsValueFound(UI_CULTURE_FILE_NAME, UI_CULTURE_PATH, Convert.ToString(culture.LCID, CultureInfo.InvariantCulture));
	}

	private static bool IsValueFound(string fileName, string xPath, string value)
	{
		string embeddedResourceContent = GetEmbeddedResourceContent(fileName);
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(embeddedResourceContent);
		}
		catch (XmlException)
		{
		}
		try
		{
			string xpath = string.Format(CultureInfo.InvariantCulture, xPath, value);
			XmlNode xmlNode = xmlDocument.SelectSingleNode(xpath);
			if (xmlNode == null)
			{
				return false;
			}
			return true;
		}
		catch (XmlException)
		{
		}
		return false;
	}

	private static string GetEmbeddedResourceContent(string resourceFileName)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string name = string.Format(CultureInfo.InvariantCulture, "{0}.Utils.{1}", executingAssembly.GetName().Name, resourceFileName);
		using StreamReader streamReader = new StreamReader(executingAssembly.GetManifestResourceStream(name));
		return streamReader.ReadToEnd();
	}

	private static string GetDefaultCollation(string fileName, string xPath, string value)
	{
		string embeddedResourceContent = GetEmbeddedResourceContent(fileName);
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			xmlDocument.LoadXml(embeddedResourceContent);
		}
		catch (XmlException)
		{
		}
		try
		{
			string xpath = string.Format(CultureInfo.InvariantCulture, xPath, value);
			XmlNode xmlNode = xmlDocument.SelectSingleNode(xpath);
			if (xmlNode != null)
			{
				return xmlNode.Attributes["Collation"].Value;
			}
			return "Latin1_General_CI_AS";
		}
		catch (XmlException)
		{
		}
		return "Latin1_General_CI_AS";
	}
}
