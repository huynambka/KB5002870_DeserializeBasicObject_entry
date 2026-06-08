using System;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.IdentityModel.Pages;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.IdentityModel;

public class LogonSelector : DropDownList
{
	private void RedirectToLoginPage(SPAuthenticationProvider provider)
	{
		string text = HttpContext.Current.Request.Url.GetComponents(UriComponents.Query, UriFormat.SafeUnescaped);
		string text2 = provider.AuthenticationRedirectionUrl.ToString();
		if (provider is SPWindowsAuthenticationProvider)
		{
			text = SPUtility.EnsureUrlSkipsFormsAuthModuleRedirection(text, true);
		}
		SPUtility.Redirect(text2, (SPRedirectFlags)0, Context, text);
	}

	protected override void OnSelectedIndexChanged(EventArgs e)
	{
		if (Page is MultiLogonPage multiLogonPage)
		{
			SPIisSettings iisSettings = ((UnsecuredLayoutsPageBase)multiLogonPage).IisSettings;
			string selectedValue = SelectedValue;
			SPAuthenticationProvider claimsAuthenticationProvider;
			if (!string.IsNullOrEmpty(selectedValue) && (claimsAuthenticationProvider = iisSettings.GetClaimsAuthenticationProvider(selectedValue)) != null)
			{
				RedirectToLoginPage(claimsAuthenticationProvider);
			}
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (!(Page is MultiLogonPage multiLogonPage))
		{
			return;
		}
		SPIisSettings iisSettings = ((UnsecuredLayoutsPageBase)multiLogonPage).IisSettings;
		AutoPostBack = true;
		Items.Add(new ListItem("", "none"));
		foreach (SPAuthenticationProvider claimsAuthenticationProvider in iisSettings.ClaimsAuthenticationProviders)
		{
			Items.Add(new ListItem(claimsAuthenticationProvider.DisplayName, claimsAuthenticationProvider.Name));
		}
		if (Items.Count == 1)
		{
			base.Style.Add("display", "none");
		}
	}
}
