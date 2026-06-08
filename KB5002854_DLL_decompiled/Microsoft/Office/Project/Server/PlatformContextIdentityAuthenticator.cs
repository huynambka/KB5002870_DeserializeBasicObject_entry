using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server;

internal sealed class PlatformContextIdentityAuthenticator : IAuthenticator
{
	private DAL _dal;

	private Lazy<string> _userAccount;

	private Lazy<ISet<string>> _encodedClaims;

	public string UserAccount => _userAccount.Value;

	public ISet<string> EncodedClaims => _encodedClaims.Value;

	public bool IsCheapToAuthenticate
	{
		get
		{
			if (HttpContext.Current != null)
			{
				return HttpContext.Current.Items.Contains("PJ_AuthenticateUser");
			}
			return false;
		}
	}

	public PlatformContextIdentityAuthenticator(IIdentity identity, SPSite site, DAL dal)
	{
		PlatformContextIdentityAuthenticator platformContextIdentityAuthenticator = this;
		_dal = dal;
		Func<string> valueFactory = () => ClaimsHelper.GetIdentityAccount(identity, site.WebApplication);
		_userAccount = new Lazy<string>(valueFactory);
		_encodedClaims = new Lazy<ISet<string>>(delegate
		{
			ISet<string> set;
			if (HttpContext.Current != null && HttpContext.Current.Items.Contains("PJ_EncodedClaims"))
			{
				set = (ISet<string>)HttpContext.Current.Items["PJ_EncodedClaims"];
			}
			else
			{
				set = ClaimsHelper.GetIdentityEncodedClaims(identity);
				if (platformContextIdentityAuthenticator.IsIdentitySiteAdministrator(set, site))
				{
					set = SecurityAuthorization.ElevatedClaims;
				}
			}
			return set;
		});
	}

	public PSAuthentication AuthenticateUser()
	{
		if (HttpContext.Current != null && HttpContext.Current.Items.Contains("PJ_AuthenticateUser"))
		{
			return (PSAuthentication)HttpContext.Current.Items["PJ_AuthenticateUser"];
		}
		return _dal.Auth.AuthenticateUserByAccount(UserAccount, EncodedClaims) ?? PJSecurity.AuthenticateFarmAdmin(UserAccount);
	}

	private bool IsIdentitySiteAdministrator(IEnumerable<string> encodedClaimsForIdentity, SPSite site)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("IsIdentitySiteAdministrator check", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			CodeToRunElevated val2 = null;
			IEnumerable<string> siteAdmins = null;
			try
			{
				SuppressAccessDeniedRedirectInScope val3 = new SuppressAccessDeniedRedirectInScope();
				try
				{
					ULS.SendTraceTag(7222806u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Checking to see if the passed identity is a site admin, using the current user's permissions");
					SPWeb val4 = ((SPContext.Current != null && SPContext.Current.Web != null) ? SPContext.Current.Web : site.RootWeb);
					if (!val4.Site.ID.Equals(site.ID))
					{
						ULS.SendTraceTag(20308490u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Attempting security check on the context web which is not the SPSite we need to check. Replacing with site.RootWeb.");
						val4 = site.RootWeb;
					}
					siteAdmins = (from u in ((IEnumerable)val4.SiteAdministrators).OfType<SPUser>()
						select u.ToEncodedClaim()).ToArray();
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			catch (UnauthorizedAccessException)
			{
				ULS.SendTraceTag(7222807u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Checking to see if the passed identity is a site admin, using an elevated block");
				if (val2 == null)
				{
					val2 = (CodeToRunElevated)delegate
					{
						//IL_0010: Unknown result type (might be due to invalid IL or missing references)
						//IL_0016: Expected O, but got Unknown
						SPSite val5 = new SPSite(site.ID);
						try
						{
							siteAdmins = (from u in ((IEnumerable)val5.RootWeb.SiteAdministrators).OfType<SPUser>()
								select u.ToEncodedClaim()).ToArray();
						}
						finally
						{
							((IDisposable)val5)?.Dispose();
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val2);
			}
			bool flag = siteAdmins.Intersect(encodedClaimsForIdentity).Any();
			if (flag)
			{
				ULS.SendTraceTag(7172233u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "The identity {0} is a site collection administrator", PIIUtility.FormatForPIIScrub(string.Join(",", encodedClaimsForIdentity)));
			}
			else if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(7222808u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "The identity {0} is not a site collection administrator", PIIUtility.FormatForPIIScrub(string.Join(",", encodedClaimsForIdentity)));
				ULS.SendTraceTag(20308491u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Site Administrators are: {0}", PIIUtility.FormatForPIIScrub(string.Join(",", siteAdmins)));
			}
			return flag;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
