using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveEmbed.DataModel;

namespace Microsoft.Office.Server.Search.DelveEmbed.DataAccess.SharePoint;

internal class SharePointSearchResult
{
	private const string SharePointStoryContentTypeId = "0x010100DA3A7E6E3DB34DFF8FDEDE1F4EBAF95D";

	private const string SharePointVideoContentTypeId = "0x010100F3754F12A9B6490D9622A01FE9D8F012";

	private static readonly HashSet<string> NonSupportedContentClassForOEmbed = new HashSet<string> { "STS_ListItem_Categories", "STS_ListItem_852", "STS_ListItem_Tasks", "STS_ListItem_GenericList", "STS_ListItem_544", "STS_List_DocumentLibrary" };

	private static readonly Regex GetRootUriRegex = new Regex("^(.+/)[^/]+$");

	private readonly DataTable resultsTable;

	private string sharePointRootUri;

	public string VideoPlayerUrlTemplate { get; set; }

	public SharePointSearchResult(DataTable resultsTable)
	{
		this.resultsTable = resultsTable;
	}

	public IList<EmbedItem> ParseEmbedItems()
	{
		if (resultsTable == null)
		{
			return new EmbedItem[0];
		}
		IList<EmbedItem> list = new List<EmbedItem>();
		foreach (DataRow item in resultsTable.Rows.Cast<DataRow>())
		{
			EmbedItem embedItem = CreateEmbedItemFromSearchRow(item);
			if (embedItem != null)
			{
				list.Add(embedItem);
			}
		}
		return list;
	}

	internal void SetSharePointRootUri(DelveEmbedContext delveEmbedContext)
	{
		Uri sharePointServerUrl = delveEmbedContext.SharePointServerUrl;
		sharePointRootUri = string.Format(CultureInfo.InvariantCulture, "{0}://{1}", new object[2] { sharePointServerUrl.Scheme, sharePointServerUrl.Authority });
	}

	protected EmbedItem CreateEmbedItemFromSearchRow(object fields)
	{
		string stringValue = GetStringValue(fields, "ContentClass");
		string stringValue2 = GetStringValue(fields, "Title");
		string stringValue3 = GetStringValue(fields, "ContentType");
		string stringValue4 = GetStringValue(fields, "FileExtension");
		string stringValue5 = GetStringValue(fields, "SecondaryFileExtension");
		if (NonSupportedContentClassForOEmbed.Contains(stringValue) || stringValue5 == "onetoc2" || stringValue3 == "Folder" || stringValue4 == "url" || stringValue2 == "OneNote_DeletedPages" || stringValue2 == "OneNote_RecycleBin")
		{
			string text = "Delve Embed does not support the requested content.";
			ULS.SendTraceTag(8409794u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, text);
			throw new DelveEmbedException(DelveEmbedErrorCode.UnSupportedDelveEmbedContentRequested, text, HttpStatusCode.NotAcceptable);
		}
		string stringValue6 = GetStringValue(fields, "FileType");
		string stringValue7 = GetStringValue(fields, "SiteTitle");
		string stringValue8 = GetStringValue(fields, "ContentTypeId");
		ContentItemType contentItemType = GetContentItemType(stringValue, stringValue6, stringValue4, stringValue5, stringValue8);
		Uri rootUriWithoutExternalContent = GetRootUriWithoutExternalContent(ExtractFirstParsableUri(fields, "OriginalPath"), contentItemType);
		string uriString;
		try
		{
			uriString = ExtractRidrectUrlForContentItemAndValildate(fields, contentItemType);
		}
		catch (VideoNotAvailableForTheClientException)
		{
			return null;
		}
		EmbedItem embedItem = new EmbedItem();
		embedItem.DocVizRequestParameters = new DocVizParameters
		{
			GuidSite = GetStringValue(fields, "SiteId"),
			GuidWeb = GetStringValue(fields, "WebId"),
			GuidFile = GetStringValue(fields, "UniqueId"),
			DocId = GetLongValue(fields, "DocId").ToString(),
			MetadataToken = GetStringValue(fields, "DocumentPreviewMetadata")
		};
		embedItem.Counts = new ActivityCounts
		{
			Likes = (int)GetLongValue(fields, "LikeCountLifetime"),
			Views = (int)GetLongValue(fields, "ViewCountLifeTime")
		};
		embedItem.DocVizPreview = new Preview();
		embedItem.ItemType = contentItemType.ToString();
		embedItem.DocumentUrl = new Uri(uriString);
		embedItem.FileType = stringValue6;
		embedItem.Location = (DelveEmbedConstants.OneDriveUrlIdentifierRegex.Match(rootUriWithoutExternalContent.ToString()).Success ? string.Format(DelveEmbedContext.UserLocale, StringResourceManager.GetStringWithCultureInfo(LocStringId.DelveEmbedUsersOneDriveText, DelveEmbedContext.UserLocale), new object[1] { stringValue7 }) : stringValue7);
		embedItem.LocationUrl = rootUriWithoutExternalContent;
		embedItem.Summary = GetDescriptionForItem(stringValue5, fields);
		embedItem.Title = stringValue2;
		embedItem.FileExtension = stringValue4;
		embedItem.SecondaryFileExtension = stringValue5;
		return embedItem;
	}

	private static ContentItemType TypeFromProperty(string value)
	{
		if (value == null)
		{
			return ContentItemType.Other;
		}
		switch (value.ToLower())
		{
		case "xls":
		case "xlsx":
		case "xlsm":
			return ContentItemType.Excel;
		case "ppt":
		case "pptx":
		case "pptm":
			return ContentItemType.PowerPoint;
		case "doc":
		case "docx":
		case "docm":
			return ContentItemType.Word;
		case "pdf":
			return ContentItemType.Pdf;
		case "one":
		case "onepkg":
			return ContentItemType.OneNote;
		case "xsf":
		case "xsn":
			return ContentItemType.InfoPath;
		case "vsd":
		case "vsdx":
		case "vss":
		case "vst":
		case "vdx":
		case "vtx":
		case "vsx":
		case "vstx":
		case "vssm":
		case "vdw":
		case "vsdm":
		case "vssx":
		case "vstm":
		case "vsw":
			return ContentItemType.Visio;
		case "pub":
		case "puz":
			return ContentItemType.Publisher;
		case "mpp":
		case "mpt":
		case "mpd":
			return ContentItemType.Project;
		case "accdb":
		case "mdb":
		case "laccdb":
		case "snp":
		case "accdr":
		case "mde":
		case "accde":
		case "accdt":
		case "adp":
		case "mdt":
		case "mdw":
		case "mat":
		case "accda":
		case "mar":
		case "accdc":
		case "ade":
		case "mda":
		case "accdp":
		case "maf":
		case "mam":
		case "accdu":
		case "maq":
			return ContentItemType.Access;
		default:
			return ContentItemType.Other;
		}
	}

	private static Uri GetRootUriWithoutExternalContent(string address, ContentItemType itemType)
	{
		Match match = GetRootUriRegex.Match(address);
		if (!match.Success || itemType == ContentItemType.ExternalContent)
		{
			return null;
		}
		string text = match.Groups[1].Value;
		if (itemType == ContentItemType.Video)
		{
			text += "Thumbnails.aspx";
		}
		try
		{
			return new Uri(text);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8409795u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Error in creating URI. Exception:  '{0}'", ex.Message);
			return null;
		}
	}

	private long GetLongValue(object source, string propertyName, bool safeExtract = true)
	{
		DataRow dataRow = (DataRow)source;
		if (safeExtract && !dataRow.Table.Columns.Contains(propertyName))
		{
			return 0L;
		}
		long? num = dataRow.Field<long?>(propertyName);
		if (!num.HasValue)
		{
			return 0L;
		}
		return num.Value;
	}

	private string GetStringValue(object source, string propertyName, bool safeExtract = true)
	{
		DataRow dataRow = (DataRow)source;
		if (safeExtract && !dataRow.Table.Columns.Contains(propertyName))
		{
			return null;
		}
		return dataRow.Field<string>(propertyName);
	}

	private string GetDescriptionForItem(string secondaryFileExtension, object fields)
	{
		string stringValue = GetStringValue(fields, "HitHighlightedSummary");
		string text = ((secondaryFileExtension == "mp4") ? GetStringValue(fields, "Description") : null);
		if (string.IsNullOrWhiteSpace(text) && stringValue != null)
		{
			text = WebUtility.HtmlDecode(stringValue).Replace("<ddd/>", "…").Replace("<c0>", string.Empty)
				.Replace("</c0>", string.Empty)
				.Replace("\r", string.Empty)
				.Replace("\n", " ");
		}
		return text;
	}

	private string ExtractRidrectUrlForContentItemAndValildate(object fields, ContentItemType type)
	{
		string text = ExtractFirstParsableUri(fields, "ServerRedirectedURL", "DefaultEncodingURL");
		if (type == ContentItemType.Video)
		{
			if (string.IsNullOrEmpty(VideoPlayerUrlTemplate) || !"2".Equals(GetStringValue(fields, "VideoProcessingStatus")))
			{
				throw new VideoNotAvailableForTheClientException();
			}
			return string.Format(CultureInfo.InvariantCulture, VideoPlayerUrlTemplate, new object[1] { text });
		}
		return text;
	}

	private ContentItemType GetContentItemType(string contentClass, string fileType, string fileExtension, string secondaryFileExtension, string contentTypeId)
	{
		ContentItemType contentItemType = ContentItemType.Unknown;
		if (!string.IsNullOrEmpty(contentTypeId) && contentTypeId.StartsWith("0x010100DA3A7E6E3DB34DFF8FDEDE1F4EBAF95D", StringComparison.InvariantCultureIgnoreCase))
		{
			contentItemType = ContentItemType.Story;
		}
		else if (!string.IsNullOrEmpty(contentTypeId) && contentTypeId.StartsWith("0x010100F3754F12A9B6490D9622A01FE9D8F012", StringComparison.InvariantCultureIgnoreCase))
		{
			contentItemType = ContentItemType.Video;
		}
		else if (!string.IsNullOrEmpty(contentClass) && contentClass.Equals("externallink", StringComparison.InvariantCultureIgnoreCase))
		{
			contentItemType = ContentItemType.ExternalContent;
		}
		if (contentItemType == ContentItemType.Other || contentItemType == ContentItemType.Unknown)
		{
			contentItemType = TypeFromProperty(fileType ?? fileExtension ?? secondaryFileExtension);
		}
		return contentItemType;
	}

	private string ExtractFirstParsableUri(object fields, params string[] uriFieldNames)
	{
		foreach (string propertyName in uriFieldNames)
		{
			string stringValue = GetStringValue(fields, propertyName);
			string text = ParseIntoAbsoluteUri(stringValue);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		return null;
	}

	private string ParseIntoAbsoluteUri(string uri)
	{
		if (!string.IsNullOrEmpty(uri))
		{
			try
			{
				return new Uri(uri, UriKind.Absolute).AbsoluteUri;
			}
			catch (Exception)
			{
				try
				{
					return new Uri(sharePointRootUri + "/" + uri, UriKind.Absolute).AbsoluteUri;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(8409796u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Error creating URI from '{0}': {1}", uri, ex2.Message);
				}
			}
		}
		return null;
	}
}
