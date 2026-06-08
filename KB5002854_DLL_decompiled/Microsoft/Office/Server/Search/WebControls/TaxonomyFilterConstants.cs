namespace Microsoft.Office.Server.Search.WebControls;

internal class TaxonomyFilterConstants
{
	internal const string MetadataRetrievableProperty = "ows_MetadataFacetInfo";

	private const string FastMetadataRetrievableProperty = "owsmetadatafacetinfo";

	internal const string SocialTagRetrievableProperty = "popularsocialtags";

	internal const string MetadataColumnFilterName = "Managed Metadata Columns";

	internal const string KeywordSocialTagFilterName = "Tags";

	internal const string AllTagsProperty = "owstaxIdMetadataAllTagsInfo";

	internal const string FastAllTagsProperty = "owstaxidmetadataalltagsinfo";

	internal const string SocialTagProperty = "socialtagId";

	internal const string FastSocialTagProperty = "socialtagid";

	internal const string MetadataSearchPrefix = "owstaxId";

	internal const string FastMetadataSearchPrefix = "owstaxid";

	internal const string ContextCachedListViewFieldFilterOpsPropName = "MOSS_CachedListViewFieldFilterOps";

	internal const string AssociateTermSets = "AssociateTermSets";

	internal const string EscapedDisplayName = "EscapedDisplayName";

	internal const string FilterIdPrefix = "Metadata";

	internal const string FilterPatternFormat = "{0}[:=]#?0?[0-9a-fA-F]{{8}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{4}}-[0-9a-fA-F]{{12}}(:\"[^\"]*\")?";

	internal const string FastFilterPatternFormat = "{0}[:=][0-9a-zA-Z]+=*";

	internal const string FilterRegex = "owstaxId\"?(?<filter>[^=\"]+)\"?=#0?(?<guid>[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12})(:\"(?<label>[^\"]*)\")?";

	internal const string SocialFilterRegex = "socialtagId=(?<guid>[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12})";

	internal const string MetadataRefinementValuePrefix = "#";

	internal const string MetadataRefinementValueAllTagsPrefix = "#0";

	internal static string GetMetadataRetrievableProperty(TaxonomyFilterGenerator filterGen)
	{
		if (!filterGen.IsFastSearch)
		{
			return "ows_MetadataFacetInfo";
		}
		return "owsmetadatafacetinfo";
	}
}
