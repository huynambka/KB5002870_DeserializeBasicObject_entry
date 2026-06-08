using System;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Extensions;

internal static class SPAppRequestContextExtensions
{
	public static bool IsVroomScopeAppOnlyRequest(this SPAppRequestContext appRequestContext)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)appRequestContext, "appRequestContext");
		if (appRequestContext.IsAppOnlyRequest && appRequestContext.AppPrincipalPermission != null)
		{
			return appRequestContext.AppPrincipalPermission.IndexOf("allfiles", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}
}
