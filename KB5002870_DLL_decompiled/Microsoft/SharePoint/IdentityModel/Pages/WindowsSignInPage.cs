using System;
using System.Security.Principal;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel.Pages;

public class WindowsSignInPage : IdentityModelSignInPageBase
{
	protected override bool AllowAnonymousAccess => false;

	protected override bool CheckForFormsAccess => false;

	protected override string LogPrefix => "Claims Windows Sign-In: ";

	protected override void OnLoad(EventArgs e)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Invalid comparison between I4 and Unknown
		if (SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "loginasanotheruser", "true", StringComparison.OrdinalIgnoreCase))
		{
			SPUtility.HandleLoginAsAnotherUser(false);
		}
		IClaimsIdentity val = null;
		SPClaim val2 = null;
		if (HttpContext.Current.User == null)
		{
			ULS.SendTraceTag(1430942u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, LogPrefix + "User is missing while visiting the windows sign-in page for request '{0}'.", new object[1] { SPAlternateUrl.ContextUri });
			return;
		}
		IIdentity identity = HttpContext.Current.User.Identity;
		if ((val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null)) == null)
		{
			ULS.SendTraceTag(1430943u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, LogPrefix + "User is not a claims user while visiting the windows sign-in page for request '{0}'.", new object[1] { SPAlternateUrl.ContextUri });
		}
		else if ((val2 = SPClaimEncodingManager.DecodeClaimFromFormsSuffix(((IIdentity)val).Name)) == null)
		{
			ULS.SendTraceTag(1430944u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, LogPrefix + "User is unknown kind while visiting the windows sign-in page for request '{0}'.", new object[1] { SPAlternateUrl.ContextUri });
		}
		else if (119 == (int)SPOriginalIssuers.GetIssuerType(val2.OriginalIssuer))
		{
			ULS.SendTraceTag(1430945u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_ClaimsAuthentication, (ULSTraceLevel)10, LogPrefix + "Redirecting successfully signed-in user '{0}' for request url '{1}'.", new object[2]
			{
				val2.Value,
				SPAlternateUrl.ContextUri
			});
			RedirectToSuccessUrl();
		}
		else
		{
			base.OnLoad(e);
		}
	}

	protected override void TryToRedirectMobileAccess()
	{
	}
}
