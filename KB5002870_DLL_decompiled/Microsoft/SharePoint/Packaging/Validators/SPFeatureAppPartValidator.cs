using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging.Validators;

internal class SPFeatureAppPartValidator : IAppPartValidator
{
	private static string s_customactionXPath = "Elements:CustomAction";

	private static string s_urlActionXPath = "descendant::*[name()='UrlAction']";

	private static string s_commandUIHandlerXPath = "descendant::*[name()='CommandUIHandler']";

	public bool IsValid(SPAppPart appPart, out string[] validationErrors)
	{
		SPFeatureAppPart sPFeatureAppPart = appPart as SPFeatureAppPart;
		List<string> list = new List<string>();
		if (sPFeatureAppPart.HasElementManifests())
		{
			string directoryName = Path.GetDirectoryName(sPFeatureAppPart.FeatureFile.Uri.OriginalString);
			foreach (PackagePart elementManifest in sPFeatureAppPart.ElementManifests)
			{
				string directoryName2 = Path.GetDirectoryName(elementManifest.Uri.OriginalString);
				if (!directoryName2.StartsWith(directoryName, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(2154766u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Element.Xml is not in the same folder or subfolder of the Feature.xml file. Element: {0}, Feature: {1}.", elementManifest.Uri.OriginalString, sPFeatureAppPart.PathUri.OriginalString);
					list.Add(SPResource.GetString("FeatureElementNotUnderFeaturesPath"));
				}
				ValidateIndividualElements(elementManifest, list);
			}
		}
		if (list.Count > 0)
		{
			validationErrors = list.ToArray();
			return false;
		}
		validationErrors = null;
		return true;
	}

	private void ValidateIndividualElements(PackagePart appPart, List<string> errors)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
		XmlDocument xmlDocument = new XmlDocument();
		using XmlReader reader = XmlReader.Create(appPart.GetStream(), xmlReaderSettings);
		xmlDocument.Load(reader);
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("Elements", "http://schemas.microsoft.com/sharepoint/");
		XmlNodeList xmlNodeList = xmlDocument.DocumentElement.SelectNodes(s_customactionXPath, xmlNamespaceManager);
		foreach (XmlNode item in xmlNodeList)
		{
			if (!(item is XmlElement xmlElement))
			{
				continue;
			}
			XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode(s_urlActionXPath);
			if (xmlElement2 != null)
			{
				string text = SPUtility.XmlGetAttrVal(xmlElement2, "Url");
				if (text != null)
				{
					ValidateCustomActionUrl(text, errors);
				}
			}
			XmlNodeList xmlNodeList2 = xmlElement.SelectNodes(s_commandUIHandlerXPath);
			foreach (XmlNode item2 in xmlNodeList2)
			{
				if (item2 is XmlElement xn)
				{
					string text2 = SPUtility.XmlGetAttrVal(xn, "CommandAction");
					if (text2 != null)
					{
						ValidateCustomActionUrl(text2, errors);
					}
				}
			}
		}
	}

	private void ValidateCustomActionUrl(string url, List<string> errors)
	{
		if (!SPTenantAppUtils.IsAppLaunchUrlPrefixValid(url))
		{
			string format = SPResource.GetString("IllegalCustomActionUrl");
			errors.Add(string.Format(CultureInfo.CurrentUICulture, format, new object[1] { url }));
		}
	}
}
