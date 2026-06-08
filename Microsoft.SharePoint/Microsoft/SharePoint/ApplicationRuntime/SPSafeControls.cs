using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FF5 RID: 4085
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSafeControls
	{
		// Token: 0x0600A5D9 RID: 42457 RVA: 0x0043729C File Offset: 0x0043549C
		private SPSafeControls()
		{
		}

		// Token: 0x0600A5DA RID: 42458 RVA: 0x004372A4 File Offset: 0x004354A4
		public static bool IsSafeControl(Type type, SPWeb web)
		{
			if (null == type)
			{
				throw SPUtility.GetStandardArgumentException("type");
			}
			if (web == null)
			{
				throw SPUtility.GetStandardArgumentException("web");
			}
			SafeControls safeControls = web.SafeControls;
			string text;
			return safeControls.IsSafeControl(web.IsAppWeb, type, out text);
		}
	}
}
