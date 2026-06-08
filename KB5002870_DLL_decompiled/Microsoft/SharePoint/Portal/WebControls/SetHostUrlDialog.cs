using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Portal.Infrastructure;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SetHostUrlDialog : LayoutsPageBase
{
	private static string ProfileHostUrlPropertyId = "Profile_HostURL";

	protected InputFormSection ProfilePageHostFormSection;

	protected Label DescriptionLabel;

	protected TextBox TxtProfilePageHostUrl;

	protected InputFormCheckBox ChkBoxEnableProfileCreation;

	protected Button OkButton;

	protected InputFormRequiredFieldValidator ReqProfileHostUrl;

	protected InputFormCustomValidator HostUrlValidator;

	private string serviceAppId;

	public string Description
	{
		get
		{
			return DescriptionLabel.Text.Trim();
		}
		set
		{
			DescriptionLabel.Text = SPHttpUtility.HtmlEncode(value);
		}
	}

	public string ProfilePageHostUrl
	{
		get
		{
			return TxtProfilePageHostUrl.Text.Trim();
		}
		set
		{
			TxtProfilePageHostUrl.Text = value;
		}
	}

	public bool ProvideUrl
	{
		get
		{
			return ((CheckBox)(object)ChkBoxEnableProfileCreation).Checked;
		}
		set
		{
			((CheckBox)(object)ChkBoxEnableProfileCreation).Checked = !value;
			((CheckBox)(object)ChkBoxEnableProfileCreation).Checked = value;
		}
	}

	protected string ServiceAppId
	{
		get
		{
			if (string.IsNullOrEmpty(serviceAppId))
			{
				serviceAppId = ((Control)(object)this).Page.Request["AppId"];
				if (!string.IsNullOrEmpty(serviceAppId))
				{
					serviceAppId = serviceAppId.Trim();
				}
			}
			return serviceAppId;
		}
	}

	protected void ValidateHostUrl(object sender, ServerValidateEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		InputFormCustomValidator val = (InputFormCustomValidator)sender;
		string errorMessage = string.Empty;
		if (e != null)
		{
			string value = e.Value;
			value = value.Trim();
			ProfileProvisioner profileProvisioner = new ProfileProvisioner(ServiceAppId);
			try
			{
				e.IsValid = profileProvisioner.ValidateHost(value);
			}
			catch (ProfileProvisionException ex)
			{
				e.IsValid = false;
				errorMessage = ex.Message;
			}
			if (val != null)
			{
				((BaseValidator)(object)val).ErrorMessage = errorMessage;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		TxtProfilePageHostUrl.Focus();
		AdministrationMetadataCatalog administrationMetadataCatalogByAppID = ProfilePagesBdcAccessor.GetAdministrationMetadataCatalogByAppID(ServiceAppId);
		if (!((AccessControlledMetadataObject)administrationMetadataCatalogByAppID).GetAccessControlList().AccessCheck((BdcRights)2))
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		if (!((Page)this).IsPostBack)
		{
			((WebControl)(object)ChkBoxEnableProfileCreation).Attributes["OnClick"] = "javascript:ChangeDecisionOnProvidingHostUrl()";
			if (administrationMetadataCatalogByAppID != null)
			{
				foreach (Property property in ((MetadataObject)administrationMetadataCatalogByAppID).Properties)
				{
					if (property.Name.Equals(ProfileHostUrlPropertyId, StringComparison.Ordinal))
					{
						ProfilePageHostUrl = (string)property.Value;
						break;
					}
				}
				return;
			}
			ErrorUtils.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)3));
		}
		else
		{
			bool provideUrl = ProvideUrl;
			TxtProfilePageHostUrl.Enabled = provideUrl;
			((WebControl)(object)ReqProfileHostUrl).Enabled = provideUrl;
			((WebControl)(object)HostUrlValidator).Enabled = provideUrl;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		OkButton.Click += OkButton_Click;
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		if (SPUtility.ValidateFormDigest() && ((Control)(object)this).Page.IsValid)
		{
			string profilePageHostUrl = ProfilePageHostUrl;
			if (!string.IsNullOrEmpty(profilePageHostUrl) && ProvideUrl)
			{
				BdcServiceApplicationProxy bdcServiceApplicationProxy = ProfilePagesBdcAccessor.GetBdcServiceApplicationProxy(ServiceAppId);
				ProfilePagesBdcAccessor.SetHostUrl(profilePageHostUrl, bdcServiceApplicationProxy);
			}
			else if (!ProvideUrl)
			{
				BdcServiceApplicationProxy bdcServiceApplicationProxy = ProfilePagesBdcAccessor.GetBdcServiceApplicationProxy(ServiceAppId);
				ProfilePagesBdcAccessor.SetHostUrl(string.Empty, bdcServiceApplicationProxy);
			}
			SPPageContentManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "SetHostCloseDialogScript", "commonModalDialogClose(1, null);");
		}
	}
}
