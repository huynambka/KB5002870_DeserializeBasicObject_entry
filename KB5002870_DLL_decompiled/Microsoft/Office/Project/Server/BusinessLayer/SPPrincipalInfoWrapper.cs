using System;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SPPrincipalInfoWrapper : IExternalUser
{
	public SPPrincipalInfo SPPrincipalInfo { get; private set; }

	public string DisplayName => SPPrincipalInfo.DisplayName;

	public string EmailAddress => SPPrincipalInfo.Email;

	public string Department => string.Empty;

	public string UserAccount => SPPrincipalInfo.LoginName;

	public string ID
	{
		get
		{
			string loginName = SPPrincipalInfo.LoginName;
			if (SPClaimProviderManager.IsEncodedClaim(loginName))
			{
				return loginName;
			}
			return SPClaimProviderManager.Local.EncodeClaim(SPActiveDirectoryClaimProvider.CreateUserClaim(loginName));
		}
	}

	public Guid AdGuid => Guid.Empty;

	public string DistinguishedName => string.Empty;

	public SPPrincipalInfoWrapper(SPPrincipalInfo info)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		SPPrincipalInfo = info;
		if ((int)info.PrincipalType != 1)
		{
			throw new ArgumentException("SPPrincipalInfoWrapper only supports principalType 'User'.");
		}
	}
}
