using System;
using System.IO;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Taxonomy;

internal sealed class PartitionSettings
{
	internal Uri hubUri;

	internal bool isSyndicationErrorReportEnabled = true;

	internal Guid termStoreId = Guid.Empty;

	internal bool isSearchNotified;

	internal TaxonomyReplicationParameters taxonomyReplicationParameters;

	internal static int DefaultCacheCheckInterval = 10;

	internal static int DefaultCacheChannelSize = 3;

	internal static string XmlAttributeContentTypeSyndicationHub = "HubUri";

	internal static string XmlAttributeIsSyndicationErrorReportEnabled = "RptOn";

	internal static string XmlAttributeCacheCheckInterval = "CacheSec";

	internal static string XmlAttributeMaxChannelCache = "MaxChan";

	internal static string XmlAttributeTermStoreId = "TSId";

	internal static string XmlAttributeIsSearchNotified = "SearchNotified";

	internal static string XmlAttributeTaxonomyReplicatoinParameter = "TaxonomyReplicationParameters";

	internal static string XmlElementMetadataSettings = "MetadataSettings";

	internal int cacheCheckIntervalInSeconds = DefaultCacheCheckInterval;

	internal int maxChannelCacheSize = DefaultCacheChannelSize;

	internal static bool IsTaxonomyReplicationParametersKillSwitchActivated => SPKillSwitch.IsActivated(new Guid("7E928C68-3D3D-40D0-B6A7-973A3A368164"), "12/5/2016", "SOX_TaxonomyReplicationParameters");

	internal PartitionSettings(Guid termStoreId, Uri hubUri, bool isSyndicationErrorReportEnabled, string cacheCheckIntervalInSecondsObject, string maxChannelCacheSizeObject, bool isSearchNotified)
		: this(termStoreId, hubUri, isSyndicationErrorReportEnabled, cacheCheckIntervalInSecondsObject, maxChannelCacheSizeObject)
	{
		this.isSearchNotified = isSearchNotified;
	}

	internal PartitionSettings(Guid termStoreId, Uri hubUri, bool isSyndicationErrorReportEnabled, string cacheCheckIntervalInSecondsObject, string maxChannelCacheSizeObject)
	{
		this.termStoreId = termStoreId;
		this.hubUri = hubUri;
		this.isSyndicationErrorReportEnabled = isSyndicationErrorReportEnabled;
		if (!string.IsNullOrEmpty(cacheCheckIntervalInSecondsObject))
		{
			cacheCheckIntervalInSeconds = XmlConvert.ToInt32(cacheCheckIntervalInSecondsObject);
		}
		if (!string.IsNullOrEmpty(maxChannelCacheSizeObject))
		{
			maxChannelCacheSize = XmlConvert.ToInt32(maxChannelCacheSizeObject);
		}
	}

	internal string GenerateServiceSettingsXml()
	{
		return GenerateServiceSettingsXml(termStoreId, (hubUri != null) ? hubUri.ToString() : null, isSyndicationErrorReportEnabled, cacheCheckIntervalInSeconds, maxChannelCacheSize, isSearchNotified, taxonomyReplicationParameters);
	}

	internal static string GenerateServiceSettingsXml(string hubUri, bool isSyndicationErrorReportEnabled, bool isSearchNotified, TaxonomyReplicationParameters taxonomyReplicationParameters)
	{
		return GenerateServiceSettingsXml(Guid.NewGuid(), hubUri, isSyndicationErrorReportEnabled, DefaultCacheCheckInterval, DefaultCacheChannelSize, isSearchNotified, taxonomyReplicationParameters);
	}

	internal static string GenerateServiceSettingsXml(Guid termStoreId, string hubUri, bool isSyndicationErrorReportEnabled, int cacheCheckInterval, int maxChannelsToCache, bool isSearchNotified, TaxonomyReplicationParameters taxonomyReplicationParameters)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = null;
		using XmlWriter xmlWriter = XmlWriter.Create(stringBuilder);
		xmlWriter.WriteStartElement(XmlElementMetadataSettings);
		xmlWriter.WriteAttributeString(XmlAttributeTermStoreId, XmlConvert.ToString(termStoreId));
		xmlWriter.WriteAttributeString(XmlAttributeIsSyndicationErrorReportEnabled, XmlConvert.ToString(isSyndicationErrorReportEnabled));
		xmlWriter.WriteAttributeString(XmlAttributeContentTypeSyndicationHub, HttpUtility.HtmlEncode(hubUri));
		xmlWriter.WriteAttributeString(XmlAttributeCacheCheckInterval, XmlConvert.ToString(cacheCheckInterval));
		xmlWriter.WriteAttributeString(XmlAttributeMaxChannelCache, XmlConvert.ToString(maxChannelsToCache));
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyDeterministicSearchTermSetProvisioning))
		{
			xmlWriter.WriteAttributeString(XmlAttributeIsSearchNotified, XmlConvert.ToString(isSearchNotified));
		}
		if (!IsTaxonomyReplicationParametersKillSwitchActivated && taxonomyReplicationParameters != null)
		{
			xmlWriter.WriteAttributeString(XmlAttributeTaxonomyReplicatoinParameter, taxonomyReplicationParameters.ToString());
		}
		xmlWriter.WriteEndElement();
		xmlWriter.Flush();
		return stringBuilder.ToString();
	}

	internal static PartitionSettings DeserializeServiceSettings(string settingsXml)
	{
		PartitionSettings partitionSettings = null;
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(settingsXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			XmlReaderSettings settings = new XmlReaderSettings();
			using XmlReader xmlReader = XmlReader.Create(xmlTextReader, settings);
			if (xmlReader.Read() && xmlReader.IsStartElement() && xmlReader.Name == XmlElementMetadataSettings)
			{
				string text = HttpUtility.HtmlDecode(xmlReader.GetAttribute(XmlAttributeContentTypeSyndicationHub));
				Uri uri = null;
				if (!string.IsNullOrEmpty(text))
				{
					uri = new Uri(text);
				}
				partitionSettings = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TaxonomyDeterministicSearchTermSetProvisioning)) ? new PartitionSettings(XmlConvert.ToGuid(xmlReader.GetAttribute(XmlAttributeTermStoreId)), uri, XmlConvert.ToBoolean(xmlReader.GetAttribute(XmlAttributeIsSyndicationErrorReportEnabled)), xmlReader.GetAttribute(XmlAttributeCacheCheckInterval), xmlReader.GetAttribute(XmlAttributeMaxChannelCache)) : new PartitionSettings(XmlConvert.ToGuid(xmlReader.GetAttribute(XmlAttributeTermStoreId)), uri, XmlConvert.ToBoolean(xmlReader.GetAttribute(XmlAttributeIsSyndicationErrorReportEnabled)), xmlReader.GetAttribute(XmlAttributeCacheCheckInterval), xmlReader.GetAttribute(XmlAttributeMaxChannelCache), XmlConvert.ToBoolean(xmlReader.GetAttribute(XmlAttributeIsSearchNotified) ?? "false")));
				if (!IsTaxonomyReplicationParametersKillSwitchActivated)
				{
					string attribute = xmlReader.GetAttribute(XmlAttributeTaxonomyReplicatoinParameter);
					if (!string.IsNullOrWhiteSpace(attribute))
					{
						partitionSettings.taxonomyReplicationParameters = TaxonomyReplicationParameters.FromString(attribute);
					}
				}
			}
		}
		return partitionSettings;
	}
}
