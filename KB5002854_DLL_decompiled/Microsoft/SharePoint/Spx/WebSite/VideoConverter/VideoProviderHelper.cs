using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Spx.WebSite.Controls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.VideoConverter;

public static class VideoProviderHelper
{
	private static VideoProvider[] videoProviders;

	public static VideoProvider[] VideoProviders
	{
		get
		{
			if (videoProviders == null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(HttpContext.Current.Server.MapPath("/" + SPUtility.ContextLayoutsFolder + "/wh/Editor/VideoProvidersB2.xml")))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				videoProviders = ReadXmlVideoProviders(xmlDocument);
			}
			return videoProviders;
		}
	}

	public static VideoProvider VideoProviderFromXml(XmlNode providerNode)
	{
		if (providerNode == null)
		{
			throw new ArgumentNullException("providerNode");
		}
		string text = NodeText(providerNode.SelectSingleNode("serviceName"));
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentException("Provider serviceName cannot be empty");
		}
		string text2 = NodeText(providerNode.SelectSingleNode("id"));
		if (string.IsNullOrEmpty(text2))
		{
			throw new ArgumentException("Provider id cannot be empty");
		}
		string text3 = NodeText(providerNode.SelectSingleNode("embedFormat"));
		if (string.IsNullOrEmpty(text3))
		{
			throw new ArgumentException("Provider embedFormat cannot be empty");
		}
		text3 = text3.Replace("{market}", CultureInfo.CurrentUICulture.Name);
		string text4 = NodeText(providerNode.SelectSingleNode("editorFormat"));
		text4 = text4.Replace("{market}", CultureInfo.CurrentUICulture.Name);
		XmlNode xmlNode = providerNode.SelectSingleNode("embedPatterns");
		if (xmlNode == null)
		{
			throw new ArgumentException("Provider embedPatterns cannot be empty");
		}
		XmlNodeList xmlNodeList = xmlNode.SelectNodes("pattern");
		if (xmlNodeList.Count == 0)
		{
			throw new ArgumentException("Provider pattern cannot be empty");
		}
		EmbedPattern[] array = new EmbedPattern[xmlNodeList.Count];
		int num = 0;
		foreach (XmlNode item in xmlNodeList)
		{
			string value = item.Attributes["name"].Value;
			string pattern = NodeText(item);
			array[num++] = new EmbedPattern(value, pattern);
		}
		string text5 = NodeText(providerNode.SelectSingleNode("urlFormat"));
		if (string.IsNullOrEmpty(text5))
		{
			throw new ArgumentException("Provider urlFormat cannot be empty");
		}
		XmlNode xmlNode3 = providerNode.SelectSingleNode("urlPattern");
		string text6 = NodeText(xmlNode3);
		if (string.IsNullOrEmpty(text6))
		{
			throw new ArgumentException("Provider urlPattern cannot be empty");
		}
		bool urlConvertError = false;
		if (xmlNode3.Attributes["error"] != null)
		{
			urlConvertError = ToBool(xmlNode3.Attributes["error"].Value, defaultValue: false);
		}
		XmlNode xmlNode4 = providerNode.SelectSingleNode("size");
		if (xmlNode4 == null)
		{
			throw new ArgumentException("Provider size cannot be empty");
		}
		int width = int.Parse(NodeText(xmlNode4.SelectSingleNode("width")), CultureInfo.InvariantCulture);
		int height = int.Parse(NodeText(xmlNode4.SelectSingleNode("height")), CultureInfo.InvariantCulture);
		XmlNode node = providerNode.SelectSingleNode("backgroundColor");
		string useBackgroundColor = NodeText(node);
		XmlNode xmlNode5 = providerNode.SelectSingleNode("urlAtomPattern");
		string urlAtomPattern = string.Empty;
		if (xmlNode5 != null)
		{
			urlAtomPattern = NodeText(xmlNode5);
		}
		XmlNode xmlNode6 = providerNode.SelectSingleNode("urlAtomFormat");
		string urlAtomFormat = string.Empty;
		if (xmlNode6 != null)
		{
			urlAtomFormat = NodeText(xmlNode6);
		}
		XmlNode node2 = providerNode.SelectSingleNode("appServiceId");
		string appId = NodeText(node2);
		XmlNode xmlNode7 = providerNode.SelectSingleNode("publishPingUrl");
		string[] array2 = null;
		if (xmlNode7 != null)
		{
			int num2 = Convert.ToInt32(xmlNode7.Attributes["start"].Value, CultureInfo.InvariantCulture);
			int num3 = Convert.ToInt32(xmlNode7.Attributes["end"].Value, CultureInfo.InvariantCulture);
			array2 = new string[num3 - num2 + 1];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = NodeText(xmlNode7).Replace("{i}", (i + num2).ToString(CultureInfo.InvariantCulture));
			}
		}
		return new VideoProvider(text, text2, text3, text4, text5, array, text6, urlConvertError, width, height, useBackgroundColor, appId, array2, urlAtomPattern, urlAtomFormat);
	}

	private static VideoProvider[] ReadXmlVideoProviders(XmlDocument providersDocument)
	{
		XmlNode xmlNode = providersDocument.SelectSingleNode("//videoProviders");
		if (xmlNode == null)
		{
			throw new WebSiteException("Invalid videoProviders.xml file detected");
		}
		List<VideoProvider> list = new List<VideoProvider>();
		XmlNodeList xmlNodeList = providersDocument.SelectNodes("//videoProviders/provider");
		foreach (XmlNode item2 in xmlNodeList)
		{
			VideoProvider item = VideoProviderFromXml(item2);
			list.Add(item);
		}
		return list.ToArray();
	}

	private static bool ToBool(string boolValue, bool defaultValue)
	{
		if (boolValue != null)
		{
			switch (boolValue.Trim().ToUpperInvariant())
			{
			case "YES":
			case "TRUE":
			case "1":
				return true;
			case "NO":
			case "FALSE":
			case "0":
				return false;
			}
		}
		return defaultValue;
	}

	private static string NodeText(XmlNode node)
	{
		if (node != null)
		{
			return node.InnerText.Trim();
		}
		return string.Empty;
	}
}
