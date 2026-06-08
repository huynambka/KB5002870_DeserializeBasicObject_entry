using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishingWebCollection : CollectionBase
{
	private uint defaultLanguagedID;

	public PublishingWeb this[int index]
	{
		get
		{
			SPBaseCollection internalCollection = base.InternalCollection;
			return PublishingWeb.GetPublishingWeb(((SPWebCollection)((internalCollection is SPWebCollection) ? internalCollection : null))[index]);
		}
	}

	public PublishingWeb this[string index]
	{
		get
		{
			SPBaseCollection internalCollection = base.InternalCollection;
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(((SPWebCollection)((internalCollection is SPWebCollection) ? internalCollection : null))[index]);
			if (!publishingWeb.Web.Exists)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return publishingWeb;
		}
	}

	internal PublishingWebCollection(SPWebCollection webs, uint parentWebLanguageID)
		: base((SPBaseCollection)(object)webs)
	{
		defaultLanguagedID = parentWebLanguageID;
	}

	public PublishingWeb Add(string newPublishingWebUrl)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(newPublishingWebUrl, "newPublishingWebUrl");
		MarkAsModified();
		newPublishingWebUrl = newPublishingWebUrl.Trim();
		if (string.IsNullOrEmpty(newPublishingWebUrl))
		{
			throw new ArgumentException(Resources.GetString("ErrorInvalidAreaUrl"), "newPublishingWebUrl");
		}
		return addPublishingWeb(newPublishingWebUrl, newPublishingWebUrl, defaultLanguagedID, "CMSPUBLISHING#0");
	}

	public PublishingWeb Add(string newPublishingWebUrl, uint languageId, string webTemplateName)
	{
		return Add(newPublishingWebUrl, newPublishingWebUrl, languageId, webTemplateName);
	}

	internal PublishingWeb Add(string newPublishingWebUrl, string newPublishingWebTitle, uint languageId, string webTemplateName)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(newPublishingWebUrl, "newPublishingWebUrl");
		CommonUtilities.ConfirmNotNullOrEmpty(webTemplateName, "webTemplateName");
		MarkAsModified();
		newPublishingWebUrl = newPublishingWebUrl.Trim();
		if (string.IsNullOrEmpty(newPublishingWebUrl))
		{
			throw new ArgumentException(Resources.GetString("ErrorInvalidAreaUrl"), "newPublishingWebUrl");
		}
		webTemplateName = webTemplateName.Trim();
		if (string.IsNullOrEmpty(webTemplateName))
		{
			throw new ArgumentException(Resources.GetString("ErrorInvalidWebTemplateName"), "webTemplateName");
		}
		if (newPublishingWebTitle == null)
		{
			newPublishingWebTitle = string.Empty;
		}
		return addPublishingWeb(newPublishingWebUrl, newPublishingWebTitle, languageId, webTemplateName);
	}

	public void Delete(string url)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(url, "url");
		MarkAsModified();
		SPBaseCollection internalCollection = base.InternalCollection;
		((SPWebCollection)((internalCollection is SPWebCollection) ? internalCollection : null)).Delete(url);
	}

	internal override object GetItem(int index)
	{
		return this[index];
	}

	private PublishingWeb addPublishingWeb(string newAreaUrl, string newAreaTitle, uint languageId, string webTemplateName)
	{
		ULS.SendTraceTag(913275498u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWebCollection.Add started for PublishingWeb '{0}'", newAreaUrl);
		bool allowUnsafeUpdates = false;
		string uriString = string.Empty;
		SPBaseCollection internalCollection = base.InternalCollection;
		SPWeb val = ((SPWebCollection)((internalCollection is SPWebCollection) ? internalCollection : null)).Add(newAreaUrl, newAreaTitle, (string)null, languageId, webTemplateName, false, false);
		SPSite site;
		try
		{
			site = val.Site;
			allowUnsafeUpdates = val.AllowUnsafeUpdates;
			uriString = val.Url;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(new Uri(uriString, UriKind.Absolute), site);
		publishingWeb.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
		PublishingWeb.SetPublishingWebDefaults(publishingWeb);
		ULS.SendTraceTag(913275499u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublishingWebCollection.Add completed for PublishingWeb '{0}'", newAreaUrl);
		return publishingWeb;
	}
}
