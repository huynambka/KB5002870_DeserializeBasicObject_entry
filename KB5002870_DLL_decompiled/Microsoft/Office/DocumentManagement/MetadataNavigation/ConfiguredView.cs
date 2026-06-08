using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

internal sealed class ConfiguredView : ICustomXmlSerializable
{
	private Guid m_viewId;

	private string m_cachedName;

	private string m_cachedUrl;

	private int m_index;

	internal Guid ViewId => m_viewId;

	internal string CachedName => m_cachedName;

	public string CachedUrl => m_cachedUrl;

	internal int Index
	{
		get
		{
			return m_index;
		}
		set
		{
			m_index = value;
		}
	}

	public bool IsSupportedType => true;

	internal ConfiguredView(XmlNode xmlNode)
	{
		PopulateFromXmlNode(xmlNode);
	}

	internal ConfiguredView(SPView spView, int index)
	{
		m_viewId = spView.ID;
		m_cachedName = spView.Title;
		m_cachedUrl = spView.Url;
		m_index = index;
	}

	public void PopulateFromXmlNode(XmlNode xmlNodeData)
	{
		XmlAttributeCollection attributes = xmlNodeData.Attributes;
		XmlAttribute xmlAttribute = xmlNodeData.Attributes["ViewId"];
		XmlAttribute xmlAttribute2 = xmlNodeData.Attributes["CachedName"];
		XmlAttribute xmlAttribute3 = xmlNodeData.Attributes["Index"];
		if (xmlNodeData.Name != "View" || xmlAttribute == null || xmlAttribute2 == null || xmlAttribute3 == null)
		{
			throw new ArgumentOutOfRangeException("xmlNodeData");
		}
		m_viewId = new Guid(xmlAttribute.Value);
		m_cachedName = xmlAttribute2.Value;
		m_index = int.Parse(xmlAttribute3.Value, CultureInfo.InvariantCulture);
		XmlAttribute xmlAttribute4 = attributes["CachedUrl"];
		if (xmlAttribute4 != null)
		{
			m_cachedUrl = xmlAttribute4.Value;
		}
	}

	public void WriteStorageXml(XmlWriter xmlWriter)
	{
		xmlWriter.WriteStartElement("View");
		xmlWriter.WriteAttributeString("ViewId", ViewId.ToString());
		xmlWriter.WriteAttributeString("CachedName", CachedName);
		xmlWriter.WriteAttributeString("Index", Index.ToString(CultureInfo.InvariantCulture));
		xmlWriter.WriteAttributeString("CachedUrl", m_cachedUrl);
		xmlWriter.WriteEndElement();
	}
}
