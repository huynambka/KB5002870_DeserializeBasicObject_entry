using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TrustGeneralSettingSection : UserControl
{
	protected TextBox TxtTrustName;

	protected InputFormRequiredFieldValidator ReqValTrustName;

	protected internal string TrustName
	{
		get
		{
			return TxtTrustName.Text.Trim();
		}
		set
		{
			TxtTrustName.Text = value;
		}
	}

	protected internal bool IsEdit
	{
		get
		{
			if (ViewState["IsEdit"] == null)
			{
				return false;
			}
			return (bool)ViewState["IsEdit"];
		}
		set
		{
			ViewState["IsEdit"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Page.IsPostBack)
		{
			if (!IsEdit)
			{
				TxtTrustName.Focus();
			}
			TxtTrustName.Enabled = !IsEdit;
		}
	}

	protected void CustomValidatorTrustName(object sender, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (IsEdit)
		{
			return;
		}
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		if (local == null)
		{
			throw new InvalidOperationException();
		}
		if (local.TrustedAccessProviders.GetValue<SPTrustedAccessProvider>(TrustName) != null)
		{
			args.IsValid = false;
			return;
		}
		SPTrustedRootAuthorityManager localOrThrow = SPTrustedRootAuthorityManager.LocalOrThrow;
		if (localOrThrow != null && localOrThrow.RootAuthorities.GetValue<SPTrustedRootAuthority>(TrustName) != null)
		{
			args.IsValid = false;
		}
	}
}
