using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class BasePublishingPage : LayoutsPageBase
{
	protected const string DialogClosingScript = "window.frameElement.commitPopup({0});";

	internal const string FinishUrlParameterName = "Source";

	internal const string CancelUrlParameterName = "CancelSource";

	private const string PublishingUrlReferrer = "__PublishingUrlReferrer";

	private const string PublishingCancelUrl = "__PublishingCancelUrl";

	private PublishingWeb contextPublishingWeb;

	private string finishUrl;

	private string referrerUrl;

	private SPRegionalSettings contextRegionalSettings;

	internal PublishingWeb CurrentPublishingWeb => contextPublishingWeb;

	internal SPRegionalSettings CurrentRegionalSettings => contextRegionalSettings;

	protected bool RequestComesFromADialog => ((Page)this).Request.QueryString["IsDlg"] == "1";

	internal virtual string FinishUrl
	{
		get
		{
			string text = SPHttpUtility.UrlPathDecode(((Page)this).Request.QueryString["Source"], false);
			if (text == null)
			{
				text = ((finishUrl != null) ? finishUrl : referrerUrl);
			}
			return text;
		}
		set
		{
			finishUrl = value;
		}
	}

	internal virtual string AlternateUrl => contextPublishingWeb.Web.ServerRelativeUrl;

	internal virtual string CancelUrl
	{
		get
		{
			string text = SPHttpUtility.UrlPathDecode(((Page)this).Request.QueryString["CancelSource"], false);
			if (text == null)
			{
				string text2 = ((Control)(object)this).ViewState["__PublishingCancelUrl"] as string;
				if (string.IsNullOrEmpty(text2))
				{
					return referrerUrl;
				}
				return text2;
			}
			return text;
		}
		set
		{
			((Control)(object)this).ViewState["__PublishingCancelUrl"] = value;
		}
	}

	public BasePublishingPage()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)1;
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		((Page)this).Response.Cache.SetCacheability(HttpCacheability.NoCache);
		SPContext context = SPContext.GetContext(HttpContext.Current);
		contextRegionalSettings = context.RegionalSettings;
		contextPublishingWeb = PublishingWeb.GetPublishingWeb(context.Web);
		if (contextPublishingWeb == null)
		{
			throw new InvalidOperationException(Resources.GetString("ErrorContextSiteNotCreated"));
		}
		if (!((Page)this).IsPostBack)
		{
			try
			{
				if (((Page)this).Request.UrlReferrer != null)
				{
					string text = SPUtility.GetWebLayoutsFolder(contextPublishingWeb.Web) + "settings.aspx";
					referrerUrl = text;
					((Control)(object)this).ViewState["__PublishingUrlReferrer"] = referrerUrl;
				}
				return;
			}
			catch (UriFormatException)
			{
				ULS.SendTraceTag(946304885u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "BasePublishingPage.OnLoad: UrlReferrer could not parse '{0}'", ((Page)this).Request.RawUrl);
				return;
			}
		}
		referrerUrl = ((Control)(object)this).ViewState["__PublishingUrlReferrer"] as string;
	}

	protected void CloseDialog(string returnValue)
	{
		((Page)this).Response.Write("<script type='text/javascript'>" + string.Format(CultureInfo.InvariantCulture, "window.frameElement.commitPopup({0});", new object[1] { returnValue }) + "</script>");
		((Page)this).Response.Flush();
		((Page)this).Response.End();
	}

	protected void CloseDialog()
	{
		CloseDialog(string.Empty);
	}

	protected void ConfigureCancelButton(Button cancelButton)
	{
		if (RequestComesFromADialog)
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "closeDialogScript", "function closeDialog(){ if(typeof(window.frameElement) != 'undefined' && window.frameElement != null) { window.frameElement.cancelPopUp(); return false; } }");
			cancelButton.UseSubmitBehavior = false;
			cancelButton.OnClientClick = "javascript: return closeDialog();";
		}
	}

	protected void HandleCancelButtonClick(object sender, EventArgs e)
	{
		if (((Page)this).Request.QueryString["IsDlg"] == "1")
		{
			CloseDialog();
		}
		else
		{
			RedirectToCancelUrl();
		}
	}

	internal void CloseDialogOrRedirectToFinishUrl(SPRedirectFlags flags = (SPRedirectFlags)0)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		CloseDialogOrRedirectToFinishUrl(string.Empty, flags);
	}

	internal void CloseDialogOrRedirectToFinishUrl(string returnValue, SPRedirectFlags flags = (SPRedirectFlags)0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (RequestComesFromADialog)
		{
			CloseDialog(returnValue);
		}
		else
		{
			RedirectToFinishUrl(flags);
		}
	}

	internal void RedirectToFinishUrl(SPRedirectFlags flags = (SPRedirectFlags)0)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (FinishUrl != null)
		{
			SPUtility.Redirect(FinishUrl, flags, ((Control)(object)this).Context);
		}
		else
		{
			SPUtility.Redirect(AlternateUrl, flags, ((Control)(object)this).Context);
		}
	}

	internal void RedirectToCancelUrl()
	{
		if (CancelUrl != null)
		{
			SPUtility.Redirect(CancelUrl, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
		else
		{
			SPUtility.Redirect(AlternateUrl, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
	}
}
