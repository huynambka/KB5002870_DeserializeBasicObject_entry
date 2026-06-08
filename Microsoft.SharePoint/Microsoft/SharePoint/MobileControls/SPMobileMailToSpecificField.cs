using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.Mobile;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025EA RID: 9706
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileMailToSpecificField : SPMobileBaseTextField
	{
		// Token: 0x06017A6A RID: 96874 RVA: 0x008FD308 File Offset: 0x008FB508
		protected override MobileControl CreateControlForView()
		{
			string text = Convert.ToString(this.ItemFieldValue, CultureInfo.InvariantCulture);
			if (!string.IsNullOrEmpty(text))
			{
				MobileCapabilities mobileCapabilities = (MobileCapabilities)this.Page.Request.Browser;
				return SPMobileUtility.CreateMailToControl(text, mobileCapabilities);
			}
			return base.CreateControlForView();
		}
	}
}
