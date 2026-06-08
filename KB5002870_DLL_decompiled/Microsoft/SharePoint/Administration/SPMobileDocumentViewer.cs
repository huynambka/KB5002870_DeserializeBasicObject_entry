using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileDocumentViewer
{
	private const string TAG_MobileDocViewer = "MobileDocViewer";

	private const string TAG_BrowserCondition = "BrowserCondition";

	private const string TAG_Override = "Override";

	private const string ATTR_Name = "Name";

	private const string ATTR_FeatureId = "FeatureId";

	private const string ATTR_QueryId = "QueryId";

	private const string ATTR_AppendSourceUrl = "AppendSourceUrl";

	private const string ATTR_Id = "Id";

	private const string ATTR_Value = "Value";

	private const string ATTR_FilePath = "FilePath";

	private const string DocumentViewSetting = "mdocview.xml";

	private const string ExtraDocumentViewSettings = "mdocview_*.xml";

	private string m_fileExtension = string.Empty;

	private Guid m_featureId = Guid.Empty;

	private string m_queryId = string.Empty;

	private bool m_appendSourceUrl;

	private string m_filePath = string.Empty;

	internal string QueryId => m_queryId;

	internal bool AppendSourceUrl => m_appendSourceUrl;

	internal string FilePath => m_filePath;

	internal string FileExtension => m_fileExtension;

	public Guid FeatureId => m_featureId;

	internal static string GetValue(XmlNode node, string name)
	{
		string result = null;
		if (node == null || string.IsNullOrEmpty(name))
		{
			return result;
		}
		try
		{
			result = node.Attributes[name].Value;
		}
		catch (NullReferenceException)
		{
		}
		return result;
	}

	internal static void TryToUpdateValue(XmlNode node, string name, ref string inputToUpdate)
	{
		string value = GetValue(node, name);
		if (value != null)
		{
			inputToUpdate = value;
		}
	}

	public SPMobileDocumentViewer(string fileExtension, string filePath, string featureId, string queryid, string appendsourceurl)
	{
		if (fileExtension == null)
		{
			throw new ArgumentNullException("fileExtension");
		}
		if (filePath == null)
		{
			throw new ArgumentNullException("filePath");
		}
		m_fileExtension = fileExtension.ToUpper(CultureInfo.InvariantCulture);
		m_featureId = (string.IsNullOrEmpty(featureId) ? Guid.Empty : new Guid(featureId));
		m_queryId = queryid;
		m_filePath = filePath;
		if (!bool.TryParse(appendsourceurl, out m_appendSourceUrl))
		{
			m_appendSourceUrl = false;
		}
	}

	internal static bool ReadMobileRedirectionSetting(string filepath, ref Dictionary<string, SPMobileDocumentViewer> mobileViewers)
	{
		if (string.IsNullOrEmpty(filepath) || mobileViewers == null)
		{
			return false;
		}
		XmlDocument xmlDocument = LoadMobileDocViewerXml(filepath);
		foreach (XmlNode item in xmlDocument.DocumentElement)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			string text5 = null;
			if (item == null || item.Attributes == null || item.Attributes.Count <= 0 || !(item.Name == "MobileDocViewer"))
			{
				continue;
			}
			text = GetValue(item, "Name");
			text5 = GetValue(item, "FilePath");
			text2 = GetValue(item, "FeatureId");
			text3 = GetValue(item, "QueryId");
			text4 = GetValue(item, "AppendSourceUrl");
			foreach (XmlNode childNode in item.ChildNodes)
			{
				if (childNode == null || !(childNode.Name == "BrowserCondition"))
				{
					continue;
				}
				string value = GetValue(childNode, "Id");
				string value2 = GetValue(childNode, "Value");
				if (string.IsNullOrEmpty(value) || value2 == null)
				{
					continue;
				}
				HttpBrowserCapabilities httpBrowserCapabilities = ((HttpContext.Current != null) ? HttpContext.Current.Request : null)?.Browser;
				if (httpBrowserCapabilities != null)
				{
					string str = httpBrowserCapabilities[value];
					if (!SPUtility.StsCompareStrings(value2, str))
					{
						continue;
					}
				}
				XmlNode firstChild = childNode.FirstChild;
				if (firstChild != null && firstChild.Name == "Override")
				{
					TryToUpdateValue(firstChild, "QueryId", ref text3);
					TryToUpdateValue(firstChild, "AppendSourceUrl", ref text4);
					TryToUpdateValue(firstChild, "FilePath", ref text5);
				}
			}
			SPMobileDocumentViewer value3 = new SPMobileDocumentViewer(text, text5, text2, text3, text4);
			try
			{
				mobileViewers.Add(text, value3);
			}
			catch (ArgumentException)
			{
				if (mobileViewers.Remove(text))
				{
					mobileViewers.Add(text, value3);
				}
			}
		}
		return true;
	}

	internal static bool TryToReadMoreMobileRedirectionSetting(string extrafiledirectory, string extrafilenames, ref Dictionary<string, SPMobileDocumentViewer> mobileViewers)
	{
		if (string.IsNullOrEmpty(extrafiledirectory) || string.IsNullOrEmpty(extrafilenames) || mobileViewers == null)
		{
			return false;
		}
		string[] files = Directory.GetFiles(extrafiledirectory, extrafilenames);
		string[] array = files;
		foreach (string filepath in array)
		{
			ReadMobileRedirectionSetting(filepath, ref mobileViewers);
		}
		return true;
	}

	internal static Dictionary<string, SPMobileDocumentViewer> InitializePluggableMobileViewers()
	{
		Dictionary<string, SPMobileDocumentViewer> mobileViewers = new Dictionary<string, SPMobileDocumentViewer>(StringComparer.OrdinalIgnoreCase);
		string filepath = SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH) + "\\mdocview.xml";
		ReadMobileRedirectionSetting(filepath, ref mobileViewers);
		string rootSetupPath = SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH);
		TryToReadMoreMobileRedirectionSetting(rootSetupPath, "mdocview_*.xml", ref mobileViewers);
		return mobileViewers;
	}

	private static XmlDocument LoadMobileDocViewerXml(string filepath)
	{
		XmlDocument xd = new XmlDocument();
		SecurityContext.RunAsProcess(delegate
		{
			using FileStream inStream = File.OpenRead(filepath);
			xd.Load(inStream);
		});
		return xd;
	}
}
