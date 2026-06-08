using System.Xml;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration.TopologyExport;

public sealed class SearchSettingsTopologySettings
{
	private DatabaseSettings searchSettingsDatabaseSettings;

	public DatabaseSettings Database
	{
		get
		{
			if (searchSettingsDatabaseSettings == null)
			{
				searchSettingsDatabaseSettings = new DatabaseSettings();
			}
			return searchSettingsDatabaseSettings;
		}
	}

	internal void CopyFrom(SearchServiceApplication searchApp, TopologySelection topologySelection)
	{
		if ((SPPersistedObject)(object)searchApp.SearchSettingsDatabase != (SPPersistedObject)null)
		{
			Database.CopyFrom((SPDatabase)(object)searchApp.SearchSettingsDatabase);
		}
	}

	internal void FromXml(XmlNode xmlNode)
	{
		XmlNode xmlNode2 = xmlNode["SearchSettingsDatabase"];
		if (xmlNode2 != null)
		{
			Database.FromXml(xmlNode2);
		}
	}

	internal void WriteXml(XmlWriter writer, TopologySettingsXmlOptions options)
	{
		if (Database.IsValid)
		{
			writer.WriteStartElement("SearchSettingsDatabase");
			Database.WriteXml(writer, options);
			writer.WriteEndElement();
		}
	}
}
