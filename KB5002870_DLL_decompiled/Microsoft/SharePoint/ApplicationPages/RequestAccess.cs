using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class RequestAccess : UnsecuredLayoutsPageBase
{
	private const int iMessageMaxLength = 2000;

	protected HtmlTextArea txtareaMessage;

	protected HtmlInputButton btnSendRequest;

	protected Label LabelUserName;

	private string m_strListID;

	protected override void OnLoad(EventArgs e)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		CodeToRunElevated val = null;
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		if (!((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication.RequestAccessEnabled || !((UnsecuredLayoutsPageBase)this).Web.RequestAccessEnabled)
		{
			RedirectToErrorPage();
		}
		if (SPRequestParameterUtility.QueryStringEquals(((Page)this).Request, "type", "list", StringComparison.Ordinal))
		{
			m_strListID = SPRequestParameterUtility.TryGetValueCheckType<Guid>(((Page)this).Request, "name");
			if (m_strListID == null)
			{
				RedirectToErrorPage();
			}
			else
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						//IL_001b: Unknown result type (might be due to invalid IL or missing references)
						//IL_0021: Expected O, but got Unknown
						SPSite val2 = new SPSite(SPFarm.Local, new Uri(((UnsecuredLayoutsPageBase)this).Site.Url), true, SPSecurity.GetDefaultUserToken());
						try
						{
							SPWeb val3 = val2.OpenWeb(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl);
							try
							{
								SPList val4 = val3.Lists[new Guid(m_strListID)];
								if (!val4.RequestAccessEnabled)
								{
									RedirectToErrorPage();
								}
							}
							finally
							{
								((IDisposable)val3)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
		}
		if (((Page)this).IsPostBack)
		{
			DoOperation();
		}
		else
		{
			LabelUserName.Text = SPHttpUtility.HtmlEncode(((Control)(object)this).Context.User.Identity.Name);
		}
	}

	private void DoOperation()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (txtareaMessage.Value.Length <= 2000)
		{
			if (SendEmail())
			{
				SPUtility.Redirect("confirmation.aspx?ConfirmationID=RequestAccessSent", (SPRedirectFlags)5, ((Control)(object)this).Context);
				return;
			}
			throw new SPException(SPResource.GetString("EmailNotSent", new object[0]));
		}
		throw new SPException(SPResource.GetString("ReqAccIncorrectParams", new object[0]));
	}

	private bool SendEmail()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		string text = ((Control)(object)this).Context.User.Identity.Name;
		SPIisSettings iisSettingsWithFallback = ((UnsecuredLayoutsPageBase)this).Site.WebApplication.GetIisSettingsWithFallback(((UnsecuredLayoutsPageBase)this).Site.Zone);
		if (iisSettingsWithFallback.UseClaimsAuthentication)
		{
			text = SPClaimProviderManager.Local.GetUserIdentifierEncodedClaim(((Control)(object)this).Context.User.Identity);
		}
		string text2 = SPHttpUtility.UrlKeyValueEncode(text);
		bool flag = m_strListID == null;
		try
		{
			text = text + " (" + SPUtility.GetFullNameFromLogin(((UnsecuredLayoutsPageBase)this).Site, text) + ")";
		}
		catch
		{
		}
		try
		{
			string serverRelativeUrl = ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl;
			serverRelativeUrl = SPUtility.GetFullUrl(((UnsecuredLayoutsPageBase)this).Web.Site, serverRelativeUrl);
			string serverRelativeUrl2 = ((UnsecuredLayoutsPageBase)this).Web.FirstUniqueAncestorWeb.ServerRelativeUrl;
			serverRelativeUrl2 = SPUtility.GetFullUrl(((UnsecuredLayoutsPageBase)this).Web.Site, serverRelativeUrl2);
			string text3 = SPHttpUtility.HtmlEncode(txtareaMessage.Value);
			string text4 = "";
			string text5 = serverRelativeUrl + "/" + SPUtility.ContextLayoutsFolder + "/";
			string text6 = serverRelativeUrl2 + "/" + SPUtility.ContextLayoutsFolder + "/";
			text4 = ((!flag) ? ("<a href = \"" + SPHttpUtility.UrlPathEncode(text5 + "aclinv.aspx", true) + "?users=" + text2 + "&obj=" + SPHttpUtility.UrlKeyValueEncode(m_strListID) + ",list\">") : ("<a href = \"" + SPHttpUtility.UrlPathEncode(text6 + "aclinv.aspx", true) + "?users=" + text2 + "\">"));
			string text7 = "";
			if (text3.Trim() != "")
			{
				text7 = SPHttpUtility.HtmlEncode(SPResource.GetString("RequestAccessEmailBody4", new object[1] { text })) + "<BR/>" + text3.Replace("\n", "<BR/>") + "<BR/><BR/>";
			}
			string text8 = string.Format(SPHttpUtility.HtmlEncode(SPResource.GetString(flag ? "RequestAccessEmailBody1" : "RequestAccessEmailBody1List", new object[1] { text.Replace("{", "{{").Replace("}", "}}") })), "<a href = \"" + SPHttpUtility.UrlPathEncode(serverRelativeUrl, true) + "\">" + SPHttpUtility.HtmlEncode(serverRelativeUrl) + "</a>") + "<BR/><BR/>" + SPHttpUtility.HtmlEncode(SPResource.GetString("RequestAccessEmailBody1b", new object[0])) + "<BR/><BR/>- " + text4 + SPHttpUtility.HtmlEncode(SPResource.GetString(flag ? "RequestAccessEmailBody2" : "RequestAccessEmailBody2List", new object[1] { text })) + "</a><BR/><BR/>- <a href = \"" + SPHttpUtility.UrlPathEncode((flag ? text6 : text5) + "setrqacc.aspx", true) + "?type=" + SPHttpUtility.UrlKeyValueEncode(flag ? "web" : "list") + (flag ? "" : ("&name=" + SPHttpUtility.UrlKeyValueEncode(m_strListID))) + "\">" + SPHttpUtility.HtmlEncode(SPResource.GetString(flag ? "RequestAccessEmailBody3" : "RequestAccessEmailBody3List", new object[0])) + "</a><BR/><BR/>" + text7 + SPHttpUtility.HtmlEncode(SPResource.GetString("DoNotReplyText", new object[0]));
			return SPUtility.SendRequestAccessToOwner(((UnsecuredLayoutsPageBase)this).Web, (SPObjectType)(!flag), m_strListID, text8);
		}
		catch (Exception)
		{
			return false;
		}
	}

	private void RedirectToErrorPage()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		throw new SPException(SPResource.GetString("RequestAccessMessage1", new object[0]) + "\n\n" + SPResource.GetString("RequestAccessMessage3", new object[0]));
	}
}
