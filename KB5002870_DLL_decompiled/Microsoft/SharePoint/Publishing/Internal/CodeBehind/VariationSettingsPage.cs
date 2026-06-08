using System;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class VariationSettingsPage : BasePublishingPage
{
	private const string ReturnUrl = "Settings.aspx";

	protected Label parentUrlLabel;

	protected TextBox variationRootWeb;

	protected Button browseButton;

	protected PlaceHolder infoRootWebSlashInstruction;

	protected PlaceHolder infoRootWebReadOnly;

	protected PlaceHolder invalidRootWebUrlWarning;

	protected PlaceHolder invalidRootAreaWarning;

	protected RadioButton automaticCreationTrue;

	protected RadioButton automaticCreationFalse;

	protected RadioButton recreateTrue;

	protected RadioButton recreateFalse;

	protected RadioButton updatewebpartsTrue;

	protected RadioButton updatewebpartsFalse;

	protected CheckBox sendNotification;

	protected RadioButton resourcesCopyFalse;

	protected RadioButton resourcesCopyTrue;

	protected override bool RequireSiteAdministrator => true;

	public static string CurrentWebContext => SPContext.GetContext(HttpContext.Current).Web.ServerRelativeUrl;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(((UnsecuredLayoutsPageBase)this).Site);
		if (parentUrlLabel != null)
		{
			browseButton.CausesValidation = false;
			browseButton.Attributes.Add("onclick", "return HandleBrowseClick();");
			bool flag = variationSettings.SpawnedLabels.Count > 0;
			variationRootWeb.Enabled = !flag;
			browseButton.Enabled = !flag;
			infoRootWebSlashInstruction.Visible = !flag;
			infoRootWebReadOnly.Visible = flag;
			invalidRootWebUrlWarning.Visible = false;
			invalidRootAreaWarning.Visible = false;
		}
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		if (parentUrlLabel != null)
		{
			parentUrlLabel.Text = SPEncode.HtmlEncode(SPContext.Current.Site.Url);
			if (variationSettings.RootPublishingWeb != null)
			{
				variationRootWeb.Text = SPHttpUtility.HtmlEncode(CommonUtilities.GetSiteRelativeUrlForWeb(variationSettings.RootPublishingWeb.Web.ServerRelativeUrl));
			}
		}
		automaticCreationTrue.Checked = variationSettings.UserConfiguredEnableAutoSpawn;
		automaticCreationFalse.Checked = !variationSettings.UserConfiguredEnableAutoSpawn;
		recreateTrue.Checked = !variationSettings.StopAutoSpawnAfterDelete;
		recreateFalse.Checked = variationSettings.StopAutoSpawnAfterDelete;
		updatewebpartsTrue.Checked = variationSettings.UpdateWebParts;
		updatewebpartsFalse.Checked = !variationSettings.UpdateWebParts;
		sendNotification.Checked = variationSettings.SendNotificationEmail;
		if (resourcesCopyFalse != null && resourcesCopyTrue != null)
		{
			resourcesCopyTrue.Checked = variationSettings.CopyResources;
			resourcesCopyFalse.Checked = !variationSettings.CopyResources;
		}
	}

	protected void BrowseButtonClick(object sender, EventArgs e)
	{
	}

	protected void HandleOkayButton(object sender, EventArgs e)
	{
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		if (SPUtility.ContextCompatibilityLevel < 15 && !VariationLabelPage15.createNewRootArea(((UnsecuredLayoutsPageBase)this).Site, variationRootWeb, invalidRootWebUrlWarning, invalidRootAreaWarning))
		{
			return;
		}
		using (VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(((UnsecuredLayoutsPageBase)this).Site))
		{
			variationSettings.UserConfiguredEnableAutoSpawn = automaticCreationTrue.Checked;
			variationSettings.StopAutoSpawnAfterDelete = recreateFalse.Checked;
			variationSettings.UpdateWebParts = updatewebpartsTrue.Checked;
			if (resourcesCopyTrue != null && resourcesCopyFalse != null)
			{
				variationSettings.CopyResources = resourcesCopyTrue.Checked;
			}
			else
			{
				variationSettings.CopyResources = false;
			}
			variationSettings.SendNotificationEmail = sendNotification.Checked;
			variationSettings.Update();
		}
		SPUtility.Redirect("Settings.aspx", (SPRedirectFlags)5, HttpContext.Current);
	}
}
