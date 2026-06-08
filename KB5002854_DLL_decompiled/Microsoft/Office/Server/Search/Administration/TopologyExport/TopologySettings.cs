using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration.TopologyExport;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TopologySettings
{
	private const string XmlNamespace = "http://schemas.microsoft.com/office/2009/SearchTopology";

	private AdminTopologySettings adminTopology;

	private QueryTopologySettings queryTopology;

	private CrawlTopologySettings crawlTopology;

	private AnalyticsReportingStoreCollectionSettings analyticsReportingStoreCollection;

	private SearchSettingsTopologySettings searchSettingsTopology;

	private string applicationName;

	private Guid id;

	public AdminTopologySettings AdminTopology
	{
		get
		{
			if (adminTopology == null)
			{
				adminTopology = new AdminTopologySettings();
			}
			return adminTopology;
		}
	}

	public QueryTopologySettings QueryTopology
	{
		get
		{
			if (queryTopology == null)
			{
				queryTopology = new QueryTopologySettings();
			}
			return queryTopology;
		}
	}

	public CrawlTopologySettings CrawlTopology
	{
		get
		{
			if (crawlTopology == null)
			{
				crawlTopology = new CrawlTopologySettings();
			}
			return crawlTopology;
		}
	}

	public AnalyticsReportingStoreCollectionSettings AnalyticsReportingStoreCollection
	{
		get
		{
			if (analyticsReportingStoreCollection == null)
			{
				analyticsReportingStoreCollection = new AnalyticsReportingStoreCollectionSettings();
			}
			return analyticsReportingStoreCollection;
		}
	}

	public SearchSettingsTopologySettings SearchSettingsTopology
	{
		get
		{
			if (searchSettingsTopology == null)
			{
				searchSettingsTopology = new SearchSettingsTopologySettings();
			}
			return searchSettingsTopology;
		}
	}

	public string ApplicationName
	{
		get
		{
			return applicationName;
		}
		set
		{
			applicationName = value;
		}
	}

	public Guid Id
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

	public TopologySettings()
	{
	}

	public TopologySettings(XmlReader xmlReader)
	{
		ReadXml(xmlReader);
	}

	internal TopologySettings(XmlDocument xmlDocument)
	{
		ReadXml(xmlDocument);
	}

	public TopologySettings(string xmlData)
	{
		using XmlReader xmlReader = XmlReader.Create(new StringReader(xmlData));
		ReadXml(xmlReader);
	}

	private void ReadXml(XmlReader xmlReader)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(xmlReader);
		ReadXml(xmlDocument);
	}

	private void ReadXml(XmlDocument xmlDoc)
	{
		XmlNode xmlNode = xmlDoc["TopologySettings"];
		if (xmlNode == null)
		{
			throw TopologySettingsFormatException.MissingTag("TopologySettings", xmlDoc);
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDoc.NameTable);
		xmlNamespaceManager.AddNamespace("t", "http://schemas.microsoft.com/office/2009/SearchTopology");
		FromXml(xmlNode, xmlNamespaceManager);
	}

	internal TopologySettings(SearchServiceApplication searchApp)
		: this(searchApp, TopologySelection.Active)
	{
		InitAllComponentsToBeValid();
	}

	private void InitAllComponentsToBeValid()
	{
		AdminTopology.AdminDatabase.IsValid = true;
		AdminTopology.AdminDatabase.State = TopologyComponentState.NoChanges;
		SearchSettingsTopology.Database.State = TopologyComponentState.NoChanges;
		foreach (CrawlStoreSettings crawlStore in CrawlTopology.CrawlStores)
		{
			crawlStore.Database.IsValid = true;
			crawlStore.Database.State = TopologyComponentState.NoChanges;
		}
		foreach (LinksStoreSettings linksStore in CrawlTopology.LinksStores)
		{
			linksStore.Database.IsValid = true;
			linksStore.Database.State = TopologyComponentState.NoChanges;
		}
		foreach (CrawlComponentSettings crawlComponent in CrawlTopology.CrawlComponents)
		{
			crawlComponent.IsValid = true;
			crawlComponent.State = TopologyComponentState.NoChanges;
		}
		foreach (PropertyStoreSettings propertyStore in QueryTopology.PropertyStores)
		{
			propertyStore.Database.IsValid = true;
			propertyStore.Database.State = TopologyComponentState.NoChanges;
		}
		foreach (QueryPartitionSettings partition in QueryTopology.Partitions)
		{
			partition.PropertyStore.Database.IsValid = true;
			partition.PropertyStore.Database.State = TopologyComponentState.NoChanges;
			foreach (QueryComponentSettings queryComponent in partition.QueryComponents)
			{
				queryComponent.IsValid = true;
				queryComponent.State = TopologyComponentState.NoChanges;
			}
		}
		foreach (AnalyticsReportingStoreSettings analyticsReportingStore in AnalyticsReportingStoreCollection.AnalyticsReportingStores)
		{
			analyticsReportingStore.Database.IsValid = true;
			analyticsReportingStore.Database.State = TopologyComponentState.NoChanges;
		}
	}

	internal TopologySettings(SearchServiceApplication searchApp, TopologySelection topologySelection)
	{
		ApplicationName = searchApp.ApplicationName;
		Id = ((SPPersistedObject)searchApp).Id;
		AdminTopology.CopyFrom(searchApp, topologySelection);
		if ((SPPersistedObject)(object)searchApp.SearchSettingsDatabase != (SPPersistedObject)null && SearchAdminUtils.IsSpo())
		{
			SearchSettingsTopology.CopyFrom(searchApp, topologySelection);
			SearchSettingsTopology.Database.IsValid = true;
		}
		else
		{
			SearchSettingsTopology.Database.IsValid = false;
		}
		CrawlTopology.CopyFrom(searchApp, topologySelection);
		AnalyticsReportingStoreCollection.CopyFrom(searchApp, topologySelection);
	}

	public string ToXml(TopologySettingsXmlOptions options)
	{
		StringWriter stringWriter = new StringWriter();
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		xmlTextWriter.Formatting = Formatting.Indented;
		xmlTextWriter.Indentation = 4;
		ToXml(xmlTextWriter, options);
		return stringWriter.ToString();
	}

	public void ToXml(XmlWriter xmlWriter, TopologySettingsXmlOptions options)
	{
		xmlWriter.WriteStartDocument();
		xmlWriter.WriteStartElement("TopologySettings", "http://schemas.microsoft.com/office/2009/SearchTopology");
		WriteXml(xmlWriter, options);
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndDocument();
		xmlWriter.Close();
	}

	internal void FromXml(XmlNode xmlNode, XmlNamespaceManager nsmgr)
	{
		XmlNode xmlNode2 = xmlNode["ApplicationId"];
		if (xmlNode2 != null)
		{
			ApplicationName = xmlNode2.InnerText;
		}
		XmlNode xmlNode3 = xmlNode["ObjectId"];
		if (xmlNode3 != null)
		{
			Id = new Guid(xmlNode3.InnerText);
		}
		XmlNode xmlNode4 = xmlNode["AdminTopology"];
		if (xmlNode4 == null)
		{
			throw TopologySettingsFormatException.MissingTag("AdminTopology", xmlNode);
		}
		AdminTopology.FromXml(xmlNode4);
		XmlNode xmlNode5 = xmlNode["QueryTopology"];
		if (xmlNode5 == null)
		{
			throw TopologySettingsFormatException.MissingTag("QueryTopology", xmlNode);
		}
		QueryTopology.FromXml(xmlNode5, nsmgr);
		XmlNode xmlNode6 = xmlNode["CrawlTopology"];
		if (xmlNode6 == null)
		{
			throw TopologySettingsFormatException.MissingTag("CrawlTopology", xmlNode);
		}
		CrawlTopology.FromXml(xmlNode6, nsmgr);
		if (SearchAdminUtils.IsSpo())
		{
			XmlNode xmlNode7 = xmlNode["SearchSettingsTopology"];
			if (xmlNode7 == null)
			{
				throw TopologySettingsFormatException.MissingTag("SearchSettingsTopology", xmlNode);
			}
			SearchSettingsTopology.FromXml(xmlNode7);
		}
	}

	internal void WriteXml(XmlWriter writer, TopologySettingsXmlOptions options)
	{
		writer.WriteElementString("ApplicationId", ApplicationName);
		writer.WriteElementString("ObjectId", Id.ToString());
		writer.WriteStartElement("AdminTopology");
		AdminTopology.WriteXml(writer, options);
		writer.WriteEndElement();
		writer.WriteStartElement("QueryTopology");
		QueryTopology.WriteXml(writer, options);
		writer.WriteEndElement();
		writer.WriteStartElement("CrawlTopology");
		CrawlTopology.WriteXml(writer, options);
		writer.WriteEndElement();
		if (SearchAdminUtils.IsSpo())
		{
			writer.WriteStartElement("SearchSettingsTopology");
			SearchSettingsTopology.WriteXml(writer, options);
			writer.WriteEndElement();
		}
	}

	public void Validate()
	{
		QueryTopology.Validate();
		CrawlTopology.Validate();
	}
}
