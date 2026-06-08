using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RedirectControl : Control
{
	private enum RenderMessage
	{
		ForPublishedPage,
		ForUnPublishedPage
	}

	private const string MainEditPageFunctionName = "SwitchRedirectPageToEditMode";

	private const string SwitchRedirectPageToEditModePostBackEventArgument = "switchRedirectPageToEdit";

	private RenderMessage message;

	private string onlyURL;

	private bool currentFileIsPublished;

	private bool setHeaderForRedirect;

	private bool pageCheckOutAttempted;

	private int secBeforeRedirect = 5;

	public int SecondsBeforeRedirect
	{
		get
		{
			return secBeforeRedirect;
		}
		set
		{
			secBeforeRedirect = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		CombinedBasePermissions combinedBasePermissions = ConsoleNode.CurrentPermissions();
		SPBasePermissions listItemPermissions = combinedBasePermissions.ListItemPermissions;
		currentFileIsPublished = (int)SPContext.Current.FileLevel == 1;
		string text = null;
		try
		{
			text = ((SPItem)SPContext.Current.ListItem)["RedirectURL"].ToString();
		}
		catch (ArgumentException)
		{
		}
		catch (NullReferenceException)
		{
		}
		if (!string.IsNullOrEmpty(text))
		{
			SPFieldUrlValue val = new SPFieldUrlValue(text);
			if (!string.IsNullOrEmpty(val.Url))
			{
				if (SPContext.Current != null)
				{
					SPSite site = SPContext.Current.Site;
					onlyURL = SPFarm.Local.AlternateUrlCollections.DeserializeUrlFromStorage(val.Url, site.Zone);
				}
				else
				{
					onlyURL = val.Url;
				}
			}
		}
		if (ConsoleNode.UserHasRightsBasedOnEffectiveBasePermissions((SPBasePermissions)4, listItemPermissions, (PermissionMode)0))
		{
			if (currentFileIsPublished && !ConsoleUtilities.IsCurrentlyInSomeEditMode(Page))
			{
				message = RenderMessage.ForPublishedPage;
				setHeaderForRedirect = true;
			}
			else
			{
				message = RenderMessage.ForUnPublishedPage;
			}
		}
		else if (ConsoleNode.UserHasRightsBasedOnEffectiveBasePermissions((SPBasePermissions)1, listItemPermissions, (PermissionMode)0) && !string.IsNullOrEmpty(onlyURL))
		{
			SPUtility.Redirect(onlyURL, (SPRedirectFlags)66, HttpContext.Current);
		}
		CssRegistration.Register("Themable/portal.css");
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (Page.IsPostBack)
		{
			SPList contextualList = ConsoleUtilities.ContextualList;
			if (contextualList != null && contextualList.ForceCheckout && !pageCheckOutAttempted && ConsoleUtilities.IsCurrentlyInSomeEditMode(Page))
			{
				SPFile contextualFile = ConsoleUtilities.ContextualFile;
				if (contextualFile != null && WebPartManager.GetCurrentWebPartManager(Page).Personalization.Scope == PersonalizationScope.Shared)
				{
					if ((int)contextualFile.CheckOutType == 2)
					{
						contextualFile.CheckOut();
						contextualFile.Update();
						if (((object)contextualFile.Level).Equals((object)(SPFileLevel)255))
						{
							message = RenderMessage.ForUnPublishedPage;
							setHeaderForRedirect = false;
						}
					}
					else if (ConsoleUtilities.IsCheckedOutByOtherUser(contextualFile))
					{
						ULS.SendTraceTag(930036021u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Current page can not be edited because it is checked out by another user: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
						returnCheckOutFailedOnEditModeError("AlreadyCheckedOut");
					}
					else
					{
						message = RenderMessage.ForUnPublishedPage;
						setHeaderForRedirect = false;
					}
				}
			}
			pageCheckOutAttempted = true;
		}
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (setHeaderForRedirect)
		{
			string text = "function SwitchRedirectPageToEditMode() { " + ConsoleUtilities.WebPartModeSwitchingJavascript(Page, switchToDesign: true) + Page.ClientScript.GetPostBackEventReference(this, "switchRedirectPageToEdit") + "; }";
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(RedirectControl), "mainEditModeScript", text);
		}
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (setHeaderForRedirect)
		{
			LiteralControl literalControl = new LiteralControl();
			string text = "<meta http-equiv=\"refresh\" content=\"" + secBeforeRedirect + "; url=" + HttpEncodingUtility.HtmlAttributeEncode(onlyURL) + "\" />";
			literalControl.Text = SPHttpUtility.NoEncode(text);
			Page.Header.Controls.Add(literalControl);
		}
		base.CreateChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		switch (message)
		{
		case RenderMessage.ForPublishedPage:
			text = Resources.GetFormattedString("RedirectPagePublishedPageMessage", SPHttpUtility.HtmlEncode(onlyURL), secBeforeRedirect.ToString(CultureInfo.InvariantCulture.NumberFormat));
			text3 += "<a class = \"ms-redirectControl\" id=\"openPageInEditMode\" href=\"javascript:SwitchRedirectPageToEditMode();\">";
			text3 += Resources.GetString("RedirectPagePublishedPageMessageHyperLinkText");
			text3 += "</a>";
			writer.Write("<div class=\"ms-redirectControl\">" + text + "</div>");
			writer.Write("<div>" + text3 + "</div>");
			break;
		case RenderMessage.ForUnPublishedPage:
			text = Resources.GetString("RedirectPageunPublishedPageMessage");
			if (!string.IsNullOrEmpty(onlyURL))
			{
				string text4 = text3;
				text3 = text4 + "<a class = \"ms-redirectControl\" target=\"_blank\" href=\"" + HttpEncodingUtility.HtmlAttributeEncode(onlyURL) + "\" title=\"" + Resources.GetString("RedirectPageunPublishedPageMessageHyperLinkToolTip") + "\">" + Resources.GetString("RedirectPageunPublishedPageMessageHyperLinkText") + "</a>";
			}
			text2 = Resources.GetFormattedString("RedirectPageunPublishedPageMessagePreviewMessage", text3);
			writer.Write("<div class=\"ms-redirectControl\">" + text + "</div>");
			writer.Write("<div class=\"ms-redirectControl\">" + text2 + "</div>");
			break;
		}
		writer.Write("<br/>");
		base.Render(writer);
	}

	private static void returnCheckOutFailedOnEditModeError(string errorMessageName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)ConsoleUtilities.GetContextualFormModeFromPostedForm() != 1)
		{
			HttpContext current = HttpContext.Current;
			SPUtility.Redirect(ConsoleUtilities.AddQueryStringParameterToUrl(ConsoleUtilities.CleanDisplayModeUrl(CommonUtilities.CurrentUri.AbsoluteUri), "AuthoringError", errorMessageName), (SPRedirectFlags)0, current);
		}
		else
		{
			SPUtility.TransferToErrorPage(Resources.GetFormattedString("CheckOutFailedGetRequestExceptionCase"));
		}
	}
}
