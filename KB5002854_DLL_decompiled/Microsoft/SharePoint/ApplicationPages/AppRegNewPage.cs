using System;
using System.Collections.Generic;
using System.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Authentication;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AppRegNewPage : LayoutsPageBase
{
	protected TextBox TxtAppId;

	protected TextBox TxtAppSecret;

	protected TextBox TxtHostUri;

	protected TextBox TxtTitle;

	protected TextBox TxtRedirectUri;

	protected Label LabelAppId;

	protected Label LabelAppSecret;

	protected Label LabelAppTitle;

	protected Label LabelAppHostUri;

	protected Label LabelAppRedirectUri;

	protected PlaceHolder InputSection;

	protected PlaceHolder ConfirmSection;

	protected PlaceHolder ConfirmSectionAppSecret;

	protected InputFormControl AppTypeControl;

	protected InputFormControl AppIdControl;

	protected InputFormControl AppSecretControl;

	protected InputFormCustomValidator CustValRedirectUri;

	protected override bool RequireSiteAdministrator => true;

	protected void CustValAppId_ServerValidate(object sender, ServerValidateEventArgs args)
	{
		if (!Guid.TryParse(args.Value, out var _))
		{
			args.IsValid = false;
		}
		else
		{
			args.IsValid = true;
		}
	}

	protected void CustValAppSecret_ServerValidate(object sender, ServerValidateEventArgs args)
	{
		try
		{
			byte[] array = Convert.FromBase64String(args.Value);
			if (array.Length != 32)
			{
				args.IsValid = false;
				return;
			}
		}
		catch (FormatException)
		{
			args.IsValid = false;
			return;
		}
		args.IsValid = true;
	}

	protected void CustValHostUrl_ServerValidate(object sender, ServerValidateEventArgs args)
	{
		if (args.Value.IndexOf("://", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			args.IsValid = false;
			return;
		}
		string uriString = "http://" + args.Value;
		if (!Uri.TryCreate(uriString, UriKind.Absolute, out var result))
		{
			args.IsValid = false;
		}
		else if (!string.Equals(result.Authority, args.Value, StringComparison.OrdinalIgnoreCase))
		{
			args.IsValid = false;
		}
		else
		{
			args.IsValid = true;
		}
	}

	protected void CustValRedirectUri_ServerValidate(object sender, ServerValidateEventArgs args)
	{
		Uri uri = AppRegEditNewPage.ValidateAppUri(args);
		if (uri != null && uri.Scheme != Uri.UriSchemeHttps)
		{
			args.IsValid = false;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Page)this).IsPostBack)
		{
			SetControlState();
			EnableAppIdSecretFieldVisibility(state: false);
		}
	}

	private void SetControlState()
	{
		((BaseValidator)(object)CustValRedirectUri).ErrorMessage = ((UnsecuredLayoutsPageBase)this).GetResourceString("appregnew_invalidredirecturi", new object[0]);
	}

	private void EnableAppIdSecretFieldVisibility(bool state)
	{
		TxtAppId.Visible = state;
		TxtAppSecret.Visible = state;
		((Control)(object)AppSecretControl).Visible = state;
		((Control)(object)AppIdControl).Visible = state;
	}

	protected void BtnGenerateSecret_Click(object sender, EventArgs e)
	{
		SecureString secureString = SPApplicationSecretManager.GenerateSecret(32);
		TxtAppSecret.Text = SPSecureString.ToString(secureString);
	}

	protected void BtnGenerateAppId_Click(object sender, EventArgs e)
	{
		TxtAppId.Text = Guid.NewGuid().ToString("D");
	}

	protected void BtnCreate_Click(object sender, EventArgs e)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		if (((Page)this).IsValid)
		{
			if (!SPUtility.ValidateFormDigest())
			{
				throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
			}
			List<string> list = new List<string>();
			string text = TxtHostUri.Text.Trim();
			if (!string.IsNullOrEmpty(text))
			{
				string item = text;
				list.Add(item);
			}
			string text2 = Guid.NewGuid().ToString("D");
			SecureString secureString = SPApplicationSecretManager.GenerateSecret(32);
			string text3 = SPSecureString.ToString(secureString);
			SPAppPrincipalCredential val = SPAppPrincipalCredential.CreateFromSymmetricKey(secureString, DateTime.UtcNow, DateTime.UtcNow.AddYears(1));
			SPExternalAppPrincipalCreationParameters val2 = new SPExternalAppPrincipalCreationParameters(text2, TxtTitle.Text.Trim(), list, val);
			string text4 = TxtRedirectUri.Text.Trim();
			if (!string.IsNullOrEmpty(text4))
			{
				val2.RedirectAddresses.Add(new Uri(text4, UriKind.Absolute));
			}
			try
			{
				SPAppPrincipalManager.GetManager(((UnsecuredLayoutsPageBase)this).Web).CreateAppPrincipal(val2);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1865282u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppManagement, (ULSTraceLevel)20, "Error when create app {0}, Exception={1}", new object[2]
				{
					text2,
					ex.ToString()
				});
				throw;
			}
			InputSection.Visible = false;
			ConfirmSection.Visible = true;
			ConfirmSectionAppSecret.Visible = true;
			LabelAppId.Text = SPHttpUtility.HtmlEncode(text2);
			LabelAppSecret.Text = SPHttpUtility.HtmlEncode(text3);
			LabelAppTitle.Text = SPHttpUtility.HtmlEncode(TxtTitle.Text.Trim());
			LabelAppHostUri.Text = SPHttpUtility.HtmlEncode(TxtHostUri.Text.Trim());
			LabelAppRedirectUri.Text = SPHttpUtility.HtmlEncode(TxtRedirectUri.Text.Trim());
		}
	}

	protected void BtnOK_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}
}
