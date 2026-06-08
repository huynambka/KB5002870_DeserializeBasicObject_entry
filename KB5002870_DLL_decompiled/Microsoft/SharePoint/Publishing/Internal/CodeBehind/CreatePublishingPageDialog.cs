using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class CreatePublishingPageDialog : BasePublishingPage
{
	private string folderUrl;

	private string pageTitle;

	protected Label targetLibraryLabel;

	protected Label nameLabel;

	protected TextBox nameInput;

	protected Label nameAdjustmentLabel;

	protected DocumentLibraryFileExistValidator fileExistValidator;

	protected Button createButton;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		base.OnLoad(e);
		fileExistValidator.DocumentLibrary = (SPDocumentLibrary)base.CurrentPublishingWeb.PagesList;
		string text = ((Page)(object)this).Request.QueryString.Get("Name");
		folderUrl = ((Page)(object)this).Request.QueryString.Get("RootFolder");
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (!string.IsNullOrEmpty(text))
			{
				nameInput.Text = text;
				nameInput.Visible = false;
				nameAdjustmentLabel.Visible = false;
				nameLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateWebPageWithName", new object[1] { text }));
				createButton.Focus();
			}
			else
			{
				if (base.CurrentPublishingWeb.GetBooleanProperty("__AllowSpacesInNewPageName", defaultValue: false))
				{
					nameAdjustmentLabel.Visible = false;
				}
				nameLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateWebPageNewPageName", new object[0]));
				nameInput.Focus();
			}
			nameInput.MaxLength = 123;
			SPList pagesList = base.CurrentPublishingWeb.PagesList;
			targetLibraryLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateWebPageTargetLibrary", new object[1] { pagesList.Title }));
		}
		else if (!base.CurrentPublishingWeb.GetBooleanProperty("__AllowSpacesInNewPageName", defaultValue: false))
		{
			pageTitle = nameInput.Text;
			if (pageTitle.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
			{
				pageTitle = pageTitle.Remove(checked(pageTitle.Length - ".aspx".Length));
			}
			if (nameInput.Visible)
			{
				nameInput.Text = nameInput.Text.Replace(' ', '-');
			}
		}
	}

	protected void CreateButton_Click(object sender, EventArgs e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		BeginOperation val = null;
		string requestedName = nameInput.Text;
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		if (val == null)
		{
			val = (BeginOperation)delegate(SPLongOperation longOperation)
			{
				PublishingWeb currentPublishingWeb = base.CurrentPublishingWeb;
				PublishingPage publishingPage = null;
				if (!requestedName.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
				{
					requestedName += ".aspx";
				}
				if (string.IsNullOrEmpty(folderUrl))
				{
					publishingPage = currentPublishingWeb.AddPublishingPage(requestedName, currentPublishingWeb.DefaultPageLayout);
				}
				else
				{
					SPFolder val2 = null;
					string text = CommonUtilities.ConcatUrls(folderUrl, requestedName);
					SPUtility.CreateParentFoldersForFile(currentPublishingWeb.PagesList, text, false);
					val2 = currentPublishingWeb.Web.GetFolder(folderUrl);
					publishingPage = currentPublishingWeb.AddPublishingPage(requestedName, currentPublishingWeb.DefaultPageLayout, val2);
				}
				if (publishingPage != null && pageTitle != null)
				{
					publishingPage.Title = pageTitle;
					publishingPage.Update();
				}
				FinishUrl = ConsoleUtilities.DesignModeUrl(publishingPage.ListItem.File.ServerRelativeUrl);
				if (!string.IsNullOrEmpty(((Page)(object)this).Request.QueryString.Get("IsDlg")))
				{
					longOperation.EndScript("window.frameElement.navigateParent('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(FinishUrl, false)) + "');");
				}
				else
				{
					longOperation.End(FinishUrl);
				}
			};
		}
		SPLongOperation.Begin(val);
	}
}
