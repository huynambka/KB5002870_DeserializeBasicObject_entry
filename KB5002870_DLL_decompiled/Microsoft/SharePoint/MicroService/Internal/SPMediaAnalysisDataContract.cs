using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MicroService.Internal;

internal sealed class SPMediaAnalysisDataContract
{
	[ScriptIgnore]
	public Guid WebId { get; private set; }

	[ScriptIgnore]
	public Guid SiteId { get; private set; }

	[ScriptIgnore]
	public Guid ListId { get; private set; }

	[ScriptIgnore]
	public Guid ItemUniqueId { get; private set; }

	public string Provider => "spo";

	public string AnalysisProfile { get; private set; }

	public string DocId { get; private set; }

	public uint LocaleId { get; private set; }

	public string InputFormat { get; private set; }

	public string SPWebUrl { get; set; }

	public string ItemUrl { get; private set; }

	public Guid SharePointWorkItemId { get; set; }

	public Guid CorrelationId { get; set; }

	public string SourceAction { get; set; }

	public SPMediaAnalysisDataContract(SPWeb web, Guid listId, Guid itemUniqueId, string originalUrl, SPFilePostProcessorWorkItemSourceAction sourceAction = SPFilePostProcessorWorkItemSourceAction.Unknown, SPFileLevel fileLevel = SPFileLevel.Published, uint lcid = 1033u)
	{
		if (web == null)
		{
			throw new ArgumentNullException("SPWeb");
		}
		if (web.Site == null)
		{
			throw new NotSupportedException("Web.Site cannot be null");
		}
		Initialize(web.ID, web.Site.ID, listId, itemUniqueId, web.Url, originalUrl, fileLevel, lcid, sourceAction);
	}

	public SPMediaAnalysisDataContract(Guid webId, Guid siteId, Guid listId, Guid listItemId, string webUrl, string originalUrl, SPFilePostProcessorWorkItemSourceAction sourceAction = SPFilePostProcessorWorkItemSourceAction.Unknown, SPFileLevel fileLevel = SPFileLevel.Published, uint lcid = 1033u)
	{
		Initialize(webId, siteId, listId, listItemId, webUrl, originalUrl, fileLevel, lcid, sourceAction);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "ItemUrl={0}; DocId={1}; Lcid={2}; profile={3}; sourceAction={4}", ItemUrl, DocId, LocaleId, AnalysisProfile, SourceAction);
	}

	private void Initialize(Guid webId, Guid siteId, Guid listId, Guid itemUniqueId, string webUrl, string originalUrl, SPFileLevel fileLevel, uint lcid, SPFilePostProcessorWorkItemSourceAction sourceAction)
	{
		if (webId == Guid.Empty)
		{
			throw new ArgumentNullException("WebId");
		}
		if (siteId == Guid.Empty)
		{
			throw new ArgumentNullException("SiteId");
		}
		if (listId == Guid.Empty)
		{
			throw new ArgumentNullException("ListId");
		}
		if (itemUniqueId == Guid.Empty)
		{
			throw new ArgumentNullException("ItemUniqueId");
		}
		if (lcid == 0)
		{
			throw new ArgumentOutOfRangeException("Invalid Lcid");
		}
		WebId = webId;
		SiteId = siteId;
		ListId = listId;
		ItemUniqueId = itemUniqueId;
		LocaleId = lcid;
		AnalysisProfile = MediaTAUrlGenerator.MediaAnalysisProfile.Spo.ToString();
		if (string.IsNullOrEmpty(webUrl))
		{
			throw new ArgumentNullException("SPWebUrl");
		}
		if (string.IsNullOrEmpty(originalUrl))
		{
			throw new ArgumentNullException("originalUrl");
		}
		string extension = Path.GetExtension(originalUrl);
		if (!string.IsNullOrEmpty(extension) && extension.Length > 1)
		{
			InputFormat = extension.TrimStart('.');
			ItemUrl = originalUrl;
			Uri uri = new Uri(webUrl);
			SPWebUrl = webUrl;
			string uri2 = FileServiceHelper.GenerateFileAccessUrl(uri.GetLeftPart(UriPartial.Authority), siteId, webId, listId, itemUniqueId);
			UriBuilder uriBuilder = new UriBuilder(uri2);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
			nameValueCollection["version"] = SPHttpUtility.UrlKeyValueEncode(fileLevel.ToString());
			uriBuilder.Query = nameValueCollection.ToString();
			DocId = uriBuilder.Uri.OriginalString;
			SharePointWorkItemId = Guid.Empty;
			SourceAction = ((sourceAction == SPFilePostProcessorWorkItemSourceAction.Unknown) ? "" : sourceAction.ToString());
			return;
		}
		throw new InvalidDataException("originalUrl");
	}
}
