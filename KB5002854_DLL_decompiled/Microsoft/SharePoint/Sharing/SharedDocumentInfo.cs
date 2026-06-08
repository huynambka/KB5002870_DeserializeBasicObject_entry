using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.MicroService.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(Name = "SharedDocumentInfo", ServerTypeId = "{69B0B2DD-3D9B-4657-A913-20B3FB8A33F2}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal sealed class SharedDocumentInfo
{
	private MediaTAUrlGenerator m_generator;

	private string m_webUrl;

	private MediaTAUrlGenerator UrlGenerator
	{
		get
		{
			if (m_generator == null)
			{
				string leftPart = new Uri(m_webUrl).GetLeftPart(UriPartial.Authority);
				m_generator = new MediaTAUrlGenerator(WebId, SiteId, leftPart, ListId, UniqueId, Extension);
			}
			return m_generator;
		}
	}

	[ClientCallable]
	public Principal Author { get; set; }

	[ClientCallable]
	public SPContentTypeId ContentTypeId { get; set; }

	[ClientCallable]
	public Principal Editor { get; set; }

	[ClientCallable]
	public string Extension { get; set; }

	[ClientCallable]
	public string FileLeafRef { get; set; }

	[ClientCallable]
	public string FileRef { get; set; }

	[ClientCallable]
	public bool IsContainer { get; set; }

	[ClientCallable]
	public Guid ListId { get; set; }

	[ClientCallable]
	public int ListItemId { get; set; }

	[ClientCallable]
	public DateTime Modified { get; set; }

	[ClientCallable]
	public string ProgId { get; set; }

	[ClientCallable]
	public string ServerRedirectedUrl { get; set; }

	[ClientCallable]
	public string ServerRedirectedEmbedUrl { get; set; }

	[ClientCallable]
	public string ServerRedirectedPreviewUrl { get; set; }

	[ClientCallable]
	public Guid SiteId { get; set; }

	[ClientCallable]
	public string SiteUrl { get; set; }

	[ClientCallable]
	public string Title { get; set; }

	[ClientCallable]
	public Guid UniqueId { get; set; }

	[ClientCallable]
	public string UrlPath { get; set; }

	[ClientCallable]
	public Guid WebId { get; set; }

	[ClientCallable]
	public string LinkingUrl { get; set; }

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	public string MediaBaseUrl => MediaTAUrlGenerator.MediaBaseUrl;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	public string SpResourceUrl => UrlGenerator.SpResourceUrl;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	public string CallerStack => UrlGenerator.CallerStack;

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	public string ThumbnailUrl => UrlGenerator.GenerateThumbnailUrl(generateUrlTemplate: true);

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	public string VideoManifestUrl => UrlGenerator.GenerateVideoManifestUrl(generateUrlTemplate: true);

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	public string PdfConversionUrl => UrlGenerator.GeneratePdfConversionUrl(generateUrlTemplate: true);

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	public string OfficeBundleGetFragment => UrlGenerator.GenerateOfficeBundleGetFragmentUrl(generateUrlTemplate: true);

	[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
	public string OfficeBundleGenerate => UrlGenerator.GenerateOfficeBundleGenerateUrl(generateUrlTemplate: true);

	internal SharedDocumentInfo(SPListItem listItem)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		SPList parentList = listItem.ParentList;
		SPWeb parentWeb = parentList.ParentWeb;
		SPSite site = parentWeb.Site;
		m_webUrl = parentWeb.Url;
		SiteId = site.SiteId;
		SiteUrl = site.Url;
		WebId = parentWeb.ID;
		ListId = parentList.ID;
		SetSharedDocumentInfoFromListItem(parentWeb, listItem);
	}

	private void SetSharedDocumentInfoFromListItem(SPWeb web, SPListItem listItem)
	{
		if (web == null || listItem == null)
		{
			return;
		}
		ContentTypeId = (SPContentTypeId)listItem.GetValue("ContentTypeId", bThrowException: false);
		ListItemId = Convert.ToInt32(listItem.GetValue("ID", bThrowException: false));
		UniqueId = (Guid)listItem.GetValue("UniqueId", bThrowException: false);
		FileLeafRef = (string)listItem.GetValue("FileLeafRef", bThrowException: false);
		FileRef = (string)listItem.GetValue("FileRef", bThrowException: false);
		Extension = (string)listItem.GetValue("File_x0020_Type", bThrowException: false);
		ProgId = (string)listItem.GetValue("ProgId", bThrowException: false);
		string text = (string)listItem.GetValue("FSObjType", bThrowException: false);
		IsContainer = text != null && text == "1" && string.IsNullOrWhiteSpace(ProgId);
		UrlPath = (string)listItem.GetValue("ServerUrl", bThrowException: false);
		Title = (string)listItem.GetValue("Title", bThrowException: false);
		try
		{
			Modified = DateTime.Parse((string)listItem["Last_x0020_Modified"]);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22688596u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SharedDocumentInfo.SetSharedDocumentInfoFromListItem: Failed to get last modified date time for Site: {0}, Web: {1}, List: {2}, Document: {3}. Exception: {4}", SiteId.ToString("D"), WebId.ToString("D"), ListId.ToString("D"), UniqueId.ToString("D"), ex.ToString());
		}
		try
		{
			if (listItem["Author"] != null)
			{
				object obj = listItem["Author"];
				SPFieldUserValue sPFieldUserValue = new SPFieldUserValue(web, (string)obj);
				Author = new Principal(sPFieldUserValue.User);
			}
			if (listItem["Editor"] != null)
			{
				object obj2 = listItem["Editor"];
				SPFieldUserValue sPFieldUserValue2 = new SPFieldUserValue(web, (string)obj2);
				Editor = new Principal(sPFieldUserValue2.User);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(22688597u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SharedDocumentInfo.SetSharedDocumentInfoFromListItem: Failed to get author and editor for Site: {0}, Web: {1}, List: {2}, Document: {3}. Exception: {4}", SiteId.ToString("D"), WebId.ToString("D"), ListId.ToString("D"), UniqueId.ToString("D"), ex2.ToString());
		}
		if (!string.IsNullOrEmpty(Extension) && string.IsNullOrWhiteSpace(ProgId))
		{
			ProgId = SPUtility.HtmlTransProgID(Extension);
		}
		ServerRedirectedUrl = listItem.ServerRedirectedUrl;
		ServerRedirectedEmbedUrl = listItem.ServerRedirectedEmbedUrl;
		ServerRedirectedPreviewUrl = listItem.ServerRedirectedPreviewUrl;
		LinkingUrl = listItem.LinkingUrl;
	}
}
