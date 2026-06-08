using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025E9 RID: 9705
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePhoneCallSpecificField : SPMobileBaseTextField
	{
		// Token: 0x06017A68 RID: 96872 RVA: 0x008FD2C4 File Offset: 0x008FB4C4
		protected override MobileControl CreateControlForView()
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string text = Convert.ToString(this.ItemFieldValue, invariantCulture);
			if (!string.IsNullOrEmpty(text))
			{
				return SPMobileUtility.CreatePhoneCallControl(text, this.TextLengthLimit);
			}
			return base.CreateControlForView();
		}
	}
}
