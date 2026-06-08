using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02000190 RID: 400
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class MobileEnumExtension
	{
		// Token: 0x06001787 RID: 6023 RVA: 0x00199418 File Offset: 0x00197618
		public static bool FValidate(this FCCAction status)
		{
			switch (status)
			{
			case FCCAction.NotRunYet:
			case FCCAction.ByPass:
			case FCCAction.PushFCCJavaScript:
			case FCCAction.RedirectDirectly:
				return true;
			default:
				return false;
			}
		}
	}
}
