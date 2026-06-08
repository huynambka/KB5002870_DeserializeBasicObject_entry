using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class FormDigestWrapper
{
	internal static void ValidateFormDigest()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		HttpContext current = HttpContext.Current;
		if ((current != null && current.Request.HttpMethod.Equals("get", StringComparison.OrdinalIgnoreCase)) || !SPUtility.ValidateFormDigest())
		{
			throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FormDigestWrapper_ValidationFailed")));
		}
	}
}
