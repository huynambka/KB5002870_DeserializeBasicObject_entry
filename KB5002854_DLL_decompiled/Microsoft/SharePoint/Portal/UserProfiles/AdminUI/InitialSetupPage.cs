using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class InitialSetupPage : PersonalAdminPage
{
	protected Button BtnOK;

	protected Button BtnNoThanks;

	protected PlaceHolder InitialSetupHeading;

	protected PlaceHolder InitialSetupCNHostingHeading;

	protected PlaceHolder PanelMoveDocuments;

	protected PlaceHolder PanelSetPrivacy;

	protected PlaceHolder CNHostingNotification;

	protected CheckBox chkMoveDocuments;

	protected CheckBox chkSetPrivacy;

	protected Literal CNHostingNotificationLiteral;

	protected Literal moveDocDesc;

	private UserProfile _userProfile;

	private bool HasMySite => !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "HasMySite"));

	private string RedirectUrl => SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "RedirectUrl");

	private UserProfile ProfileUser
	{
		get
		{
			if (_userProfile == null)
			{
				try
				{
					_userProfile = ProfileLoader.GetProfileLoader().GetUserProfile(bCreateIfNotExist: false);
				}
				catch (Exception ex)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendLine("Exception while retrieving user profile in Firstrun experience dialog");
					stringBuilder.Append("Message: ");
					stringBuilder.AppendLine(ex.Message);
					stringBuilder.Append("Stack Trace: ");
					stringBuilder.AppendLine(ex.StackTrace);
					ULS.SendTraceTag(2404805u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, stringBuilder.ToString());
				}
			}
			return _userProfile;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		checked
		{
			if (!((Control)(object)this).Page.IsPostBack)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "http://office.microsoft.com/{0}/redir/XT104071484.aspx", new object[1] { "zh-cn" });
				CNHostingNotificationLiteral.Text = string.Format(CultureInfo.CurrentUICulture, SPUtility.GetLocalizedString("$Resources:spscore,MySiteDocLibInitialSetup_CNHostingNotification;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID), new object[2]
				{
					string.Format(CultureInfo.InvariantCulture, "<a href='{0}' class='ms-commandLink ms-my-initialSetup-emphasis-text' target='_blank'>", new object[1] { text }),
					"</a>"
				});
				PanelMoveDocuments.Visible = HasMySite;
				if (PanelMoveDocuments.Visible)
				{
					string text2 = ((SPContext.Current.Web.CurrentUser != null) ? ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName : "");
					ULS.SendTraceTag(5800979u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.Medium, "Displaying First Run Experience to move documents for site: [{0}], user: [{1}]", SPContext.Current.Web.Url, text2);
				}
				if (MySiteFirstRunExperienceWebPart.FirstRunNotificationText == MySiteFirstRunExperienceWebPart.FirstRunNotificationType.IncludeCNHosted)
				{
					CNHostingNotification.Visible = true;
				}
				else if (MySiteFirstRunExperienceWebPart.FirstRunNotificationText == MySiteFirstRunExperienceWebPart.FirstRunNotificationType.CNHostedNoSocial && !HasMySite)
				{
					CNHostingNotification.Visible = true;
					InitialSetupCNHostingHeading.Visible = true;
					InitialSetupHeading.Visible = false;
					BtnNoThanks.Visible = false;
					PanelSetPrivacy.Visible = false;
				}
			}
			moveDocDesc.Text = SPUtility.GetLocalizedString("$Resources:spscore,MySiteDocLibInitialSetup_MoveDocumentsDescription2;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		}
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0022: Expected O, but got Unknown
		if (MySiteFirstRunExperienceWebPart.FirstRunNotificationText == MySiteFirstRunExperienceWebPart.FirstRunNotificationType.CNHostedNoSocial && !HasMySite)
		{
			CloseAndRedirect();
			return;
		}
		SPLongOperation val = null;
		SPLongOperation val2 = new SPLongOperation((Page)(object)this);
		val = val2;
		SPLongOperation val3 = val2;
		try
		{
			string localizedString = SPUtility.GetLocalizedString("$Resources:spscore,Mybrary_FirstRunProgressDialogText2;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
			val.LeadingHTML = "<script type='text/javascript'>\r\n                    var bodyNode = document.getElementById('ms-gearPageBody');\r\n                    if(bodyNode != null)\r\n                    {\r\n                        bodyNode.style.paddingLeft='20px';\r\n                        bodyNode.style.paddingRight='20px';\r\n                    }\r\n                    var titleNode = document.getElementById('ms-gearPageTitle');\r\n                    if (titleNode != null)\r\n                        titleNode.setAttribute('style', 'display:inline !important');</script>" + SPHttpUtility.HtmlEncode(localizedString);
			val.Begin();
			DoSave();
			val.EndScript("window.frameElement.cancelPopUp();");
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	private void DoSave()
	{
		if (PanelMoveDocuments != null && PanelMoveDocuments.Visible && chkMoveDocuments.Checked && base.PersonalWeb != null)
		{
			try
			{
				string text = ((SPContext.Current.Web.CurrentUser != null) ? ((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName : "");
				ULS.SendTraceTag(5800980u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.Medium, "First Run Experience - Moving documents for : [{0}], user: [{1}]", SPContext.Current.Web.Url, text);
				base.PersonalWeb.AllowUnsafeUpdates = true;
				MySiteDocumentMoveHelper mySiteDocumentMoveHelper = new MySiteDocumentMoveHelper(base.PersonalWeb);
				mySiteDocumentMoveHelper.MoveDocsInMysiteToMybrary();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2404807u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, "failed to move docs for {0} with message" + ex.Message + " and callstack " + ex.StackTrace, base.PersonalWeb.Url);
			}
			finally
			{
				base.PersonalWeb.AllowUnsafeUpdates = false;
			}
		}
		if (chkSetPrivacy != null && chkSetPrivacy.Checked)
		{
			try
			{
				ProfileUser.ShareAllSocialData(shareAll: true);
				ULS.SendTraceTag(2404808u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.Medium, "set privacy setting for {0}", SPContext.Current.Web.Url);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(2404809u, ULSCat.msoulscat_SPS_PersonalSiteUpgrade, ULSTraceLevel.High, "failed to set privacy setting in {0} with message" + ex2.Message + " and callstack " + ex2.StackTrace, SPContext.Current.Web.Url);
			}
		}
	}

	protected void BtnNoSetup_Click(object sender, EventArgs e)
	{
		CloseAndRedirect();
	}

	private void CloseAndRedirect()
	{
		SPContext current = SPContext.Current;
		if (current != null && current.IsPopUI)
		{
			((Control)(object)this).Context.Response.Write("<script type='text/javascript'>window.frameElement.cancelPopUp();</script>");
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
		if (!string.IsNullOrWhiteSpace(RedirectUrl))
		{
			SPUtility.Redirect(RedirectUrl, (SPRedirectFlags)64, ((Control)(object)this).Context);
		}
	}
}
