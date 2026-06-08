using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi;
using Microsoft.Office.Server.Search.DelveApi.DataAccess;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveEmbed.DataAccess;
using Microsoft.Office.Server.Search.DelveEmbed.DataAccess.DocViz;
using Microsoft.Office.Server.Search.DelveEmbed.DataAccess.SharePoint;
using Microsoft.Office.Server.Search.DelveEmbed.DataModel;

namespace Microsoft.Office.Server.Search.DelveEmbed;

internal class DelveEmbedProviderVersion1
{
	private const string DefaultIconKey = "gen";

	private const string VideoPortalQueryString = "v";

	private const string RedirectUri = "{0}_layouts/15/email.ashx?url={1}&id={2}&linkType={3}&sourceType=DelveEmbed";

	private readonly SharePointSearchDataSource sharePointSearchDataSource;

	private readonly SharePointDocVizDataSource sharePointDocVizDataSource;

	private readonly DelveEmbedContext delveEmbedContext;

	private MiddleTierApi middleTierApi;

	internal DelveEmbedProviderVersion1(DelveEmbedContext delveEmbedContext)
	{
		this.delveEmbedContext = delveEmbedContext;
		sharePointDocVizDataSource = new SharePointDocVizDataSource(this.delveEmbedContext.SharePointServerUrl);
		sharePointSearchDataSource = new SharePointSearchDataSource(this.delveEmbedContext);
	}

	internal async Task<EmbedItem> GetEmbedDocumentRepresentation(Uri url)
	{
		string urlOriginalString = url.OriginalString;
		if (urlOriginalString.Contains(delveEmbedContext.SharePointServerUrl.AbsoluteUri))
		{
			EmbedItem item;
			if (!urlOriginalString.Contains("WopiFrame.aspx"))
			{
				string videoPortalUrl = UriExtensions.ParseQueryString(url).Get("v");
				item = (string.IsNullOrEmpty(videoPortalUrl) ? (await GetEmbedDocumentRepresentationByPathAsync(url.GetLeftPart(UriPartial.Path)).ConfigureAwait(continueOnCapturedContext: false)) : (await GetEmbedDocumentRepresentationByPathAsync(videoPortalUrl).ConfigureAwait(continueOnCapturedContext: false)));
			}
			else
			{
				string wacIdFromQueryString = UriExtensions.ParseQueryString(url).Get("sourcedoc");
				if (!Guid.TryParse(wacIdFromQueryString, out var uniqueWacGuid))
				{
					string message = string.Format(CultureInfo.InvariantCulture, "The string '{0}' specified in the request is not a valid WAC URL.", new object[1] { url });
					throw new DelveEmbedBadRequestException(DelveEmbedErrorCode.InvalidWACItemURL, message);
				}
				item = await GetEmbedDocumentRepresentationByUniqueIdAsync(uniqueWacGuid).ConfigureAwait(continueOnCapturedContext: false);
			}
			return item;
		}
		string message2 = string.Format(CultureInfo.InvariantCulture, "The string '{0}' specified in the request does not belong to a valid domain supported by DelveEmbed or domain mismatch occured", new object[1] { url });
		throw new DelveEmbedBadRequestException(DelveEmbedErrorCode.InvalidItemURL, message2);
	}

	internal string CreateDelveEmbedRedirectLink(string incomingUrl, int linkType)
	{
		if (!string.IsNullOrEmpty(incomingUrl) && (linkType >= 0 || linkType <= 4))
		{
			Guid guid = ULS.CorrelationGet();
			return string.Format(CultureInfo.InvariantCulture, "{0}_layouts/15/email.ashx?url={1}&id={2}&linkType={3}&sourceType=DelveEmbed", delveEmbedContext.SharePointServerUrl.AbsoluteUri, delveEmbedContext.DelveEmbedRequestContext.Server.UrlEncode(incomingUrl), guid, (DelveEmbedLinkType)linkType);
		}
		return Uri.EscapeUriString(incomingUrl);
	}

	internal string CreateDelveLink(DelveLink delveLinkEssentials)
	{
		string newValue = "<a href= " + CreateDelveEmbedRedirectLink(delveLinkEssentials.DelvePersonPageLink.ToString(), 4) + ">Delve</a>";
		return delveLinkEssentials.PesronalizedDelveText.Replace("Delve", newValue);
	}

	private static string GetContentTypeIcon(EmbedItem item)
	{
		if (FileTypeIconData.FileTypeIcons.ContainsKey(item.FileType))
		{
			return FileTypeIconData.FileTypeIcons[item.FileType];
		}
		if (FileTypeIconData.FileTypeIcons.ContainsKey(item.FileExtension))
		{
			return FileTypeIconData.FileTypeIcons[item.FileExtension];
		}
		if (FileTypeIconData.FileTypeIcons.ContainsKey(item.SecondaryFileExtension))
		{
			return FileTypeIconData.FileTypeIcons[item.SecondaryFileExtension];
		}
		return FileTypeIconData.FileTypeIcons["gen"];
	}

	private async Task<EmbedItem> ExecuteEmbedTaskAsync(string queryText)
	{
		Task<EmbedItem> executeSearchQuery = sharePointSearchDataSource.GetDocumentByQueryTextAsync(queryText);
		return await ProcessDelveEmbedItem(showDelveLink: await GetDelveAvailabilityStatusAsync().ConfigureAwait(continueOnCapturedContext: false), item: await executeSearchQuery.ConfigureAwait(continueOnCapturedContext: false)).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<EmbedItem> GetEmbedDocumentRepresentationByPathAsync(string docPath)
	{
		string pathQueryText = "Path:\"" + docPath + "\"";
		return await ExecuteEmbedTaskAsync(pathQueryText).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<EmbedItem> GetEmbedDocumentRepresentationByUniqueIdAsync(Guid docUniqueGuid)
	{
		string uniqueIdQueryText = string.Concat("UniqueId:\"{", docUniqueGuid, "}\"");
		return await ExecuteEmbedTaskAsync(uniqueIdQueryText).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<bool> GetDelveAvailabilityStatusAsync()
	{
		Guid originalCorrelationId = ULS.CorrelationGet();
		IDataAccessFactory delveAPIDataAccessFactory = new DataAccessFactory(HttpContext.Current);
		middleTierApi = new MiddleTierApi(delveAPIDataAccessFactory.CreateDelveApiContext());
		Task<UserServiceAvailability> task = middleTierApi.GetDelveAvailabilityStatus();
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				await task.ExecuteWithTimeout(1000).ConfigureAwait(continueOnCapturedContext: false);
				if (task.IsCompleted)
				{
					return task.Result.Status.Equals(0);
				}
			}
			catch (TimeoutException ex)
			{
				ULS.SendTraceTag(8409740u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "IsDelveEnabled timed out: {0}", ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(8409741u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Exception caught in IsDelveEnabled call: {0}", ex2);
			}
		}
		finally
		{
			ULS.CorrelationCloseExistingAndStartNew(originalCorrelationId);
		}
		return false;
	}

	private async Task<EmbedItem> ProcessDelveEmbedItem(EmbedItem item, bool showDelveLink)
	{
		if (item == null)
		{
			throw new DelveEmbedNotFoundException(DelveEmbedErrorCode.ItemNotFound, "Item not found.");
		}
		if (item.Title == null || item.ItemType == null || item.Location == null || item.LocationUrl == null)
		{
			throw new DelveEmbedBadRequestException(DelveEmbedErrorCode.ContentToEmbedNotFound, "Embed cannot be generated as the item does not meet the minimum bar of requirements.");
		}
		List<string> supportedTypes = sharePointDocVizDataSource.GetSupportedTypes();
		if (item.DocVizRequestParameters != null && supportedTypes != null && supportedTypes.Contains(item.FileType))
		{
			ULS.SendTraceTag(8708127u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Verbose, "File type: {0} is supported by DocViz", item.FileType);
			Task<Preview> task = sharePointDocVizDataSource.GetDocVizPreview(item.DocVizRequestParameters);
			try
			{
				await task.ExecuteWithTimeout(2500).ConfigureAwait(continueOnCapturedContext: false);
				if (task.IsCompleted)
				{
					item.DocVizPreview = task.Result;
				}
			}
			catch (TimeoutException ex)
			{
				ULS.SendTraceTag(8409742u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "DocViz request timed out when requested for Delve Embed: {0}", ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(8409743u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Caught exception while requesting Docviz for Delve Embed: {0}", ex2);
			}
			if (item.DocVizRequestParameters.GuidSite != null && item.DocVizRequestParameters.GuidWeb != null && item.DocVizRequestParameters.GuidFile != null && item.DocVizRequestParameters.DocId != null)
			{
				item.DocumentPreviewURL = sharePointDocVizDataSource.ConstructDocVizRequestUrl(item.DocVizRequestParameters, "DelveEmbed");
			}
		}
		else
		{
			ULS.SendTraceTag(8708128u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Document preview is not requested as file type: {0} is not supported by DocViz", item.FileType);
		}
		item.ItemIcon = GetContentTypeIcon(item);
		if (showDelveLink)
		{
			if (!string.IsNullOrEmpty(delveEmbedContext.UserDisplayName) && !string.IsNullOrEmpty(delveEmbedContext.UserName))
			{
				DelveLink delveLink = new DelveLink();
				delveLink.PesronalizedDelveText = string.Format(DelveEmbedContext.UserLocale, StringResourceManager.GetStringWithCultureInfo(LocStringId.DelveEmbedDelveLinkText, DelveEmbedContext.UserLocale), new object[2] { delveEmbedContext.UserDisplayName, "Delve" });
				delveLink.DelvePersonPageLink = new Uri(string.Format("{0}_layouts/15/me.aspx?p={1}&origin={2}", delveEmbedContext.SharePointServerUrl.AbsoluteUri, delveEmbedContext.UserName, "DelveEmbed"));
				item.DelveLinkEssentials = delveLink;
			}
			else
			{
				ULS.SendTraceTag(8409744u, ULSCat.msoulscat_SEARCH_Events, ULSTraceLevel.Medium, "Delve link is not added to Delve Embed since User name or mail is not available");
			}
		}
		DelveEmbedHtml delveEmbedHtml = new DelveEmbedHtml(item, this);
		item.EmbedHtml = delveEmbedHtml.TransformText();
		return item;
	}
}
