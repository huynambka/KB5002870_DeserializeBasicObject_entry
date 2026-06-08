using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SearchFeaturesUtility
{
	internal const string SearchEnhancedFeatureUrl = "SRCH_ENH_FTR_URL";

	internal const string SearchCenterUrlProperty = "SearchCenterUrl";

	internal const string PagesDocLibProperty = "DocLib";

	internal const string DefaultSearchNameSpace = "http://schemas.microsoft.com/searchserver/";

	public static void SetRootWebPropertyForSearchCenterUrl(SPSite site, string searchCenterUrl, string docLibName)
	{
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb.AllProperties["SRCH_ENH_FTR_URL"] == null && searchCenterUrl != null)
		{
			searchCenterUrl = CommonUtility.ExpandUrlTokens(searchCenterUrl, site.ServerRelativeUrl, rootWeb.ServerRelativeUrl, new CultureInfo(Convert.ToInt32(site.RootWeb.Language)).Name);
			if (docLibName != null)
			{
				searchCenterUrl = SPUrlUtility.CombineUrl(searchCenterUrl, docLibName);
			}
			rootWeb.AllProperties["SRCH_ENH_FTR_URL"] = searchCenterUrl;
			rootWeb.Update();
		}
	}

	public static string ConcatUrls(string firstPart, string secondPart)
	{
		ConfirmNotNull(firstPart, "firstPart");
		ConfirmNotNull(secondPart, "secondPart");
		if (firstPart.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			if (secondPart.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				firstPart = firstPart.TrimEnd('/');
			}
			return firstPart + secondPart;
		}
		if (secondPart.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			return firstPart + secondPart;
		}
		return firstPart + "/" + secondPart;
	}

	public static string ConcatFilePaths(string firstPart, string secondPart)
	{
		ConfirmNotNull(firstPart, "firstPart");
		ConfirmNotNull(secondPart, "secondPart");
		if (firstPart.EndsWith("\\", StringComparison.OrdinalIgnoreCase))
		{
			if (secondPart.StartsWith("\\", StringComparison.OrdinalIgnoreCase))
			{
				firstPart = firstPart.TrimEnd('\\');
			}
			return firstPart + secondPart;
		}
		if (secondPart.StartsWith("\\", StringComparison.OrdinalIgnoreCase))
		{
			return firstPart + secondPart;
		}
		return firstPart + "\\" + secondPart;
	}

	public static void ConfirmNotNull(object value, string parameterName)
	{
		if (value == null)
		{
			throw new ArgumentNullException(parameterName);
		}
	}

	public static void ConfirmNotNullOrEmpty(string value, string parameterName)
	{
		if (string.IsNullOrEmpty(value))
		{
			throw new ArgumentException(StringResourceManager.GetString("ParamNotNullOrEmpty"), parameterName);
		}
	}

	private static void XsdValidationCallBack(object sender, ValidationEventArgs evtargs)
	{
		if (evtargs != null)
		{
			if (evtargs.Exception != null)
			{
				throw evtargs.Exception;
			}
			throw new NotImplementedException(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString("InvalidSearchXSD"), new object[2] { "template\\xml\\search.xsd", evtargs.Message }));
		}
	}

	internal static void XsdValidateXml(string pathXmlFile, string pathXsdFile, string tagExpectedRootNode, ValidationEventHandler xsdValEventHandler)
	{
		ConfirmNotNullOrEmpty(pathXmlFile, "pathXmlFile");
		ConfirmNotNullOrEmpty(pathXsdFile, "pathXsdFile");
		ULS.SendTraceTag(1954178923u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Trying to validate XML file '{0}' using using XSD schema '{1}'.", pathXmlFile, pathXsdFile);
		XmlSchemaSet xmlSchemaSet = new XmlSchemaSet();
		xmlSchemaSet.ValidationEventHandler += XsdValidationCallBack;
		xmlSchemaSet.Add(null, pathXsdFile);
		ULS.SendTraceTag(1954178925u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Creating XmlReaderSettings...");
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.Schemas = xmlSchemaSet;
		xmlReaderSettings.ValidationEventHandler += xsdValEventHandler;
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		bool flag = false;
		if (string.IsNullOrEmpty(tagExpectedRootNode))
		{
			ULS.SendTraceTag(1954178926u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Will check to ensure root node is '{0}'.", tagExpectedRootNode);
			flag = true;
		}
		XmlTextReader xmlTextReader = null;
		XmlReader xmlReader = null;
		try
		{
			ULS.SendTraceTag(1954178927u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Creating XmlReader...");
			xmlTextReader = new XmlTextReader(pathXmlFile);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlReader = XmlReader.Create(xmlTextReader, xmlReaderSettings);
			ConfirmNotNull(xmlReader, "valrdr");
			ULS.SendTraceTag(1954178928u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Starting validation...");
			while (xmlReader.Read())
			{
				if (xmlReader.IsStartElement() && !flag)
				{
					string text = "http://schemas.microsoft.com/searchserver/:" + tagExpectedRootNode;
					string namespaceURI = xmlReader.NamespaceURI;
					namespaceURI = ((!string.IsNullOrEmpty(namespaceURI)) ? (namespaceURI + ":" + xmlReader.Name) : xmlReader.Name);
					if (namespaceURI != text)
					{
						throw new ArgumentException(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString("RequiredXmlRootTagMismatch"), new object[3] { text, pathXmlFile, namespaceURI }));
					}
					flag = true;
				}
			}
		}
		catch (XmlException ex)
		{
			ULS.SendTraceTag(1954178929u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "XML file '{0}' failed to load due to invalid XML", new object[1] { pathXmlFile }) + ": " + ex.Message);
			throw;
		}
		catch (XmlSchemaException ex2)
		{
			ULS.SendTraceTag(1954178930u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "XML file '{0}' has failed XSD validation using schema '{1}'", new object[2] { pathXmlFile, pathXsdFile }) + ": " + ex2.Message);
			throw;
		}
		finally
		{
			xmlTextReader?.Close();
			xmlReader?.Close();
		}
	}

	internal static T GetReceiverInstance<T>(string assemblyName, string typeName) where T : class
	{
		ConfirmNotNullOrEmpty(assemblyName, "assemblyName");
		ConfirmNotNullOrEmpty(typeName, "typeName");
		Assembly assembly = null;
		Type type = null;
		ULS.SendTraceTag(1954178931u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Loading receriver assembly {0}...", assemblyName);
		assembly = Assembly.Load(assemblyName);
		T val = null;
		try
		{
			ULS.SendTraceTag(1954178932u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Getting receiver type {0}...", typeName);
			type = assembly.GetType(typeName);
			ULS.SendTraceTag(1954178933u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Creating receiver type instance...");
			val = (T)Activator.CreateInstance(type);
			ConfirmNotNull(val, "returnObject");
			ULS.SendTraceTag(1954178934u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Receiver type instance created successfully.");
			return val;
		}
		catch
		{
			throw;
		}
	}
}
