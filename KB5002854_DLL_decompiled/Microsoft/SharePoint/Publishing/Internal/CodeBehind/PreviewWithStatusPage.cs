using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.Mobile;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class PreviewWithStatusPage : BasePublishingPage
{
	protected HtmlGenericControl messageBox;

	protected HtmlGenericControl previewFrame;

	protected EncodedLiteral pageTitleLiteral;

	protected HyperLink snippetGalleryLink;

	protected HyperLink fileLocationLink;

	private FileWithStatus fileWithStatus;

	private AssociatedFile associatedFile;

	private DesignFile designFile;

	private List<FileMessage> messages;

	private SPListItem editableItem;

	private string createNewPageQueryString;

	protected override SPBasePermissions RightsRequired => CommonUtilities.DesignerRequiredRightsMask;

	protected override void OnInit(EventArgs e)
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		string text = ((Page)(object)this).Request.QueryString["Url"];
		if (text == null)
		{
			return;
		}
		SPWeb web = SPContext.Current.Web;
		editableItem = AssociatedFile.GetEditableListItem(web, CommonUtilities.ConcatUrls(web.ServerRelativeUrl, text));
		fileWithStatus = DesignUtilities.GetFileWithStatus(web, editableItem);
		associatedFile = fileWithStatus as AssociatedFile;
		if (associatedFile != null)
		{
			associatedFile.LoadConversionMessagesFromNonEditableListItem();
		}
		designFile = associatedFile as DesignFile;
		if (designFile != null)
		{
			snippetGalleryLink.NavigateUrl = designFile.GetGalleryPath(designFile.GetServerRelativeNonEditablePath());
		}
		else
		{
			snippetGalleryLink.Visible = false;
		}
		string text2 = DesignUtilities.GetMasterPageGalleryRelativeUrl(associatedFile.GetEditablePath(editableItem.Url)).Replace("/", "\\");
		string text3 = "FileLocation.aspx?location=" + SPHttpUtility.UrlKeyValueEncode(text2);
		fileLocationLink.NavigateUrl = text3;
		fileLocationLink.Attributes["onclick"] = "javascript:openDialog('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "', function(dialogResult, returnValue){});return false;";
		if (!((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		string text4 = ((Page)(object)this).Request.Form["changedUrl"];
		if (text4 != null && !string.IsNullOrEmpty(text4))
		{
			string text5 = TaxonomyNavigation.GetPageUrlForFriendlyUrl(((UnsecuredLayoutsPageBase)this).Site, text4);
			if (string.IsNullOrEmpty(text5))
			{
				text5 = text4;
			}
			SPWeb val = ((UnsecuredLayoutsPageBase)this).Site.OpenWeb(text5, false);
			SPListItem listItem;
			try
			{
				listItem = val.GetListItem(text5);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (listItem != null)
			{
				Uri uri = new Uri(text4);
				string text6 = uri.AbsolutePath;
				string query = uri.Query;
				if (query.IndexOf("DisplayMode", StringComparison.OrdinalIgnoreCase) >= 0 && query.IndexOf("ControlMode", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					createNewPageQueryString = query;
				}
				else
				{
					text6 += query;
				}
				associatedFile.SpecifiedPreviewUrl = text6;
			}
		}
		else if (text4 != null)
		{
			associatedFile.SpecifiedPreviewUrl = "";
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ComponentRibbonHelper.RegisterHtmlDesignerClientScript(((Control)(object)this).Page);
		SetScriptOnChangePreviewMenuItem();
		string text = associatedFile.GetPreviewPath();
		if (!string.IsNullOrEmpty(createNewPageQueryString))
		{
			text = ((text.IndexOf("?", StringComparison.OrdinalIgnoreCase) < 0) ? (text + createNewPageQueryString) : (text + createNewPageQueryString.Replace("?", "&")));
		}
		string[] queryStringKeysToTransfer = new string[2]
		{
			"OverrideMasterPageUrl",
			Microsoft.SharePoint.Publishing.Mobile.Constants.QueryStringAndCookieKey
		};
		previewFrame.Attributes["src"] = TransferQueryStrings(text, queryStringKeysToTransfer);
		messages = fileWithStatus.Messages();
		foreach (FileMessage message in messages)
		{
			messageBox.Controls.Add(message.RenderingControl);
		}
		((Literal)(object)pageTitleLiteral).Text = SPHttpUtility.HtmlEncode(Resources.GetFormattedString("HtmlDesignPreviewWithStatusPageTitle", editableItem.Name));
	}

	private void SetScriptOnChangePreviewMenuItem()
	{
		Control control = ((Control)(object)this).Page.FindControl("previewToolBarMenuControl");
		Control control2 = control.Controls[0].FindControl("chagePreviewMenuTemplate");
		StringBuilder stringBuilder = new StringBuilder(SiteAdminUrls.GetUrl(SiteAdminPages.CreatePageDialog));
		stringBuilder.Append("?shouldRedirectPage=0&fromPreview=1");
		if (designFile != null && designFile.DesignType == DesignFile.DesignFileType.PageLayout)
		{
			stringBuilder.Append("&PLUrl=");
			stringBuilder.Append(designFile.GetNonEditablePath());
		}
		Control control3 = control2.FindControl("createNewPageItem");
		MenuItemTemplate val = (MenuItemTemplate)(object)((control3 is MenuItemTemplate) ? control3 : null);
		val.ClientOnClickScript = "openDialog('" + SPHttpUtility.EcmaScriptStringLiteralEncode(stringBuilder.ToString()) + "', createNewPageCallback)";
		StringBuilder stringBuilder2 = new StringBuilder(SiteAdminUrls.GetLayoutsFileUrl("ChangePreview.aspx", localized: false, ((UnsecuredLayoutsPageBase)this).Web, makeAbsolute: false));
		string specifiedPreviewUrl = associatedFile.SpecifiedPreviewUrl;
		if (!string.IsNullOrEmpty(specifiedPreviewUrl))
		{
			stringBuilder2.Append("?previewUrl=");
			stringBuilder2.Append(specifiedPreviewUrl);
		}
		if (designFile == null)
		{
			if (!string.IsNullOrEmpty(specifiedPreviewUrl))
			{
				stringBuilder2.Append("&");
			}
			else
			{
				stringBuilder2.Append("?");
			}
			stringBuilder2.Append("displayTemplate=1");
		}
		else if (designFile.DesignType == DesignFile.DesignFileType.PageLayout)
		{
			if (!string.IsNullOrEmpty(specifiedPreviewUrl))
			{
				stringBuilder2.Append("&");
			}
			else
			{
				stringBuilder2.Append("?");
			}
			stringBuilder2.Append("layoutPath=");
			stringBuilder2.Append(designFile.GetEditablePath(designFile.GetNonEditablePath()));
		}
		Control control4 = control2.FindControl("changePreviewItem");
		MenuItemTemplate val2 = (MenuItemTemplate)(object)((control4 is MenuItemTemplate) ? control4 : null);
		val2.ClientOnClickScript = "openDialog('" + SPHttpUtility.EcmaScriptStringLiteralEncode(stringBuilder2.ToString()) + "', changePreviewPageCallback)";
	}

	public static string GetBlankPreviewSrc()
	{
		return SPUtility.GetWebLayoutsFolder(SPContext.Current.Web) + "blank.htm";
	}

	private string TransferQueryStrings(string previewFrameSrc, string[] queryStringKeysToTransfer)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = previewFrameSrc.IndexOf("?", StringComparison.OrdinalIgnoreCase) >= 0;
		stringBuilder.Append(previewFrameSrc);
		foreach (string text in queryStringKeysToTransfer)
		{
			string text2 = ((Control)(object)this).Page.Request.QueryString[text];
			if (!string.IsNullOrEmpty(text2))
			{
				stringBuilder.Append(flag ? "&" : "?");
				stringBuilder.Append(text);
				stringBuilder.Append("=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text2));
				flag = true;
			}
		}
		return stringBuilder.ToString();
	}
}
