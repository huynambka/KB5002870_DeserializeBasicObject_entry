using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class WebsiteAccessControlDialog : BasePublishingPage
{
	internal class AccessControlDialogState
	{
		internal enum DialogState
		{
			Draft,
			MakePublic,
			Public,
			MakePrivate,
			Private
		}

		private DialogState currentStage;

		internal DialogState CurrentStage => currentStage;

		internal AccessControlDialogState(string dialogStepFromQueryString, Func<bool> anonymousChecker, Func<bool> hasDraftChecker)
		{
			CommonUtilities.ConfirmNotNull(anonymousChecker, "anonymousChecker");
			CommonUtilities.ConfirmNotNull(hasDraftChecker, "hasDraftChecker");
			InitializeState(dialogStepFromQueryString, anonymousChecker, hasDraftChecker);
		}

		internal void InitializeState(string dialogStepFromQueryString, Func<bool> anonymousChecker, Func<bool> hasDraftChecker)
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Invalid comparison between Unknown and I4
			if (string.Equals(dialogStepFromQueryString, DialogState.Draft.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				if (anonymousChecker())
				{
					currentStage = DialogState.Public;
				}
				else
				{
					currentStage = ((!hasDraftChecker()) ? DialogState.MakePublic : DialogState.Draft);
				}
			}
			else if (string.Equals(dialogStepFromQueryString, DialogState.MakePublic.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				currentStage = ((!anonymousChecker()) ? DialogState.MakePublic : DialogState.Public);
			}
			else if (string.Equals(dialogStepFromQueryString, DialogState.Public.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				currentStage = DialogState.Public;
			}
			else if (string.Equals(dialogStepFromQueryString, DialogState.MakePrivate.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				currentStage = (((int)SPContext.Current.Web.AnonymousState == 2) ? DialogState.MakePrivate : DialogState.Private);
			}
			else if (string.Equals(dialogStepFromQueryString, DialogState.Private.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				currentStage = DialogState.Private;
			}
		}

		internal static DialogState GetNextStage(DialogState stage)
		{
			return stage switch
			{
				DialogState.Draft => DialogState.MakePublic, 
				DialogState.MakePublic => DialogState.Public, 
				DialogState.MakePrivate => DialogState.Private, 
				_ => DialogState.Draft, 
			};
		}
	}

	protected Literal sbwDialogTitle;

	protected Literal sbwDialogDescription;

	protected Button btnConfirm;

	protected Button btnCancel;

	private AccessControlDialogState dialogState;

	private AccessControlDialogState.DialogState currentStage
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["SBWAccessControlDialogStage"];
			return (AccessControlDialogState.DialogState)obj;
		}
		set
		{
			((Control)(object)this).ViewState["SBWAccessControlDialogStage"] = value;
		}
	}

	protected override SPBasePermissions RightsRequired => CommonUtilities.DesignerRequiredRightsMask;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Page)(object)this).IsPostBack)
		{
			RegisterScripts();
			InitializeDialog();
		}
	}

	protected void BtnCancelClick(object sender, EventArgs e)
	{
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		if (((Page)(object)this).Request.QueryString["IsDlg"] == "1")
		{
			CloseDialog();
			return;
		}
		FinishUrl = base.CurrentPublishingWeb.Web.ServerRelativeUrl;
		SPUtility.Redirect(FinishUrl, (SPRedirectFlags)0, ((Control)(object)this).Context);
	}

	protected void BtnConfirmClick(object sender, EventArgs e)
	{
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		ChangeAccessLevel();
		NavigateToNextStage();
	}

	private void RegisterScripts()
	{
		string text = "(function (ns) {\r\n  \t                    var EnableAnonymousAccess  = function ()\r\n                        {\r\n                            window.top.g_sbwSiteLaunchRibbonFlag = '1';\r\n                        }, \r\n                        \r\n                        DisableAnonymousAccess  = function ()\r\n                        {\r\n                            window.top.g_sbwSiteLaunchRibbonFlag = '0';\r\n                        };\r\n                        \r\n                        ns.EnableAnonymousAccess = EnableAnonymousAccess;\r\n                        ns.DisableAnonymousAccess = DisableAnonymousAccess;\r\n                        \r\n                        })(window); ";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "SiteAccessLevel", text);
	}

	private void InitializeDialog()
	{
		string dialogStepFromQueryString = ((Page)(object)this).Request.QueryString["stage"];
		dialogState = new AccessControlDialogState(dialogStepFromQueryString, () => IsAnonymousAccessOn(((UnsecuredLayoutsPageBase)this).Web), () => HasDraftInPageLibrary(base.CurrentPublishingWeb));
		currentStage = dialogState.CurrentStage;
		switch (currentStage)
		{
		case AccessControlDialogState.DialogState.Draft:
		{
			sbwDialogTitle.Text = Resources.GetString("SmallBusinessWebsiteAccessControlDraftDialogTitle");
			string text = string.Format(CultureInfo.InvariantCulture, "<a href=\"{1}\" />{0}</a>", new object[2]
			{
				Resources.GetString("SmallBusinessWebsiteAccessControlGoToPageLibraryText"),
				base.CurrentPublishingWeb.PagesList.DefaultViewUrl
			});
			sbwDialogDescription.Text = string.Format(CultureInfo.InvariantCulture, Resources.GetString("SmallBusinessWebsiteAccessControlDraftDialogDescription"), new object[1] { text });
			btnConfirm.Text = Resources.GetString("SmallBusinessWebsiteAccessControlSkipButtonText");
			break;
		}
		case AccessControlDialogState.DialogState.MakePublic:
			sbwDialogTitle.Text = Resources.GetString("SmallBusinessWebsiteAccessControlMakePublicDialogTitle");
			sbwDialogDescription.Text = Resources.GetString("SmallBusinessWebsiteAccessControlMakePublicDialogDescription");
			btnConfirm.Text = Resources.GetString("SmallBusinessWebsiteAccessControlMakePublicText");
			btnConfirm.Attributes["onClick"] = "javascript:window.EnableAnonymousAccess()";
			break;
		case AccessControlDialogState.DialogState.Public:
			sbwDialogTitle.Text = Resources.GetString("SmallBusinessWebsiteAccessControlPublicStatusText");
			sbwDialogDescription.Text = Resources.GetString("SmallBusinessWebsiteAccessControlPublicDialogDescription");
			btnConfirm.Visible = false;
			btnCancel.Text = Resources.GetString("SmallBusinessWebsiteAccessControlCloseButtonText");
			break;
		case AccessControlDialogState.DialogState.MakePrivate:
			sbwDialogTitle.Text = Resources.GetString("SmallBusinessWebsiteAccessControlMakePrivateDialogTitle");
			sbwDialogDescription.Text = Resources.GetString("SmallBusinessWebsiteAccessControlMakePrivateDialogDescription");
			btnConfirm.Text = Resources.GetString("SmallBusinessWebsiteAccessControlMakePrivateText");
			btnConfirm.Attributes["onClick"] = "javascript:window.DisableAnonymousAccess()";
			break;
		case AccessControlDialogState.DialogState.Private:
			sbwDialogTitle.Text = Resources.GetString("SmallBusinessWebsiteAccessControlPrivateStatusText");
			sbwDialogDescription.Text = Resources.GetString("SmallBusinessWebsiteAccessControlPrivateDialogDescription");
			btnConfirm.Visible = false;
			btnCancel.Text = Resources.GetString("SmallBusinessWebsiteAccessControlCloseButtonText");
			break;
		}
	}

	private void ChangeAccessLevel()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(SPContext.Current, "SPContext.Current");
		SPWeb web = SPContext.Current.Web;
		CommonUtilities.ConfirmNotNull(web, "SPContext.Current.Web");
		if (currentStage == AccessControlDialogState.DialogState.MakePublic)
		{
			web.AnonymousState = (WebAnonymousState)2;
			web.AnonymousPermMask64 = SmallBusinessWebsiteFeature.PublicSitesAnonymousRightsMask;
			web.Update();
			SPUserEngagement.WriteLog("PublicSite-MakeOnline", (Dictionary<string, object>)null);
			ULS.SendTraceTag(1886033u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Enable anonymous access on {0}", web.Url);
		}
		else if (currentStage == AccessControlDialogState.DialogState.MakePrivate)
		{
			web.AnonymousState = (WebAnonymousState)0;
			web.Update();
			SPUserEngagement.WriteLog("PublicSite-MakeOffline", (Dictionary<string, object>)null);
			ULS.SendTraceTag(1886034u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Disable anonymous access on {0}", web.Url);
		}
	}

	private void NavigateToNextStage()
	{
		SPUtility.Redirect("WebsiteAccessControlDialog.aspx?stage=" + AccessControlDialogState.GetNextStage(currentStage), (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	private static bool IsAnonymousAccessOn(SPWeb web)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		CommonUtilities.ConfirmNotNull(web, "web");
		return (int)web.AnonymousState == 2;
	}

	private static bool HasDraftInPageLibrary(PublishingWeb publishingWeb)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		CommonUtilities.ConfirmNotNull(publishingWeb, "publishingWeb");
		SPList pagesList = publishingWeb.PagesList;
		if (pagesList == null)
		{
			return false;
		}
		foreach (SPListItem item in (SPBaseCollection)pagesList.Items)
		{
			SPListItem val = item;
			if ((int)val.File.Level == 2)
			{
				return true;
			}
		}
		return false;
	}
}
