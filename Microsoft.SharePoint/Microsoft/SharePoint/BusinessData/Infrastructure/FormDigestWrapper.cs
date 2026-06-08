using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003804 RID: 14340
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class FormDigestWrapper
	{
		// Token: 0x060211F5 RID: 135669 RVA: 0x00B7E5B8 File Offset: 0x00B7C7B8
		internal static void ValidateFormDigest()
		{
			HttpContext httpContext = HttpContext.Current;
			if ((httpContext != null && httpContext.Request.HttpMethod.Equals("get", StringComparison.OrdinalIgnoreCase)) || !SPUtility.ValidateFormDigest())
			{
				throw new AccessDeniedException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_FormDigestWrapper_ValidationFailed"), new object[0]));
			}
		}
	}
}
