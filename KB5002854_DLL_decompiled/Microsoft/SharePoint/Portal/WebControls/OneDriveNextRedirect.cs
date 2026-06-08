using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

public class OneDriveNextRedirect : WebControl
{
	private const string NoRedirectQueryStringKey = "noRedirect";

	private const string RootFolderQueryStringKey = "rootFolder";

	private const string IdQueryStringKey = "id";

	private const string allASPXRelativeUrl = "Documents/Forms/All.aspx";

	private int allASPXRelativeUrlPos;

	protected override void OnPreRender(EventArgs e)
	{
		try
		{
			base.OnPreRender(e);
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveNextRedirectAll))
			{
				return;
			}
			allASPXRelativeUrlPos = SPAlternateUrl.ContextUri.AbsolutePath.LastIndexOf("Documents/Forms/All.aspx", StringComparison.OrdinalIgnoreCase);
			if (-1 == allASPXRelativeUrlPos)
			{
				return;
			}
			string mySiteDocumentLibraryListDefaultViewUrl = MySiteDocumentLibraryUtil.MySiteDocumentLibraryListDefaultViewUrl;
			if (string.IsNullOrEmpty(mySiteDocumentLibraryListDefaultViewUrl) || !MySiteDocumentLibraryUtil.IsOneDriveNextUrl(mySiteDocumentLibraryListDefaultViewUrl))
			{
				return;
			}
			HttpCookie httpCookie = null;
			HttpContext current = HttpContext.Current;
			string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "noRedirect");
			if (string.IsNullOrEmpty(value))
			{
				if (current != null)
				{
					httpCookie = current.Request.Cookies["odbnu"];
				}
				if (httpCookie == null || httpCookie.Value != "0" || (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && (SPContext.Current.Web.CurrentUser.IsShareByLinkGuestUser || SPContext.Current.Web.CurrentUser.IsEmailAuthenticationGuestUser)))
				{
					if (!current.Request.UserAgent.StartsWith("ACTIVEMONITORING", StringComparison.InvariantCulture) && !SPUtility.IsSearchRequest(Page.Request))
					{
						SPUserEngagement.WriteLog("OneDriveODBNextUsers", (Dictionary<string, object>)null);
						RedirectToOneDriveNext();
					}
				}
				else
				{
					SPUserEngagement.WriteLog("OneDriveClassicUsers", (Dictionary<string, object>)null);
				}
			}
			else if (current != null)
			{
				httpCookie = new HttpCookie("odbnu", "0");
				httpCookie.HttpOnly = true;
				if (current.Request.IsSecureConnection)
				{
					httpCookie.Secure = true;
				}
				current.Response.Cookies.Add(httpCookie);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(8709076u, ULSCat.msoulscat_SPS_MySiteDocumentLibrary, ex, "MySiteDocLib:OneDriveNextRedirect.OnPreRender");
			throw;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (SPKillSwitch.IsActivated(new Guid("B3D6BF8F-7D98-4CB5-8C01-831FA058EF3C"), "01/15/2016", "OneDriveNextRedirect fix MDS by removing Render behavior"))
		{
			base.Render(output);
		}
	}

	private void RedirectToOneDriveNext()
	{
		SPUtility.Redirect((!SPKillSwitch.IsActivated(new Guid("48F04584-A997-4A0A-98EF-04B14AC3E92D"), "11/01/2015", "OneDriveRedirectURL encoding fix")) ? GetOneDriveNextUrl() : GetOneDriveNextUrl_bad(), (SPRedirectFlags)65, HttpContext.Current);
	}

	private string GetOneDriveNextUrl()
	{
		StringBuilder stringBuilder = new StringBuilder(SPAlternateUrl.ContextUri.AbsolutePath.Substring(0, allASPXRelativeUrlPos));
		stringBuilder.Append(MySiteDocumentLibraryUtil.GetOneDriveNextRelativeUrl());
		string query = Page.Request.Url.Query;
		if (!string.IsNullOrEmpty(query))
		{
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(query);
			string[] allKeys = nameValueCollection.AllKeys;
			for (int i = 0; i < allKeys.Length; i = checked(i + 1))
			{
				string text = allKeys[i];
				stringBuilder.Append((i == 0) ? "#" : "&");
				if ("rootFolder".Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					stringBuilder.Append("id");
				}
				else
				{
					stringBuilder.Append(HttpUtility.UrlEncode(text));
				}
				stringBuilder.Append("=");
				stringBuilder.Append(HttpUtility.UrlEncode(nameValueCollection[text]));
			}
		}
		return stringBuilder.ToString();
	}

	private string GetOneDriveNextUrl_bad()
	{
		string text = string.Empty;
		string query = Page.Request.Url.Query;
		if (!string.IsNullOrEmpty(query))
		{
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(query);
			string value = nameValueCollection.Get("rootFolder");
			if (!string.IsNullOrEmpty(value))
			{
				nameValueCollection.Remove("rootFolder");
				nameValueCollection.Add("id", value);
			}
			text = "#" + nameValueCollection.ToString();
		}
		return SPAlternateUrl.ContextUri.AbsolutePath.Substring(0, allASPXRelativeUrlPos) + MySiteDocumentLibraryUtil.GetOneDriveNextRelativeUrl() + text;
	}
}
