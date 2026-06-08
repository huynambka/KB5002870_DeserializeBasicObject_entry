using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Fields;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class ChangePreviewPage : BasePublishingPage
{
	protected TextBox previewUrlTextBox;

	protected RadioButton urlRadioButton;

	protected RadioButton serverPreviewRadioButton;

	protected HtmlGenericControl serverPreviewArea;

	protected InputFormCustomValidator fileDoesNotExist;

	protected override SPBasePermissions RightsRequired => CommonUtilities.DesignerRequiredRightsMask;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((Control)(object)this).EnsureChildControls();
		if (!((Control)(object)this).Page.IsPostBack)
		{
			string text = ((Page)(object)this).Request.QueryString["previewUrl"];
			string value = ((Page)(object)this).Request.QueryString["displayTemplate"];
			if (!string.IsNullOrEmpty(value))
			{
				urlRadioButton.Checked = true;
				previewUrlTextBox.Enabled = true;
				previewUrlTextBox.Text = (string.IsNullOrEmpty(text) ? "http://" : text);
				previewUrlTextBox.Focus();
				urlRadioButton.Visible = false;
				serverPreviewRadioButton.Visible = false;
				serverPreviewArea.Visible = false;
			}
			else if (string.IsNullOrEmpty(text))
			{
				serverPreviewRadioButton.Checked = true;
				previewUrlTextBox.Enabled = false;
				previewUrlTextBox.Text = "http://";
			}
			else
			{
				urlRadioButton.Checked = true;
				previewUrlTextBox.Enabled = true;
				previewUrlTextBox.Text = text;
				previewUrlTextBox.Focus();
			}
		}
	}

	protected void ButtonSaveSettings_Click(object sender, EventArgs e)
	{
		if (!SPUtility.ValidateFormDigest())
		{
			throw new InvalidOperationException();
		}
		if (((Control)(object)this).Page.IsValid)
		{
			if (FinishUrl == null)
			{
				FinishUrl = base.CurrentPublishingWeb.Url;
			}
			string returnValue = ((!serverPreviewRadioButton.Checked) ? ("{serverPreview: false, url: '" + SPHttpUtility.EcmaScriptStringLiteralEncode(previewUrlTextBox.Text) + "'}") : "{serverPreview: true}");
			CloseDialogOrRedirectToFinishUrl(returnValue, (SPRedirectFlags)16);
		}
	}

	protected void ValidateFileDoesNotExist(object sender, ServerValidateEventArgs e)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		if (!urlRadioButton.Checked)
		{
			return;
		}
		SPListItem listItem;
		try
		{
			Uri uri = new Uri(previewUrlTextBox.Text);
			string text = uri.PathAndQuery;
			string pageUrlForFriendlyUrl = TaxonomyNavigation.GetPageUrlForFriendlyUrl(((UnsecuredLayoutsPageBase)this).Site, text);
			if (!string.IsNullOrEmpty(pageUrlForFriendlyUrl))
			{
				text = pageUrlForFriendlyUrl;
			}
			SPWeb val = ((UnsecuredLayoutsPageBase)this).Site.OpenWeb(text, false);
			try
			{
				listItem = val.GetListItem(text);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (listItem == null)
			{
				((BaseValidator)(object)fileDoesNotExist).ErrorMessage = Resources.GetString("PreviewWithStatusInvalidUrl");
				e.IsValid = false;
				return;
			}
		}
		catch (Exception)
		{
			((BaseValidator)(object)fileDoesNotExist).ErrorMessage = Resources.GetString("PreviewWithStatusInvalidUrl");
			e.IsValid = false;
			return;
		}
		string text2 = ((Page)(object)this).Request.QueryString["layoutPath"];
		if (string.IsNullOrEmpty(text2))
		{
			return;
		}
		try
		{
			SPListItem listItem2 = ((UnsecuredLayoutsPageBase)this).Web.GetListItem(text2);
			SPContentTypeId contentTypeId = listItem.ContentTypeId;
			SPContentTypeId id = ((ContentTypeIdFieldValue)listItem2[FieldId.AssociatedContentType]).Id;
			if (!((SPContentTypeId)(ref contentTypeId)).IsChildOf(id))
			{
				((BaseValidator)(object)fileDoesNotExist).ErrorMessage = Resources.GetString("PreviewWithStatusDiffContentType");
				e.IsValid = false;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1901013u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Checking preview URL CT matches PL associated CT : {0}", ex2.Message);
			throw;
		}
	}
}
