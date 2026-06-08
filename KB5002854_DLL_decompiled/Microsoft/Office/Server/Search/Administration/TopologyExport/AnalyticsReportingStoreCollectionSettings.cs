using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.Server.Search.Administration.TopologyExport;

public sealed class AnalyticsReportingStoreCollectionSettings
{
	private List<AnalyticsReportingStoreSettings> analyticsReportingStores;

	public List<AnalyticsReportingStoreSettings> AnalyticsReportingStores
	{
		get
		{
			if (analyticsReportingStores == null)
			{
				analyticsReportingStores = new List<AnalyticsReportingStoreSettings>();
			}
			return analyticsReportingStores;
		}
	}

	internal void CopyFrom(SearchServiceApplication searchApp, TopologySelection topologySelection)
	{
		Dictionary<Guid, AnalyticsReportingStoreSettings> dictionary = new Dictionary<Guid, AnalyticsReportingStoreSettings>();
		foreach (AnalyticsReportingStore item in (IEnumerable<AnalyticsReportingStore>)searchApp.AnalyticsReportingStores)
		{
			AnalyticsReportingStoreSettings analyticsReportingStoreSettings = new AnalyticsReportingStoreSettings();
			analyticsReportingStoreSettings.CopyFrom(item);
			AnalyticsReportingStores.Add(analyticsReportingStoreSettings);
			dictionary[item.Id] = analyticsReportingStoreSettings;
		}
	}

	internal void FromXml(XmlNode xmlNode, XmlNamespaceManager nsmgr)
	{
		analyticsReportingStores = new List<AnalyticsReportingStoreSettings>();
		foreach (XmlNode item in xmlNode.SelectNodes("./t:AnalyticsReportingStores/t:AnalyticsReportingStore", nsmgr))
		{
			AnalyticsReportingStoreSettings analyticsReportingStoreSettings = new AnalyticsReportingStoreSettings();
			analyticsReportingStoreSettings.FromXml(item);
			analyticsReportingStores.Add(analyticsReportingStoreSettings);
		}
	}

	internal void WriteXml(XmlWriter writer, TopologySettingsXmlOptions options)
	{
		writer.WriteStartElement("AnalyticsReportingStores");
		foreach (AnalyticsReportingStoreSettings analyticsReportingStore in AnalyticsReportingStores)
		{
			writer.WriteStartElement("AnalyticsReportingStore");
			analyticsReportingStore.WriteXml(writer, options);
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
	}

	internal void Validate()
	{
	}
}
