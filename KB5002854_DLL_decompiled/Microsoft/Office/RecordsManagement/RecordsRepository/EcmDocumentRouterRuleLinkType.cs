namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class EcmDocumentRouterRuleLinkType : EcmDocumentRouterRuleString
{
	internal const string PublishingHTMLType = "HTML";

	internal const string PublishingImageType = "Image";

	internal const string PublishingLinkType = "Link";

	internal const string PublishingMediaDataType = "MediaFieldType";

	internal const string PublishingSummaryLinksType = "SummaryLinks";

	internal override SupportedOperators SupportedOperators => (SupportedOperators)93;
}
