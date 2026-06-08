using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Web;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.PWA;

internal sealed class PJContextIdentityAuthenticator : IAuthenticator
{
	private Guid _siteId;

	private Lazy<string> _userAccount;

	private Lazy<ISet<string>> _encodedClaims;

	public string UserAccount => _userAccount.Value;

	public ISet<string> EncodedClaims => _encodedClaims.Value;

	public bool IsCheapToAuthenticate => false;

	public PJContextIdentityAuthenticator(IIdentity identity, SPSite site)
	{
		PJContextIdentityAuthenticator pJContextIdentityAuthenticator = this;
		_siteId = site.ID;
		Func<string> valueFactory = () => ClaimsHelper.GetIdentityAccount(identity, site.WebApplication);
		_userAccount = new Lazy<string>(valueFactory);
		_encodedClaims = new Lazy<ISet<string>>(delegate
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Expected O, but got Unknown
			bool flag = false;
			try
			{
				SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
				try
				{
					flag = site.UserIsSiteAdminInSystem;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (UnauthorizedAccessException)
			{
			}
			if (flag)
			{
				ULS.SendTraceTag(7172234u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "The current identity {0} is a site collection administrator", PIIUtility.FormatForPIIScrub(pJContextIdentityAuthenticator.UserAccount));
			}
			ISet<string> set = ((!flag && !site.WebApplication.IsAdministrationWebApplication) ? ClaimsHelper.GetIdentityEncodedClaims(identity) : SecurityAuthorization.ElevatedClaims);
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["PJ_EncodedClaims"] = set;
			}
			return set;
		});
	}

	public PSAuthentication AuthenticateUser()
	{
		using IPlatformContext platformContext = ContextFactory.CreatePlatformContextAsSystemAccount(_siteId, (SPUrlZone)0);
		PSAuthentication pSAuthentication = platformContext.Dal.Auth.AuthenticateUserByAccount(UserAccount, EncodedClaims);
		if (HttpContext.Current != null)
		{
			HttpContext.Current.Items["PJ_AuthenticateUser"] = pSAuthentication;
		}
		return pSAuthentication;
	}
}
