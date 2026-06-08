using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.Office.Server.Search.Administration.TopologyExport;

public sealed class QueryPartitionSettings
{
	private int id = -1;

	private List<QueryComponentSettings> queryComponents;

	private PropertyStoreSettings propertyStore;

	public int UniqueID
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	public List<QueryComponentSettings> QueryComponents
	{
		get
		{
			if (queryComponents == null)
			{
				queryComponents = new List<QueryComponentSettings>();
			}
			return queryComponents;
		}
	}

	public PropertyStoreSettings PropertyStore
	{
		get
		{
			return propertyStore;
		}
		set
		{
			propertyStore = value;
		}
	}

	internal void FromXml(XmlNode xmlNode, List<PropertyStoreSettings> propertyStores, XmlNamespaceManager nsmgr)
	{
		queryComponents = new List<QueryComponentSettings>();
		foreach (XmlNode item in xmlNode.SelectNodes("./t:QueryComponents/t:QueryComponent", nsmgr))
		{
			QueryComponentSettings queryComponentSettings = new QueryComponentSettings();
			queryComponentSettings.FromXml(item);
			queryComponents.Add(queryComponentSettings);
		}
		XmlNode xmlNode3 = xmlNode["UniqueID"];
		if (xmlNode3 != null && !string.IsNullOrEmpty(xmlNode3.InnerText))
		{
			try
			{
				if (!int.TryParse(xmlNode3.InnerText, NumberStyles.Integer, CultureInfo.InvariantCulture, out id))
				{
					id = -1;
				}
			}
			catch (FormatException ex)
			{
				throw new TopologySettingsFormatException(ex.Message);
			}
		}
		XmlNode xmlNode4 = xmlNode["PropertyStore"];
		if (xmlNode4 == null)
		{
			throw TopologySettingsFormatException.MissingTag("PropertyStore", xmlNode);
		}
		string innerText = xmlNode4.InnerText;
		bool flag = false;
		foreach (PropertyStoreSettings propertyStore in propertyStores)
		{
			if (propertyStore.Id == innerText)
			{
				flag = true;
				PropertyStore = propertyStore;
				break;
			}
		}
		if (!flag)
		{
			string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.TopologySettings_InvalidPropertyStoreId), new object[1] { innerText });
			throw new TopologySettingsFormatException(message);
		}
	}

	internal void WriteXml(XmlWriter writer, TopologySettingsXmlOptions options)
	{
		writer.WriteStartElement("QueryComponents");
		foreach (QueryComponentSettings queryComponent in QueryComponents)
		{
			writer.WriteStartElement("QueryComponent");
			queryComponent.WriteXml(writer, options);
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
		if (PropertyStore != null)
		{
			writer.WriteElementString("PropertyStore", PropertyStore.Id);
		}
		if ((options & TopologySettingsXmlOptions.WriteForTopolgyUI) > TopologySettingsXmlOptions.None)
		{
			writer.WriteElementString("UniqueID", UniqueID.ToString(CultureInfo.InvariantCulture));
		}
	}
}
