using System;
using System.Web;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class UserHost : User
{
	private static SPUser CurrentUser
	{
		get
		{
			SPUser currentUser = null;
			Document mainDocument = ((XmlFormHost)(object)Document.XmlForm).MainDocument;
			OMSecurityContext.ExecuteOMCall(mainDocument.Solution, SecurityLevel.Domain, delegate
			{
				currentUser = GetCurrentUser();
			});
			return currentUser;
		}
	}

	public override string LoginName
	{
		get
		{
			string loginName = null;
			Document mainDocument = ((XmlFormHost)(object)Document.XmlForm).MainDocument;
			OMSecurityContext.ExecuteOMCall(mainDocument.Solution, SecurityLevel.FullTrust, delegate
			{
				if (CurrentUser != null)
				{
					loginName = ((SPPrincipal)CurrentUser).LoginName;
				}
			});
			if (loginName == null)
			{
				return string.Empty;
			}
			return loginName;
		}
	}

	public override string UserName
	{
		get
		{
			if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				if (!GlobalStorage.GetItem<bool>(GlobalItems.IsConversionInProgress))
				{
					GlobalPTCContext item = GlobalStorage.GetItem<GlobalPTCContext>(GlobalItems.GlobalPTCData);
					return item.CurrentUserAccountName;
				}
				return string.Empty;
			}
			string userName = null;
			Document mainDocument = ((XmlFormHost)(object)Document.XmlForm).MainDocument;
			OMSecurityContext.ExecuteOMCall(mainDocument.Solution, SecurityLevel.Domain, delegate
			{
				userName = GetCurrentUserAccountName();
			});
			return userName;
		}
	}

	internal UserHost()
	{
	}

	internal static SPUser GetCurrentUser()
	{
		if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			return GetCurrentUserFromSite();
		}
		return GetCurrentUserFromContext();
	}

	private static SPUser GetCurrentUserFromContext()
	{
		SPUser result = null;
		if (HttpContext.Current != null)
		{
			result = SPControl.GetContextWeb(HttpContext.Current).CurrentUser;
		}
		return result;
	}

	private static SPUser GetCurrentUserFromSite()
	{
		SPUser result = null;
		SPWeb val = SiteAndWebCache.Fetch().EnsureRequestWeb();
		if (val != null)
		{
			result = val.CurrentUser;
		}
		return result;
	}

	internal static string GetCurrentUserAccountName()
	{
		string result = string.Empty;
		SPUser currentUser = GetCurrentUser();
		if (currentUser != null)
		{
			string loginName = ((SPPrincipal)currentUser).LoginName;
			if (!string.IsNullOrEmpty(loginName))
			{
				if (PartialTrustExecutorHelper.IsPartialTrustAppDomain)
				{
					GlobalPTCContext item = GlobalStorage.GetItem<GlobalPTCContext>(GlobalItems.GlobalPTCData);
					return item.CurrentUserAccountName;
				}
				if (IsClaimsID(loginName))
				{
					result = loginName;
				}
				else
				{
					int num = loginName.IndexOf("\\", StringComparison.Ordinal);
					result = ((num > 0 && num < loginName.Length - 1) ? loginName.Substring(num + 1) : string.Empty);
				}
			}
		}
		return result;
	}

	private static bool IsClaimsID(string loginName)
	{
		return SPClaimProviderManager.IsEncodedClaim(loginName);
	}

	public override bool IsCurrentUser(string userName)
	{
		throw new NotImplementedException();
	}

	public override bool IsUserMemberOf(string groupName)
	{
		throw new NotImplementedException();
	}
}
