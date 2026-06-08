using System.Text;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.Internal.UI.Pulse;

internal class CardsQuery : PulseQuery
{
	private readonly bool externalContentEnabled;

	private readonly bool homeFeedBoardsTidbitsEnabled;

	internal CardsQuery(SPSite site, QueryResultControl resultControl)
		: base(site, resultControl)
	{
		base.ManagedProperties = new string[34]
		{
			"Author", "AuthorOwsUser", "ContentClass", "ContentTypeId", "Created", "DefaultEncodingURL", "DocId", "DocumentPreviewMetadata", "Edges", "EditorOwsUser",
			"FileExtension", "FileType", "HitHighlightedProperties", "HitHighlightedSummary", "LastModifiedTime", "ListID", "ListItemID", "MediaDuration", "OriginalPath", "Path",
			"PictureThumbnailURL", "PrivacyIndicator", "Rank", "SPWebUrl", "SecondaryFileExtension", "ServerRedirectedURL", "ServerRedirectedPreviewURL", "siteID", "SitePath", "SiteTitle",
			"Title", "ViewCountLifetime", "uniqueID", "webID"
		};
		externalContentEnabled = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebExternalContent);
		homeFeedBoardsTidbitsEnabled = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebBoardsTidbits);
		base.QueryTemplate = BuildQueryTemplateString();
		base.RowLimit = 36;
	}

	internal string BuildQueryTemplateString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("((NOT (HideFromDelve:True OR OnHold:True)) AND (");
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebFallbackCards))
		{
			stringBuilder.Append("NOT (Title:OneNote_DeletedPages OR Title:OneNote_RecycleBin OR ");
			stringBuilder.Append("ContentClass:STS_ListItem_Categories OR ContentClass:STS_ListItem_852 OR SecondaryFileExtension:onetoc2 OR ContentType:Folder OR ContentClass:STS_ListItem_Tasks OR ContentClass:STS_ListItem_GenericList OR FileExtension:url OR ContentClass:STS_ListItem_544 OR ContentClass:STS_List_DocumentLibrary)");
			if (Me.IsMobile && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebFallbackCards))
			{
				stringBuilder.Append(" AND (NOT ContentTypeId:0x010100F3754F12A9B6490D9622A01FE9D8F012*)");
			}
		}
		else
		{
			stringBuilder.Append("FileExtension:doc OR FileExtension:docx OR FileExtension:ppt OR FileExtension:pptx OR FileExtension:xls OR FileExtension:xlsx OR FileExtension:pdf");
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebStoryCards))
			{
				stringBuilder.Append(" OR ContentTypeId:0x010100DA3A7E6E3DB34DFF8FDEDE1F4EBAF95D*");
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebVideoCards))
			{
				stringBuilder.Append(" OR ContentTypeId:0x010100F3754F12A9B6490D9622A01FE9D8F012*");
			}
			if (externalContentEnabled)
			{
				stringBuilder.Append(" OR contentclass:ExternalLink");
			}
		}
		stringBuilder.Append("))");
		return stringBuilder.ToString();
	}

	protected override string GetGraphQuery()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"and(actor(me,action:{1021}),actor(me,or(action:{1021},action:{1036},action:{1037},action:{1039},action:{1052}");
		if (externalContentEnabled)
		{
			stringBuilder.Append($",action:{1048}");
		}
		if (homeFeedBoardsTidbitsEnabled)
		{
			stringBuilder.Append($",action:{1056}");
		}
		stringBuilder.Append(")))");
		return stringBuilder.ToString();
	}

	protected override string GetRankingModel()
	{
		return $"action:{1021},weight:1,edgeFunc:weight,mergeFunc:max";
	}
}
