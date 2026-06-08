using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PublicSitesPublishDialog : BasePublishingPage
{
	private const string fromAssetPickerFlag = "1";

	protected Literal dialogTitle;

	protected Literal dialogDescription;

	protected Button btnPublish;

	protected Button btnIgnore;

	protected Button btnCancel;

	private string filePath = string.Empty;

	private bool fromInsertLink;

	protected override void OnLoad(EventArgs e)
	{
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Invalid comparison between Unknown and I4
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Invalid comparison between Unknown and I4
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Invalid comparison between Unknown and I4
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Invalid comparison between Unknown and I4
		base.OnLoad(e);
		if (((UnsecuredLayoutsPageBase)this).Web != null && ((UnsecuredLayoutsPageBase)this).Web.CurrentUser == null)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		if (string.Equals(((Page)(object)this).Request.QueryString["assetpicker"], "1", StringComparison.OrdinalIgnoreCase))
		{
			fromInsertLink = true;
		}
		filePath = SPHttpUtility.UrlKeyValueDecode(((Page)(object)this).Request.QueryString["path"]);
		string s = SPHttpUtility.UrlKeyValueDecode(((Page)(object)this).Request.QueryString["file"]);
		SPFile file = null;
		if (!((UnsecuredLayoutsPageBase)this).Web.TryGetFile(filePath, out file) || file.Item == null)
		{
			return;
		}
		if (!file.Item.DoesUserHavePermissions(((UnsecuredLayoutsPageBase)this).Web.CurrentUser, (SPBasePermissions)1))
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		if (!file.Item.DoesUserHavePermissions(((UnsecuredLayoutsPageBase)this).Web.CurrentUser, (SPBasePermissions)4))
		{
			btnIgnore.Text = Resources.GetString("PublicSitesPublishDialogSkipButtonText");
			dialogDescription.Text = string.Format(CultureInfo.InvariantCulture, Resources.GetString("PublicSitesPublishDialogDescriptionInsufficientPermission"), new object[1] { HttpUtility.HtmlEncode(s) });
			btnPublish.Visible = false;
			return;
		}
		if ((int)file.Level == 2 && (int)file.CheckOutType == 2 && file.MajorVersion == 0)
		{
			dialogDescription.Text = string.Format(CultureInfo.InvariantCulture, Resources.GetString("PublicSitesPublishDialogDescriptionDraft"), new object[1] { HttpUtility.HtmlEncode(s) });
			btnCancel.Visible = false;
		}
		else if ((int)file.Level == 2 && (int)file.CheckOutType == 2 && file.MajorVersion != 0)
		{
			dialogTitle.Text = Resources.GetString("PublicSitesPublishDialogTitleDraftWithMajor");
			dialogDescription.Text = string.Format(CultureInfo.InvariantCulture, Resources.GetString("PublicSitesPublishDialogDescriptionDraftWithMajor"), new object[1] { HttpUtility.HtmlEncode(s) });
			btnCancel.Visible = false;
		}
		else if (file.MajorVersion == 0)
		{
			dialogTitle.Text = Resources.GetString("PublicSitesPublishDialogTitleCheckedout");
			dialogDescription.Text = string.Format(CultureInfo.InvariantCulture, Resources.GetString("PublicSitesPublishDialogDescriptionCheckedout"), new object[1] { HttpUtility.HtmlEncode(s) });
			btnIgnore.Text = Resources.GetString("PublicSitesPublishDialogSkipButtonText");
			btnPublish.Visible = false;
		}
		else
		{
			dialogTitle.Text = Resources.GetString("PublicSitesPublishDialogTitleCheckedoutWithMajor");
			dialogDescription.Text = string.Format(CultureInfo.InvariantCulture, Resources.GetString("PublicSitesPublishDialogDescriptionCheckedoutWithMajor"), new object[1] { HttpUtility.HtmlEncode(s) });
			btnIgnore.Text = Resources.GetString("PublicSitesPublishDialogSkipButtonText");
			btnPublish.Visible = false;
		}
		if (btnPublish.Visible)
		{
			btnPublish.Focus();
		}
		else if (btnIgnore.Visible)
		{
			btnIgnore.Focus();
		}
		else
		{
			btnCancel.Focus();
		}
	}

	protected void BtnPublishClick(object sender, EventArgs e)
	{
		//IL_0077: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		ULS.SendTraceTag(4282562u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublicSitesFileSharing: BtnPublishClick on site: {0}", ((UnsecuredLayoutsPageBase)this).Web.Url);
		SPFile file = null;
		if (((UnsecuredLayoutsPageBase)this).Web.TryGetFile(filePath, out file))
		{
			try
			{
				file.Publish(string.Empty);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				dialogDescription.Text = ((Exception)(object)ex2).Message;
				btnPublish.Enabled = false;
				btnIgnore.Text = Resources.GetString("PublicSitesPublishDialogSkipButtonText");
				ULS.SendTraceTag(4282563u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "PublicSitesFileSharing: BtnPublishClick, Publish failed on site:{0} with exception: {1}", ((UnsecuredLayoutsPageBase)this).Web.Url, ex2);
				return;
			}
			CloseDialogAndInsertLink(file);
		}
	}

	protected void BtnIgnoreClick(object sender, EventArgs e)
	{
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		ULS.SendTraceTag(4282564u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "PublicSitesFileSharing: BtnIgnoreClick on site: {0}", ((UnsecuredLayoutsPageBase)this).Web.Url);
		SPFile file = null;
		if (((UnsecuredLayoutsPageBase)this).Web.TryGetFile(filePath, out file))
		{
			CloseDialogAndInsertLink(file);
		}
	}

	protected void BtnCancelClick(object sender, EventArgs e)
	{
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		string s = "<script>window.frameElement.commonModalDialogClose(0, null);</script>";
		((Control)(object)this).Context.Response.Write(s);
		((Control)(object)this).Context.Response.Flush();
		((Control)(object)this).Context.Response.End();
	}

	private void CloseDialogAndInsertLink(SPFile spFile)
	{
		string s;
		if (fromInsertLink)
		{
			s = string.Format(CultureInfo.InvariantCulture, "<script>retVal = {{}};\r\n                                    retVal['AssetUrl'] = \"{0}\";\r\n                                    retVal['AssetText'] = \"{1}\";\r\n                                    window.frameElement.commitPopup(retVal)</script>", new object[2]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(spFile.ServerRelativeUrl),
				SPHttpUtility.EcmaScriptStringLiteralEncode(spFile.Name)
			});
		}
		else
		{
			string serverRelativeUrl = spFile.ServerRelativeUrl;
			string text = ((serverRelativeUrl.IndexOf(".", StringComparison.Ordinal) > 0) ? SPUtility.MapToIcon(SPContext.Current.Web, serverRelativeUrl, string.Empty, (IconSize)0) : "icgen.gif");
			s = string.Format(CultureInfo.InvariantCulture, "<script>retVal = {{}};\r\n                                    retVal['newFileUrl'] = \"{0}\";\r\n                                    retVal['isFolder'] = \"false\";\r\n                                    retVal['newFileSize'] = {1};\r\n                                    retVal['newFileIcon'] = \"{2}\";\r\n                                    window.frameElement.commitPopup(retVal);</script>", new object[3]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(serverRelativeUrl),
				spFile.Length,
				SPHttpUtility.EcmaScriptStringLiteralEncode(text)
			});
		}
		((Control)(object)this).Context.Response.Write(s);
		((Control)(object)this).Context.Response.Flush();
		CloseDialogOrRedirectToFinishUrl((SPRedirectFlags)16);
	}

	internal static string OpenDialogScriptForAssetPicker(AssetPickerDialogReturnValue returnValue)
	{
		return string.Format(CultureInfo.InvariantCulture, "(function (ns) {{\r\n  \t            var OpenPublicSitesPublishDialog = function() {{\r\n\t\t            EnsureScriptFunc('SP.js', 'SP.Utilities.Utility', function () {{ \r\n                        var dialogUrl = SP.Utilities.Utility.getLayoutsPageUrl('PublicSitesPublishDialog.aspx?assetpicker=1&file=') + \"{0}\" + '&path=' + \"{1}\";\r\n\t\t                var dialogOptions = {{\r\n\t\t\t                url:dialogUrl,\r\n\t\t\t                dialogReturnValueCallback:CloseParentDialog\r\n\t\t\t                }};\r\n                        SP.SOD.execute('sp.ui.dialog.js', 'SP.UI.ModalDialog.showModalDialog', dialogOptions);\r\n                    }});\r\n                }}\r\n                CloseParentDialog = function(result, value) {{\r\n                    var modalDialog = SP.UI.ModalDialog.get_childDialog();\r\n                    if (result === SP.UI.DialogResult.OK) {{\r\n                        var ret = {{AssetUrl:\"{2}\",AssetText:\"{3}\",ListItemFields:\"{4}\"}};\r\n                        modalDialog.set_returnValue(ret);\r\n                    }}\r\n                    modalDialog.close(SP.UI.DialogResult.OK);\r\n                }};\r\n                ns.OpenPublicSitesPublishDialog = OpenPublicSitesPublishDialog;\r\n                }})(window); window.OpenPublicSitesPublishDialog();", SPHttpUtility.UrlKeyValueEncode(returnValue.AssetText), SPHttpUtility.UrlKeyValueEncode(returnValue.AssetUrl), SPHttpUtility.EcmaScriptStringLiteralEncode(returnValue.AssetUrl), SPHttpUtility.EcmaScriptStringLiteralEncode(returnValue.AssetText), SPHttpUtility.EcmaScriptStringLiteralEncode(returnValue.ListItemFields));
	}
}
