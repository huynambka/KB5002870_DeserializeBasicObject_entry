using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal sealed class SPUserSolutionWebPartData
{
	internal class WebPartItem
	{
		private XmlElement m_webPartElement;

		private XmlNamespaceManager m_namespaceManager;

		internal string Description => GetWebPartFilePropertyValue("Description");

		internal string Title => GetWebPartFilePropertyValue("Title");

		internal string Name => GetWebPartFilePropertyValue("WebPartName");

		internal Guid FeatureId
		{
			get
			{
				Guid result = Guid.Empty;
				string webPartFilePropertyValue = GetWebPartFilePropertyValue("FeatureId");
				if (string.IsNullOrEmpty(webPartFilePropertyValue) || !Guid.TryParse(webPartFilePropertyValue, out result))
				{
					ULS.SendTraceTag(2412953u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Invalid value for WebPartData featureId. {0} ", webPartFilePropertyValue);
				}
				return result;
			}
		}

		internal WebPartItem(XmlElement webpartElement, XmlNamespaceManager namespaceManager)
		{
			m_webPartElement = webpartElement;
			m_namespaceManager = namespaceManager;
		}

		internal string GetWebPartFile()
		{
			return "<webParts>" + m_webPartElement.OuterXml.ToString() + "</webParts>";
		}

		private string GetWebPartFilePropertyValue(string propName)
		{
			string result = null;
			XmlNode xmlNode = m_webPartElement.SelectSingleNode("wpv3:data/wpv3:properties/wpv3:property[@name='" + propName + "']", m_namespaceManager);
			if (xmlNode != null)
			{
				result = xmlNode.InnerText.ToString();
			}
			return result;
		}
	}

	internal class TileData
	{
		private XmlElement m_tileDataElement;

		private XmlNamespaceManager m_namespaceManager;

		internal string StartPage => GetPropertyValue("StartPage");

		internal string TileUrl => GetPropertyValue("TileUrl");

		internal string Description => GetPropertyValue("Description");

		internal string Title => GetPropertyValue("Title");

		internal string DefaultWidth => GetPropertyValue("DefaultWidth");

		internal string DefaultHeight => GetPropertyValue("DefaultHeight");

		internal TileData(XmlNamespaceManager namespaceManager, XmlElement element)
		{
			m_namespaceManager = namespaceManager;
			m_tileDataElement = element;
		}

		private string GetPropertyValue(string propName)
		{
			return m_tileDataElement.SelectSingleNode("sp:" + propName, m_namespaceManager)?.InnerText.ToString();
		}
	}

	private XmlDocument m_webPartDataXml;

	private XmlNamespaceManager m_xmlnsManager;

	private TileData m_tileData;

	internal SPUserSolutionWebPartData()
	{
		Initialize(null);
	}

	internal SPUserSolutionWebPartData(byte[] webPartData)
	{
		if (webPartData == null)
		{
			throw new ArgumentNullException("webPartData");
		}
		Initialize(webPartData);
	}

	private void Initialize(byte[] webPartData)
	{
		m_webPartDataXml = new XmlDocument();
		if (webPartData != null)
		{
			using XmlReader reader = XmlReader.Create(new MemoryStream(webPartData));
			m_webPartDataXml.Load(reader);
		}
		else
		{
			m_webPartDataXml.LoadXml("<WebPartData xmlns=\"http://schemas.microsoft.com/sharepoint/\"></WebPartData>");
		}
		m_xmlnsManager = new XmlNamespaceManager(m_webPartDataXml.NameTable);
		m_xmlnsManager.AddNamespace("wpv3", "http://schemas.microsoft.com/WebPart/v3");
		m_xmlnsManager.AddNamespace("sp", "http://schemas.microsoft.com/sharepoint/");
	}

	internal byte[] GetWebPartDataXml()
	{
		byte[] result = null;
		if (m_webPartDataXml != null && m_webPartDataXml.DocumentElement.ChildNodes.Count > 0)
		{
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			result = uTF8Encoding.GetBytes(m_webPartDataXml.DocumentElement.OuterXml);
		}
		return result;
	}

	internal void SetTileProperties(List<KeyValuePair<string, string>> properties)
	{
		if (m_webPartDataXml.DocumentElement.SelectSingleNode("sp:TileData", m_xmlnsManager) is XmlElement oldChild)
		{
			m_webPartDataXml.DocumentElement.RemoveChild(oldChild);
		}
		if (properties == null || properties.Count <= 0)
		{
			return;
		}
		XmlElement xmlElement = m_webPartDataXml.CreateElement("TileData", "http://schemas.microsoft.com/sharepoint/");
		m_webPartDataXml.DocumentElement.AppendChild(xmlElement);
		foreach (KeyValuePair<string, string> property in properties)
		{
			XmlElement xmlElement2 = m_webPartDataXml.CreateElement(property.Key, "http://schemas.microsoft.com/sharepoint/");
			xmlElement2.InnerText = property.Value;
			xmlElement.AppendChild(xmlElement2);
		}
	}

	internal void AddWebPartImportFile(string webPartFileXml)
	{
		XmlElement xmlElement = m_webPartDataXml.DocumentElement.SelectSingleNode("sp:webParts", m_xmlnsManager) as XmlElement;
		if (xmlElement == null)
		{
			xmlElement = m_webPartDataXml.CreateElement("webParts", "http://schemas.microsoft.com/sharepoint/");
			m_webPartDataXml.DocumentElement.AppendChild(xmlElement);
		}
		XmlDocumentFragment xmlDocumentFragment = m_webPartDataXml.CreateDocumentFragment();
		xmlDocumentFragment.InnerXml = webPartFileXml;
		xmlElement.AppendChild(xmlDocumentFragment);
	}

	internal TileData GetTileData()
	{
		XmlElement xmlElement = m_webPartDataXml.DocumentElement.SelectSingleNode("sp:TileData", m_xmlnsManager) as XmlElement;
		if (m_tileData == null && xmlElement != null)
		{
			m_tileData = new TileData(m_xmlnsManager, xmlElement);
		}
		return m_tileData;
	}

	internal List<WebPartItem> GetWebPartItems()
	{
		List<WebPartItem> list = null;
		XmlNodeList xmlNodeList = m_webPartDataXml.DocumentElement.SelectNodes("sp:webParts/wpv3:webPart", m_xmlnsManager);
		if (xmlNodeList != null)
		{
			list = new List<WebPartItem>();
			foreach (XmlNode item in xmlNodeList)
			{
				if (item is XmlElement webpartElement)
				{
					list.Add(new WebPartItem(webpartElement, m_xmlnsManager));
				}
			}
		}
		return list;
	}
}
