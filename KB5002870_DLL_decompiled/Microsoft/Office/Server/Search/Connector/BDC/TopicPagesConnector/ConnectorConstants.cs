using System;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

internal static class ConnectorConstants
{
	internal const string OfficeChild = "LINK.OFFICECHILD";

	internal const string NoIndexName = "ROBOTS";

	internal const string NoIndexValue = "NoIndex";

	internal const string WebID = "ows_WebId";

	internal const string SeoPriorityAutoCrawledProperty = "ows_q_NMBR_TermSitemapPriority";

	internal const string SeoSitemapChangeFrequencyAutoCrawledProperty = "ows_q_CHCS_TermSitemapChangeFrequency";

	internal const string SeoBrowserTitleAutoCrawledProperty = "ows_q_TEXT_SeoBrowserTitle";

	internal const string SeoKeyWordsAutoCrawledProperty = "ows_q_TEXT_SeoKeywords";

	internal const string SeoDescriptionAutoCrawledProperty = "ows_q_TEXT_SeoMetaDescription";

	internal const string SeoPropertyRobotsNoIndexAutoCrawledProperty = "ows_RobotsNoIndex";

	internal const string SeoBrowserTitleForFurlTitleProperty = "TermTitle";

	internal static Guid OfficeChildPropertySetGuid = new Guid("{C82BF597-B831-11D0-B733-00AA00A1EBD2}");

	internal static Guid PropertySetGuidForNoIndex = new Guid("{d1b5d3f0-c0b3-11cf-9a92-00a0c908dbf1}");

	internal static Guid AutoCreateManagedPropertiesGuid = new Guid("ED280121-B677-4E2A-8FBC-0D9E2325B0A2");

	internal static Guid SEORobotsPropertiesGuid = new Guid("00130329-0000-0130-C000-000000131346");
}
