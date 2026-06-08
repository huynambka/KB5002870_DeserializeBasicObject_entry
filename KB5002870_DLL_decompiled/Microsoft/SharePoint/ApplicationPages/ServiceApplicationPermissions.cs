using System;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ServiceApplicationPermissions : GlobalAdminPageBase
{
	private enum Modes
	{
		AdministrationSecurity,
		Security
	}

	private const string serviceApplicationID = "Id";

	private const string permissionType = "PermissionType";

	private Modes Mode;

	private SPServiceApplication serviceApp;

	protected Literal pageSubtitle;

	protected Literal pageTitle;

	protected AclEditor serviceApplicationAclEditor;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		Guid? value = SPRequestParameterUtility.GetValue<Guid?>(Page.Request, "Id");
		if (!value.HasValue)
		{
			throw new ArgumentException(AdminUtil.GetResource("ServiceApplicationPermissions_GUIDNotProvided"));
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(Page.Request, "PermissionType");
		if (string.IsNullOrEmpty(value2))
		{
			throw new ArgumentException(AdminUtil.GetResource("ServiceApplicationPermissions_PermissionTypeNotProvided"));
		}
		if (!value2.Equals("AdministrationSecurity") && !value2.Equals("Security"))
		{
			throw new ArgumentException(AdminUtil.GetResource("ServiceApplicationPermissions_PermissionTypeNotValid"));
		}
		ref SPServiceApplication reference = ref serviceApp;
		SPPersistedObject obj = SPFarm.Local.GetObject(value.Value);
		reference = (SPServiceApplication)(object)((obj is SPServiceApplication) ? obj : null);
		if ((SPPersistedObject)(object)serviceApp == (SPPersistedObject)null)
		{
			throw new ArgumentOutOfRangeException(AdminUtil.GetResource("ServiceApplicationPermissions_SPServiceApplicationNotFound", value.ToString()));
		}
		string empty = string.Empty;
		string empty2 = string.Empty;
		if (value2.Equals(Modes.AdministrationSecurity.ToString()))
		{
			Mode = Modes.AdministrationSecurity;
			serviceApplicationAclEditor.ObjectSecurity = (SPObjectSecurity)(object)serviceApp.GetAdministrationAccessControl();
			empty = string.Format(CultureInfo.InvariantCulture, AdminUtil.GetResource("ServiceApplicationAdministrators_Title_Text"), new object[1] { ((SPPersistedObject)serviceApp).DisplayName });
			empty2 = AdminUtil.GetResource("ServiceApplicationAdministrators_Subtitle_Text");
			serviceApplicationAclEditor.PeoplePicker.SelectionSet = "User,SecGroup";
		}
		else
		{
			if (!value2.Equals(Modes.Security.ToString()))
			{
				throw new NotSupportedException();
			}
			SPServiceApplication obj2 = serviceApp;
			SPIisWebServiceApplication val = (SPIisWebServiceApplication)(object)((obj2 is SPIisWebServiceApplication) ? obj2 : null);
			if (!((SPPersistedObject)(object)val != (SPPersistedObject)null))
			{
				throw new NotSupportedException();
			}
			Mode = Modes.Security;
			serviceApplicationAclEditor.ObjectSecurity = (SPObjectSecurity)(object)val.GetAccessControl();
			empty = string.Format(CultureInfo.InvariantCulture, AdminUtil.GetResource("ServiceApplicationPermissions_Title_Text"), new object[1] { ((SPPersistedObject)serviceApp).DisplayName });
			empty2 = AdminUtil.GetResource("ServiceApplicationPermissions_Subtitle_Text");
		}
		pageTitle.Text = SPEncode.HtmlEncode(empty);
		pageSubtitle.Text = SPEncode.HtmlEncode(empty2);
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		serviceApplicationAclEditor.Update();
		if (Mode == Modes.AdministrationSecurity)
		{
			serviceApp.SetAdministrationAccessControl((SPCentralAdministrationSecurity)serviceApplicationAclEditor.ObjectSecurity);
		}
		else
		{
			if (Mode != Modes.Security)
			{
				throw new InvalidOperationException();
			}
			SPServiceApplication obj = serviceApp;
			SPIisWebServiceApplication val = (SPIisWebServiceApplication)(object)((obj is SPIisWebServiceApplication) ? obj : null);
			if (!((SPPersistedObject)(object)val != (SPPersistedObject)null))
			{
				throw new InvalidOperationException();
			}
			val.SetAccessControl((SPIisWebServiceApplicationSecurity)serviceApplicationAclEditor.ObjectSecurity);
		}
		((SPPersistedObject)serviceApp).Update();
		base.Response.Clear();
		base.Response.Write("<script type=\"text/javascript\">window.frameElement.commonModalDialogClose(0, null);</script>");
		base.Response.End();
	}
}
