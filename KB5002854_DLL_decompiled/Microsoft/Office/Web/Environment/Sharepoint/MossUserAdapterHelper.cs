using System;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.Office.Web.Environment.Sharepoint;

internal static class MossUserAdapterHelper
{
	internal static bool IsEditDisabled(IClaimsIdentity claimsIdentity)
	{
		if (claimsIdentity != null)
		{
			foreach (Claim claim in claimsIdentity.Claims)
			{
				if (SPClaimTypes.Equals(claim.ClaimType, "http://schemas.microsoft.com/sharepoint/online/2009/11/claims/license") && SPClaimValueTypes.Equals(claim.ValueType, "http://www.w3.org/2001/XMLSchema#string") && string.Equals(claim.Value, "NotOfficeWebAppEditUser", StringComparison.Ordinal))
				{
					return true;
				}
			}
		}
		return false;
	}
}
