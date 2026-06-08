using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Portability;

[DataContract]
internal class SearchConfigurationSettings
{
	private List<SearchQueryConfigurationSettings> searchQueryConfigurationSettings;

	private SearchSchemaConfigurationSettings searchSchemaConfigurationSettings;

	private SearchRankingModelConfigurationSettings searchRankingModelConfigurationSettings;

	private SearchSubscriptionSettingsConfigurationSettings searchSubscriptionSettingsConfigurationSettings;

	[DataMember]
	public List<SearchQueryConfigurationSettings> SearchQueryConfigurationSettings
	{
		get
		{
			return searchQueryConfigurationSettings;
		}
		set
		{
			searchQueryConfigurationSettings = value;
		}
	}

	[DataMember]
	public SearchSchemaConfigurationSettings SearchSchemaConfigurationSettings
	{
		get
		{
			return searchSchemaConfigurationSettings;
		}
		set
		{
			searchSchemaConfigurationSettings = value;
		}
	}

	[DataMember]
	public SearchRankingModelConfigurationSettings SearchRankingModelConfigurationSettings
	{
		get
		{
			return searchRankingModelConfigurationSettings;
		}
		set
		{
			searchRankingModelConfigurationSettings = value;
		}
	}

	[DataMember]
	public SearchSubscriptionSettingsConfigurationSettings SearchSubscriptionSettingsConfigurationSettings
	{
		get
		{
			return searchSubscriptionSettingsConfigurationSettings;
		}
		set
		{
			searchSubscriptionSettingsConfigurationSettings = value;
		}
	}

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		searchQueryConfigurationSettings = new List<SearchQueryConfigurationSettings>();
	}

	public SearchConfigurationSettings()
	{
	}

	public SearchConfigurationSettings(string Package)
		: this()
	{
		LoadFromXml(Package);
	}

	public string Serialize()
	{
		try
		{
			DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(SearchConfigurationSettings));
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			dataContractSerializer.WriteObject(xmlTextWriter, this);
			xmlTextWriter.Close();
			return stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2110044u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exception in SearchConfigurationSettings:Serialize(). {0}", ex.ToString());
			throw;
		}
	}

	private void LoadFromXml(string package)
	{
		try
		{
			if (!string.IsNullOrEmpty(package))
			{
				DataContractSerializer dataContractSerializer = new DataContractSerializer(typeof(SearchConfigurationSettings));
				XmlReader xmlReader = XmlReader.Create(new StringReader(package));
				SearchConfigurationSettings searchConfigurationSettings = (SearchConfigurationSettings)dataContractSerializer.ReadObject(xmlReader, verifyObjectName: true);
				SearchQueryConfigurationSettings = searchConfigurationSettings.SearchQueryConfigurationSettings;
				SearchSchemaConfigurationSettings = searchConfigurationSettings.SearchSchemaConfigurationSettings;
				SearchRankingModelConfigurationSettings = searchConfigurationSettings.SearchRankingModelConfigurationSettings;
				SearchSubscriptionSettingsConfigurationSettings = searchConfigurationSettings.SearchSubscriptionSettingsConfigurationSettings;
				xmlReader.Close();
				return;
			}
			ULS.SendTraceTag(2110045u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchConfigurationSettings:LoadFromXml(). Package is empty.");
			throw new ArgumentException("Search configuration file is null or empty");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2110046u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exception in SearchConfigurationSettings:LoadFromXml(). {0}", ex.ToString());
			throw;
		}
	}
}
