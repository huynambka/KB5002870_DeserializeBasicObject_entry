using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes;
using Microsoft.Office.Server.Search.DelveApi.DataModel.InternalTypes.OfficeGraph;
using Microsoft.Office.Server.Search.DelveApi.Utils;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Exchange;

internal sealed class OfficeGraphResultMapper
{
	private readonly DocumentPreviewProvider previewProvider;

	public OfficeGraphResultMapper(DocumentPreviewProvider previewProvider)
	{
		this.previewProvider = previewProvider;
	}

	public IList<ContentItem> MapResults(IList<OfficeGraphItem> officeGraphItems, string[] extraProperties)
	{
		List<ContentItem> list = new List<ContentItem>(officeGraphItems.Count);
		foreach (OfficeGraphItem officeGraphItem in officeGraphItems)
		{
			List<OfficeGraphItem> list2 = new List<OfficeGraphItem>();
			list2.Add(officeGraphItem);
			List<OfficeGraphItem> list3 = list2;
			if (officeGraphItem.Extensions != null)
			{
				list3.AddRange(officeGraphItem.Extensions);
			}
			ContentItem contentItem = MapExtensions(list3, extraProperties);
			if (contentItem != null)
			{
				list.Add(contentItem);
			}
		}
		return list;
	}

	private ContentItem MapExtensions(IList<OfficeGraphItem> extensions, string[] extraProperties)
	{
		OfficeGraphFileItemExtension officeGraphFileItemExtension = extensions.OfType<OfficeGraphFileItemExtension>().FirstOrDefault();
		OfficeGraphSharePointFileExtension officeGraphSharePointFileExtension = extensions.OfType<OfficeGraphSharePointFileExtension>().FirstOrDefault();
		OfficeGraphVisualizationExtension officeGraphVisualizationExtension = extensions.OfType<OfficeGraphVisualizationExtension>().FirstOrDefault();
		OfficeGraphDocumentExtension officeGraphDocumentExtension = extensions.OfType<OfficeGraphDocumentExtension>().FirstOrDefault();
		ContentItem contentItem = new ContentItem();
		if (extraProperties != null && extraProperties.Any())
		{
			contentItem.Properties = new List<ContentItemProperty>();
		}
		string siteId = null;
		string webId = null;
		string uniqueId = null;
		string text = null;
		string documentType = null;
		string contentTypeId = null;
		if (officeGraphFileItemExtension != null)
		{
			contentItem.ItemType = MapItemType(officeGraphFileItemExtension.FileType);
			contentItem.Address = officeGraphFileItemExtension.FilePath;
			documentType = officeGraphFileItemExtension.FileExtension;
			AddExtraPropertyIfrequested("SecondaryFileExtension", officeGraphFileItemExtension.FileExtension, extraProperties, contentItem);
			AddExtraPropertyIfrequested("FileType", officeGraphFileItemExtension.FileType, extraProperties, contentItem);
			AddExtraPropertyIfrequested("FileExtension", officeGraphFileItemExtension.FileExtension, extraProperties, contentItem);
			AddExtraPropertyIfrequested("Path", officeGraphFileItemExtension.FilePath, extraProperties, contentItem);
		}
		if (officeGraphSharePointFileExtension != null)
		{
			contentItem.ItemSource = ContentItemSource.SharePoint;
			contentItem.DocId = officeGraphSharePointFileExtension.DocId;
			contentItem.RedirectAddress = officeGraphSharePointFileExtension.ServerRedirectedUrl;
			contentItem.MediaDuration = TimeSpan.FromSeconds(officeGraphSharePointFileExtension.MediaDuration);
			string sitePath = officeGraphSharePointFileExtension.SitePath;
			if (string.IsNullOrEmpty(sitePath))
			{
				Uri rootUri = MiddleTierUtils.GetRootUri(contentItem);
				if (rootUri != null)
				{
					contentItem.SiteAddress = rootUri.AbsoluteUri;
				}
			}
			else
			{
				contentItem.SiteAddress = sitePath;
			}
			siteId = officeGraphSharePointFileExtension.SiteId;
			webId = officeGraphSharePointFileExtension.WebId;
			uniqueId = officeGraphSharePointFileExtension.UniqueId;
			contentTypeId = officeGraphSharePointFileExtension.ContentTypeId;
			AddExtraPropertyIfrequested("AuthorOwsUser", "Test User", extraProperties, contentItem);
			AddExtraPropertyIfrequested("ContentTypeId", officeGraphSharePointFileExtension.ContentTypeId, extraProperties, contentItem);
			AddExtraPropertyIfrequested("Author", "Test User", extraProperties, contentItem);
			AddExtraPropertyIfrequested("ContentClass", officeGraphSharePointFileExtension.ContentClass, extraProperties, contentItem);
			AddExtraPropertyIfrequested("siteID", officeGraphSharePointFileExtension.SiteId, extraProperties, contentItem);
			AddExtraPropertyIfrequested("SitePath", officeGraphSharePointFileExtension.SitePath, extraProperties, contentItem);
			AddExtraPropertyIfrequested("Edges", "{}", extraProperties, contentItem);
			AddExtraPropertyIfrequested("DefaultEncodingURL", officeGraphSharePointFileExtension.DefaultEncodingUrl, extraProperties, contentItem);
			AddExtraPropertyIfrequested("ServerRedirectedURL", officeGraphSharePointFileExtension.ServerRedirectedUrl, extraProperties, contentItem);
			AddExtraPropertyIfrequested("ListID", officeGraphSharePointFileExtension.ListId, extraProperties, contentItem);
			AddExtraPropertyIfrequested("uniqueID", officeGraphSharePointFileExtension.UniqueId, extraProperties, contentItem);
			AddExtraPropertyIfrequested("webID", officeGraphSharePointFileExtension.WebId, extraProperties, contentItem);
		}
		if (officeGraphVisualizationExtension != null)
		{
			contentItem.Summary = officeGraphVisualizationExtension.StaticTeaser;
			text = officeGraphVisualizationExtension.PictureThumbnailUrl;
			AddExtraPropertyIfrequested("PictureThumbnailURL", text, extraProperties, contentItem);
		}
		if (officeGraphDocumentExtension != null)
		{
			contentItem.Title = officeGraphDocumentExtension.Title;
		}
		if (contentItem.DocId == 0)
		{
			return null;
		}
		AddExtraPropertyIfrequested("Created", string.Empty, extraProperties, contentItem);
		AddExtraPropertyIfrequested("EditorOwsUser", string.Empty, extraProperties, contentItem);
		AddExtraPropertyIfrequested("Rank", "1", extraProperties, contentItem);
		AddExtraPropertyIfrequested("ViewCountLifetime", "0", extraProperties, contentItem);
		AddExtraPropertyIfrequested("DocumentPreviewMetadata", string.Empty, extraProperties, contentItem);
		AddExtraPropertyIfrequested("PrivacyIndicator", string.Empty, extraProperties, contentItem);
		AddExtraPropertyIfrequested("HitHighlightedProperties", contentItem.Summary, extraProperties, contentItem);
		AddExtraPropertyIfrequested("SPWebUrl", string.Empty, extraProperties, contentItem);
		AddExtraPropertyIfrequested("ServerRedirectedPreviewURL", string.Empty, extraProperties, contentItem);
		AddExtraPropertyIfrequested("MediaDuration", string.Empty, extraProperties, contentItem);
		contentItem.Properties.Add(new ContentItemProperty(ExtraProperties.IsFallbackItemInSPList.ToString(), "false"));
		contentItem.Properties.Add(new ContentItemProperty(ExtraProperties.SPDocumentLibraryAddress.ToString(), contentItem.SiteAddress));
		contentItem.Properties.Add(new ContentItemProperty(ExtraProperties.YammerAddress.ToString(), string.Empty));
		contentItem.Properties.Add(new ContentItemProperty(ExtraProperties.SPWebAddress.ToString(), string.Empty));
		contentItem.PreviewInfo = previewProvider.GeneratePreviewInfo(siteId, webId, uniqueId, contentItem.DocId, documentType, contentTypeId, text, null, null);
		return contentItem;
	}

	private static void AddExtraPropertyIfrequested(string propertyName, string propertyValue, IEnumerable<string> extraProperties, ContentItem contentItem)
	{
		if (extraProperties != null)
		{
			string text = extraProperties.FirstOrDefault((string x) => string.Compare(x, propertyName, StringComparison.OrdinalIgnoreCase) == 0);
			if (!string.IsNullOrEmpty(text))
			{
				contentItem.Properties.Add(new ContentItemProperty(text, propertyValue));
			}
		}
	}

	private static ContentItemType MapItemType(string fileType)
	{
		if (Enum.TryParse<ContentItemType>(fileType, out var result))
		{
			return result;
		}
		return ContentItemType.Unknown;
	}
}
