using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Linq.Provider;

internal class SPServerDataConnection : SPDataConnection
{
	private bool disposed;

	private SPWeb defaultWeb;

	private SPSite defaultSite;

	private Dictionary<string, SPWeb> openedWebs;

	private bool crossSiteCollection;

	private string defaultWebUrl;

	public override string DefaultWebUrl => defaultWebUrl;

	public override string DefaultWebName => defaultWeb.Title;

	public SPServerDataConnection(string url)
		: this(url, crossSiteCollection: false)
	{
	}

	public SPServerDataConnection(string url, bool crossSiteCollection)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		this.crossSiteCollection = crossSiteCollection;
		if (!crossSiteCollection && SPContext.Current != null)
		{
			defaultSite = SPContext.Current.Site;
			defaultWeb = ((SPContext.Current.Web.Url == url) ? SPContext.Current.Web : defaultSite.OpenWeb(new Uri(url).GetComponents(UriComponents.PathAndQuery, UriFormat.SafeUnescaped)));
		}
		else
		{
			defaultSite = new SPSite(url);
			defaultWeb = defaultSite.OpenWeb(new Uri(url).GetComponents(UriComponents.PathAndQuery, UriFormat.SafeUnescaped));
		}
		if (!defaultWeb.Exists)
		{
			ULS.SendTraceTag(6877200u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot find web with url '{0}'", new object[1] { url });
			throw new ArgumentException(Resources.GetString("CannotFindWeb", url));
		}
		defaultWebUrl = defaultWeb.ServerRelativeUrl;
		openedWebs = new Dictionary<string, SPWeb>();
		openedWebs.Add(defaultWebUrl, defaultWeb);
	}

	public override SPDataList GetList(string url, string listName)
	{
		return new SPServerDataList(GetSPList(url, listName));
	}

	public override SPDataList GetList(string url, string newListName, string oldListName)
	{
		return new SPServerDataList(GetSPList(url, newListName), oldListName);
	}

	private SPList GetSPList(string url, string listName)
	{
		try
		{
			SPWeb sPWeb = GetSPWeb(url);
			if (((SPSecurableObject)sPWeb).DoesUserHavePermissions((SPBasePermissions)134217728) && sPWeb.SiteUserInfoList != null && sPWeb.SiteUserInfoList.Title == listName)
			{
				return sPWeb.SiteUserInfoList;
			}
			return sPWeb.Lists[listName];
		}
		catch (ArgumentException ex)
		{
			Util.LogException(TaggingUtilities.ReserveTag(6877201u), ex);
			throw new ArgumentException(Resources.GetString("CannotFindListAtUrl", listName, url), ex);
		}
	}

	private SPWeb GetSPWeb(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			url = defaultWebUrl;
		}
		else if (!url.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			url = defaultWebUrl + "/" + url;
		}
		if (!openedWebs.TryGetValue(url, out var value))
		{
			value = defaultSite.OpenWeb(url);
			if (!value.Exists)
			{
				ULS.SendTraceTag(6877202u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Cannot find web with url '{0}'", new object[1] { url });
				throw new ArgumentException(Resources.GetString("CannotFindWeb", url));
			}
			openedWebs.Add(url, value);
		}
		return value;
	}

	public override DataFile GetAttachment(string listName, int itemId, string name)
	{
		SPList val = defaultWeb.Lists[listName];
		SPListItem itemById = val.GetItemById(itemId);
		foreach (string attachment in itemById.Attachments)
		{
			if (attachment == name)
			{
				DataFile dataFile = new DataFile();
				dataFile.File = defaultWeb.GetFile(itemById.Attachments.UrlPrefix + attachment);
				dataFile.SetName(attachment, fireEvents: false);
				return dataFile;
			}
		}
		return null;
	}

	public override IEnumerable<SPDataList> GetLists()
	{
		return Util.GetLists(defaultWeb);
	}

	public override IEnumerable<SPDataField> GetFields()
	{
		return ((IEnumerable)defaultWeb.AvailableFields).AsEnumerable<SPField>().Select((Func<SPField, SPDataField>)((SPField f) => new SPServerDataField(f)));
	}

	public override IEnumerable<SPDataContentType> GetContentTypes()
	{
		return ((IEnumerable)defaultWeb.AvailableContentTypes).AsEnumerable<SPContentType>().Select((Func<SPContentType, SPDataContentType>)((SPContentType ct) => new SPServerDataContentType(ct)));
	}

	public override void Dispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		if (disposing)
		{
			foreach (SPWeb value in openedWebs.Values)
			{
				if (crossSiteCollection || SPContext.Current == null || value.Url != SPContext.Current.Web.Url)
				{
					value.Dispose();
				}
			}
			if (crossSiteCollection || SPContext.Current == null)
			{
				defaultSite.Dispose();
			}
		}
		disposed = true;
	}
}
