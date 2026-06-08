using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPContentTypeBindingElement : SPElementDefinition
{
	public static string RootTag => "ContentTypeBinding";

	public SPContentTypeId ContentTypeId => new SPContentTypeId(GetRootAttrVal("ContentTypeId"));

	public string ListUrl => GetRootAttrVal("ListUrl");

	public bool RootWebOnly => GetRootAttrIsTrue("RootWebOnly");

	internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb web, bool fForce)
	{
		SPWeb sPWeb = ((web == null) ? site.RootWeb : web);
		string url = sPWeb.Url;
		if (RootWebOnly && !sPWeb.IsRootWeb)
		{
			ULS.SendTraceTag(1718513712u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ContenTypeBinding for ContentTypeId '{0}' in Feature '{1}' was not activated because current web is not the root web.", ContentTypeId.ToString(), base.FeatureDefinition.Id.ToString("B"));
			return;
		}
		ULS.SendTraceTag(926048870u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPContentTypeBindingElement.ElementActivated(). Applying ContentType '{0}' to list '{1}' on web '{2}'", ContentTypeId.ToString(), ListUrl, url);
		try
		{
			EnsureContentTypeExists(sPWeb);
		}
		catch (SPException ex)
		{
			if ((!SPUtility.IsSaveConflictException(ex) && ex.ErrorCode != -2146232832) || web != null)
			{
				throw;
			}
			ULS.SendTraceTag(2433180u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPContentTypeBindingElement.ElementActivated(). Retry applying ContentType '{0}' to list '{1}' on web '{2}' after save conflict with error code {3}.", ContentTypeId.ToString(), ListUrl, url, ex.ErrorCode);
			bool flag = false;
			try
			{
				if (web != null)
				{
					sPWeb = web.Site.OpenWeb(web.ID);
					flag = true;
				}
				else
				{
					site.ResetRootWeb();
					sPWeb = site.RootWeb;
				}
				EnsureContentTypeExists(sPWeb);
			}
			finally
			{
				if (flag)
				{
					sPWeb.Dispose();
				}
				sPWeb = null;
			}
		}
		ULS.SendTraceTag(926048871u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPContentTypeBindingElement.ElementActivated(). Successfully applied ContentType '{0}' to list '{1}' on web '{2}'", ContentTypeId.ToString(), ListUrl, url);
	}

	private SPContentType EnsureContentTypeExists(SPWeb web)
	{
		SPList sPList = null;
		string serverRelativeUrlFromUrl = web.GetServerRelativeUrlFromUrl(ListUrl);
		Exception ex = null;
		try
		{
			sPList = web.GetList(serverRelativeUrlFromUrl);
		}
		catch (Exception ex2)
		{
			ex = ex2;
		}
		if (sPList == null || ex != null)
		{
			ULS.SendTraceTag(926048872u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPContentTypeBindingElement.ElementActivated(). List '{0}' not found on web '{1}'.", serverRelativeUrlFromUrl, web.Url);
			string message = SPResource.GetString("ListDoesNotExist", serverRelativeUrlFromUrl, web.Url);
			throw (ex == null) ? new ArgumentException(message) : new ArgumentException(message, ex);
		}
		SPContentType sPContentType = null;
		try
		{
			sPContentType = web.AvailableContentTypes[ContentTypeId];
		}
		catch (Exception ex3)
		{
			ex = ex3;
		}
		if (sPContentType == null || ex != null)
		{
			ULS.SendTraceTag(926048873u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPContentTypeBindingElement.ElementActivated(). ContentType '{0}' not found on web '{1}'.", ContentTypeId.ToString(), web.Url);
			string text = SPResource.GetString("ContentTypeIdNotFound", ContentTypeId.ToString());
			throw (ex == null) ? new ArgumentOutOfRangeException(text) : new ArgumentOutOfRangeException(text, ex);
		}
		SPContentType sPContentType2 = null;
		try
		{
			SPContentTypeId id = sPList.ContentTypes.BestMatch(ContentTypeId);
			if (id.Parent.Equals(sPContentType.Id))
			{
				return sPList.ContentTypes[id];
			}
			if (!sPList.ContentTypesEnabled)
			{
				ULS.SendTraceTag(926048874u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPContentTypeBindingElement.ElementActivated(). Setting ContentTypesEnabled = true on list '{0}' in web '{1}'.", serverRelativeUrlFromUrl, web.Url);
				sPList.ContentTypesEnabled = true;
				sPList.Update();
			}
			sPList.ContentTypes.Add(sPContentType);
			SPContentTypeId id2 = sPList.ContentTypes.BestMatch(ContentTypeId);
			sPContentType2 = sPList.ContentTypes[id2];
			if (sPContentType.IsAllowedInContentTypeOrder)
			{
				IList<SPContentType> uniqueContentTypeOrder = sPList.RootFolder.UniqueContentTypeOrder;
				if (uniqueContentTypeOrder != null)
				{
					uniqueContentTypeOrder.Add(sPContentType2);
					sPList.RootFolder.UniqueContentTypeOrder = uniqueContentTypeOrder;
					sPList.RootFolder.Update();
				}
			}
			sPList.Lists.SetListsStateAsDirty();
			ULS.ShipAssertTag(946433639u, ULSCat.msoulscat_WSS_General, id2.Parent.Equals(sPContentType.Id), "SPContentTypeBindingElement.ElementActivated(): Content type applied to list '{0}' in web '{1}' does not have correct parent id. CTID applied = '{2}', Best Match Found = '{3}'", serverRelativeUrlFromUrl, web.Url, ContentTypeId.ToString(), id2.ToString());
			return sPContentType2;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(1731409005u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPContentTypeBindingElement.ElementActivated(). An error occurred binding content type '{0}' to list '{1}' on web '{2}'.  Exception '{3}'.", ContentTypeId.ToString(), serverRelativeUrlFromUrl, web.Url, ex4.Message);
			string strMessage = SPResource.GetString("ErrorBindingContentType", ContentTypeId.ToString(), serverRelativeUrlFromUrl, web.Url, ex4.Message);
			throw new SPException(strMessage, ex4);
		}
	}
}
