using System;
using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.Server.Search.Administration.TopologyExport;

public sealed class CrawlTopologySettings
{
	private List<CrawlStoreSettings> crawlStores;

	private List<LinksStoreSettings> linksStores;

	private List<CrawlComponentSettings> crawlComponents;

	public List<CrawlStoreSettings> CrawlStores
	{
		get
		{
			if (crawlStores == null)
			{
				crawlStores = new List<CrawlStoreSettings>();
			}
			return crawlStores;
		}
	}

	public List<LinksStoreSettings> LinksStores
	{
		get
		{
			if (linksStores == null)
			{
				linksStores = new List<LinksStoreSettings>();
			}
			return linksStores;
		}
	}

	public List<CrawlComponentSettings> CrawlComponents
	{
		get
		{
			if (crawlComponents == null)
			{
				crawlComponents = new List<CrawlComponentSettings>();
			}
			return crawlComponents;
		}
	}

	internal void CopyFrom(SearchServiceApplication searchApp, TopologySelection topologySelection)
	{
		Dictionary<Guid, CrawlStoreSettings> dictionary = new Dictionary<Guid, CrawlStoreSettings>();
		foreach (CrawlStore item in (IEnumerable<CrawlStore>)searchApp.CrawlStores)
		{
			CrawlStoreSettings crawlStoreSettings = new CrawlStoreSettings();
			crawlStoreSettings.CopyFrom(item);
			CrawlStores.Add(crawlStoreSettings);
			dictionary[item.Id] = crawlStoreSettings;
		}
		foreach (LinksStore item2 in (IEnumerable<LinksStore>)searchApp.LinksStores)
		{
			LinksStoreSettings linksStoreSettings = new LinksStoreSettings();
			linksStoreSettings.CopyFrom(item2);
			LinksStores.Add(linksStoreSettings);
		}
		foreach (CrawlComponent item3 in (IEnumerable<CrawlComponent>)searchApp.CrawlComponents)
		{
			CrawlComponentSettings crawlComponentSettings = new CrawlComponentSettings();
			crawlComponentSettings.CopyFrom(item3, topologySelection == TopologySelection.Active);
			CrawlComponents.Add(crawlComponentSettings);
		}
	}

	internal void FromXml(XmlNode xmlNode, XmlNamespaceManager nsmgr)
	{
		crawlStores = new List<CrawlStoreSettings>();
		foreach (XmlNode item in xmlNode.SelectNodes("./t:CrawlStores/t:CrawlStore", nsmgr))
		{
			CrawlStoreSettings crawlStoreSettings = new CrawlStoreSettings();
			crawlStoreSettings.FromXml(item);
			crawlStores.Add(crawlStoreSettings);
		}
		linksStores = new List<LinksStoreSettings>();
		foreach (XmlNode item2 in xmlNode.SelectNodes("./t:LinksStores/t:LinksStore", nsmgr))
		{
			LinksStoreSettings linksStoreSettings = new LinksStoreSettings();
			linksStoreSettings.FromXml(item2);
			linksStores.Add(linksStoreSettings);
		}
		crawlComponents = new List<CrawlComponentSettings>();
		foreach (XmlNode item3 in xmlNode.SelectNodes("./t:CrawlComponents/t:CrawlComponent", nsmgr))
		{
			CrawlComponentSettings crawlComponentSettings = new CrawlComponentSettings();
			crawlComponentSettings.FromXml(item3, crawlStores);
			crawlComponents.Add(crawlComponentSettings);
		}
	}

	internal void WriteXml(XmlWriter writer, TopologySettingsXmlOptions options)
	{
		writer.WriteStartElement("CrawlStores");
		foreach (CrawlStoreSettings crawlStore in CrawlStores)
		{
			writer.WriteStartElement("CrawlStore");
			crawlStore.WriteXml(writer, options);
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
		writer.WriteStartElement("LinksStores");
		foreach (LinksStoreSettings linksStore in LinksStores)
		{
			writer.WriteStartElement("LinksStore");
			linksStore.WriteXml(writer, options);
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
		writer.WriteStartElement("CrawlComponents");
		foreach (CrawlComponentSettings crawlComponent in CrawlComponents)
		{
			writer.WriteStartElement("CrawlComponent");
			crawlComponent.WriteXml(writer, options);
			writer.WriteEndElement();
		}
		writer.WriteEndElement();
	}

	internal void Validate()
	{
		if (CrawlComponents.Count == 0)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.CrawlComponentsAreNotCreated));
		}
	}
}
