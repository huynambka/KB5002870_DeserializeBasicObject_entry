using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.SiteDirectory;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.SiteAdmin;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class LinksCheckerJobSettings : GlobalAdminPageBase
{
	protected InputFormTextBox ViewUrlsTextBox;

	protected InputFormCheckBox UpdateSitePropertiesCheckBox;

	protected InputFormCustomValidator ViewUrlsValidator;

	protected override void OnLoad(EventArgs e)
	{
		string text = "\r\n\t\t        AttachEvent('submit', Sharepoint_CheckForExistingPost, document.forms[0]);\r\n\t\t        var PostInProgress = false;\r\n\t\t        function Sharepoint_CheckForExistingPost()\r\n\t\t        {\r\n                    if (PostInProgress) \r\n\t\t\t        {\r\n\t\t\t\t        event.returnValue = false;\r\n\t\t\t\t        window.status = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)5505)) + "';\r\n\t\t\t        }\r\n\t\t\t        else \r\n\t\t\t        {\r\n\t\t\t\t        PostInProgress = true;\r\n\t\t\t        }\r\n\t\t        }\r\n";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "PageBaseCheckPostCheck", text);
		((GlobalAdminPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			PopulateViewUrls();
			string urlReferer = PageInfo.GetPageInfo().UrlReferer;
			if (urlReferer != null && urlReferer.Length > 0 && SPUrlUtility.IsProtocolAllowed(urlReferer))
			{
				((Control)(object)this).ViewState["Referrer"] = urlReferer;
			}
			else
			{
				((Control)(object)this).ViewState["Referrer"] = "/";
			}
		}
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		if (((Control)(object)this).Page.IsValid)
		{
			SaveViewUrls();
			RedirectToReferrer();
		}
	}

	private void RedirectToReferrer()
	{
		if (((Control)(object)this).ViewState["Referrer"] != null)
		{
			SPUtility.Redirect(((Control)(object)this).ViewState["Referrer"].ToString(), (SPRedirectFlags)64, HttpContext.Current);
		}
	}

	private void PopulateViewUrls()
	{
		SPTimerService timerService = SPFarm.Local.TimerService;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)timerService)
		{
			LinksCheckerJob value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)timerService).JobDefinitions).GetValue<LinksCheckerJob>("SPS-SiteDirectoryLinksChecker");
			if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
			{
				((TextBox)(object)ViewUrlsTextBox).Text = value.SiteDirectoryConfig;
				((CheckBox)(object)UpdateSitePropertiesCheckBox).Checked = value.IsMetaDataSyncEnabled;
			}
			return;
		}
		throw new LinksCheckerException(StringResourceManager.GetString((LocStringId)7157));
	}

	protected void ValidateViewUrls(object sender, ServerValidateEventArgs e)
	{
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		string text = ((TextBox)(object)ViewUrlsTextBox).Text;
		if (text == null || string.IsNullOrEmpty(text.Trim()))
		{
			return;
		}
		string[] array = text.Split(',');
		if (array.Length == 0)
		{
			e.IsValid = false;
			((BaseValidator)(object)ViewUrlsValidator).ErrorMessage = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6588));
			return;
		}
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text2.Trim()))
			{
				continue;
			}
			SPWeb currentWeb = null;
			SPList list = null;
			SPView val = null;
			try
			{
				val = SiteDirectoryUtil.GetViewHierarchy(text2, out currentWeb, out list);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947352371u, ULSCat.msoulscat_SPS_SiteDirectory, ULSTraceLevel.High, "An exception occurred in LinksCheckerJobSettings.ValidateViewUrls(): {0}", ex.ToString());
				e.IsValid = false;
				((BaseValidator)(object)ViewUrlsValidator).ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6589), new object[1] { text2.Trim() }));
				break;
			}
			finally
			{
				SPSite val2 = null;
				if (currentWeb != null)
				{
					val2 = currentWeb.Site;
					currentWeb.Close();
				}
				if (val2 != null)
				{
					val2.Close();
				}
			}
			if (val == null)
			{
				e.IsValid = false;
				((BaseValidator)(object)ViewUrlsValidator).ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)6589), new object[1] { text2.Trim() }));
				break;
			}
		}
	}

	private void SaveViewUrls()
	{
		string text = ((TextBox)(object)ViewUrlsTextBox).Text;
		SPTimerService timerService = SPFarm.Local.TimerService;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)timerService)
		{
			LinksCheckerJob linksCheckerJob = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)timerService).JobDefinitions).GetValue<LinksCheckerJob>("SPS-SiteDirectoryLinksChecker");
			if ((SPPersistedObject)null == (SPPersistedObject)(object)linksCheckerJob)
			{
				linksCheckerJob = new LinksCheckerJob((SPService)(object)timerService);
				linksCheckerJob.SetDefaults();
			}
			linksCheckerJob.SiteDirectoryConfig = text;
			linksCheckerJob.IsMetaDataSyncEnabled = ((CheckBox)(object)UpdateSitePropertiesCheckBox).Checked;
			((SPPersistedObject)linksCheckerJob).Update();
			return;
		}
		throw new LinksCheckerException(StringResourceManager.GetString((LocStringId)7157));
	}
}
