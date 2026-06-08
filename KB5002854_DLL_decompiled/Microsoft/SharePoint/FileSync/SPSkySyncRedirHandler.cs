using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPSkySyncRedirHandler : IDisposable
{
	internal enum RedirType
	{
		Uninitialized,
		ShareUrl,
		ViewOnlineUrlTemplate,
		ShareUrlV2,
		Max
	}

	private const string ResourceIdParam = "ResourceId";

	private const string TypeParam = "Type";

	private bool m_isValidated;

	private HttpContext m_context;

	private NameValueCollection m_parsedQueryString;

	private SPWeb m_contextWeb;

	private Guid m_gResourceId;

	private RedirType m_type;

	private Uri m_uriRedirect;

	internal HttpContext Context => m_context;

	internal Uri RedirectUri
	{
		get
		{
			if (!m_isValidated)
			{
				throw new InvalidOperationException();
			}
			return m_uriRedirect;
		}
	}

	internal SPSkySyncRedirHandler(HttpContext context, SPWeb contentWeb)
	{
		ResetFlags();
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		m_context = context;
		m_parsedQueryString = m_context.Request.QueryString;
		m_contextWeb = contentWeb;
		Initialize();
	}

	private void ResetFlags()
	{
		m_isValidated = false;
		m_context = null;
		m_parsedQueryString = null;
		m_contextWeb = null;
		m_gResourceId = Guid.Empty;
		m_type = RedirType.Uninitialized;
	}

	void IDisposable.Dispose()
	{
		ResetFlags();
	}

	private void Initialize()
	{
		if (m_parsedQueryString == null)
		{
			ULS.SendTraceTag(9203982u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.Initialize :  m_parsedQueryString is null.");
			throw new InvalidOperationException();
		}
		string text = m_parsedQueryString["ResourceId"];
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				m_gResourceId = Guid.Parse(text);
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(9203983u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.Initialize : Unable to find a valid guid in ResourceId parameter. Exception: {0}", ex);
			}
		}
		string text2 = m_parsedQueryString["Type"];
		if (!string.IsNullOrEmpty(text2))
		{
			try
			{
				m_type = (RedirType)int.Parse(text2, CultureInfo.InvariantCulture);
			}
			catch (FormatException ex2)
			{
				ULS.SendTraceTag(9203984u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.Initialize : Unable to find a valid integer in Type parameter. Exception: {0}", ex2);
			}
		}
		if (m_type == RedirType.Uninitialized)
		{
			ULS.SendTraceTag(9203985u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.Initialize : Type not specified by redirect.");
			throw new InvalidOperationException();
		}
		if (m_type <= RedirType.Uninitialized || m_type >= RedirType.Max)
		{
			ULS.SendTraceTag(17637890u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.Initialize : Type = {0} out of range.", m_type);
			throw new InvalidOperationException();
		}
		if (m_type == RedirType.ShareUrl)
		{
			InitSharingUrl();
		}
		else if (m_type == RedirType.ViewOnlineUrlTemplate)
		{
			InitViewOnlineUrl();
		}
		else if (m_type == RedirType.ShareUrlV2)
		{
			InitShareUrlV2();
		}
	}

	private void InitCommon(out SPFile file, out SPFolder folder)
	{
		if (m_gResourceId == Guid.Empty)
		{
			ULS.SendTraceTag(9203986u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.InitCommon : ResourceId not specified by redirect.");
			throw new InvalidOperationException();
		}
		if (m_contextWeb == null)
		{
			ULS.SendTraceTag(9203987u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SPSkySyncRedirHandler.InitCommon : No context web.");
			throw new InvalidOperationException();
		}
		SPResourcePath serverRelativePathFromUniqueId = m_contextWeb.GetServerRelativePathFromUniqueId(m_gResourceId);
		if (SPResourcePath.IsNullOrEmpty(serverRelativePathFromUniqueId))
		{
			ULS.SendTraceTag(17637891u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.InitCommon : ResourceId {0} cannot be located in the site collection {1}.", m_gResourceId, m_contextWeb.Site.ID);
			throw new FileNotFoundException();
		}
		object fileOrFolderObject = m_contextWeb.GetFileOrFolderObject(serverRelativePathFromUniqueId);
		file = fileOrFolderObject as SPFile;
		folder = fileOrFolderObject as SPFolder;
		if (file == null && folder == null)
		{
			ULS.SendTraceTag(17637892u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.InitCommon : ResourceId {0} in the site collection {1} is neither a file nor a folder.", m_gResourceId, m_contextWeb.Site.ID);
			throw new FileNotFoundException();
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "bae4d077-53b7-4a79-8fb7-717da4d0c603" })]
	private void InitSharingUrl()
	{
		SPFile file = null;
		SPFolder folder = null;
		InitCommon(out file, out folder);
		SPListItem sPListItem = null;
		if (file != null)
		{
			sPListItem = file.Item;
		}
		else if (folder != null)
		{
			sPListItem = folder.Item;
		}
		if (sPListItem == null)
		{
			ULS.SendTraceTag(9203988u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SPSkySyncRedirHandler.InitSharingUrl : No list item.");
			if (folder != null)
			{
				throw new DirectoryNotFoundException();
			}
			throw new FileNotFoundException();
		}
		if (sPListItem.ParentList.DefaultView == null)
		{
			ULS.SendTraceTag(9203989u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SPSkySyncRedirHandler.InitSharingUrl : No default view.");
			throw new InvalidOperationException();
		}
		string uriString = m_contextWeb.Url + "/" + SPHttpUtility.UrlPathEncode(sPListItem.ParentList.DefaultView.Url, allowHashParameter: false) + "?sharingDialogForListItemId=" + SyncUtils.ToString(sPListItem.ID);
		m_uriRedirect = new Uri(uriString);
		m_isValidated = true;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
	private void InitViewOnlineUrl()
	{
		SPFile file = null;
		SPFolder folder = null;
		InitCommon(out file, out folder);
		string text = null;
		if (file != null)
		{
			if (file.ServerRedirectedUrl != null)
			{
				text = file.ServerRedirectedUrl;
			}
			else
			{
				text = SPUtility.LightBoxRedirectFromFile(file);
				if (string.IsNullOrEmpty(text))
				{
					text = SPHttpUtility.UrlPathEncode(m_contextWeb.Site.MakeFullUrl(file.ParentFolder.ServerRelativeUrl), allowHashParameter: false);
				}
			}
		}
		else if (folder != null)
		{
			text = SPHttpUtility.UrlPathEncode(m_contextWeb.Site.MakeFullUrl(folder.ServerRelativeUrl), allowHashParameter: false);
		}
		else
		{
			ULS.SendTraceTag(17637893u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.InitViewOnlineUrl : Unable to determine ResourceId target.  Navigate to root of web.");
			text = m_contextWeb.Url;
		}
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(17637894u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPSkySyncRedirHandler.InitViewOnlineUrl : Redirect URL is null or empty.");
			throw new InvalidOperationException();
		}
		m_uriRedirect = new Uri(text);
		m_isValidated = true;
	}

	private void InitShareUrlV2()
	{
		SPFile file = null;
		SPFolder folder = null;
		InitCommon(out file, out folder);
		SPListItem sPListItem = null;
		if (file != null)
		{
			sPListItem = file.Item;
		}
		else if (folder != null)
		{
			sPListItem = folder.Item;
		}
		if (sPListItem == null)
		{
			ULS.SendTraceTag(22062850u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SPSkySyncRedirHandler.InitShareUrlV2 : No list item.");
			if (folder != null)
			{
				throw new DirectoryNotFoundException();
			}
			throw new FileNotFoundException();
		}
		m_uriRedirect = new Uri(SPUtility.GetShareUiUrl(sPListItem, "NGSC"));
		m_isValidated = true;
	}
}
