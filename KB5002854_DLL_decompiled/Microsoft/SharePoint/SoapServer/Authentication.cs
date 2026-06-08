using System;
using System.Web.Configuration;
using System.Web.Services;
using Microsoft.IdentityModel.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.IdentityModel;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class Authentication : GenericService
{
	internal override bool BypassULSLog => true;

	[WebMethod]
	public LoginResult Login(string username, string password)
	{
		LoginResult result = default(LoginResult);
		SPSessionAuthenticationModule sPSessionAuthenticationModule = FederatedAuthentication.SessionAuthenticationModule as SPSessionAuthenticationModule;
		if (AuthenticationMode.Forms != SPSecurity.AuthenticationMode || sPSessionAuthenticationModule == null)
		{
			result.ErrorCode = LoginErrorCode.NotInFormsAuthenticationMode;
			return result;
		}
		if (SPClaimsUtility.AuthenticateFormsUser(SPAlternateUrl.ContextUri, username, password))
		{
			result.CookieName = ((SessionAuthenticationModule)sPSessionAuthenticationModule).CookieHandler.Name;
			result.TimeoutSeconds = (int)Math.Floor(SPSecurity.FormsAuthenticationTimeout.TotalSeconds);
			return result;
		}
		result.ErrorCode = LoginErrorCode.PasswordNotMatch;
		return result;
	}

	[WebMethod]
	public AuthenticationMode Mode()
	{
		return SPSecurity.AuthenticationMode;
	}
}
