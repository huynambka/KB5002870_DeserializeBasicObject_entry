using System;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal static class FormDigestWrapper
{
	internal static void ValidateFormDigest()
	{
		HttpContext current = HttpContext.Current;
		if ((current != null && current.Request.HttpMethod.Equals("get", StringComparison.OrdinalIgnoreCase)) || !SPUtility.ValidateFormDigest())
		{
			throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8682)));
		}
	}
}
