using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200269D RID: 9885
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePeoplePickerForm : Form
	{
		// Token: 0x17007357 RID: 29527
		// (get) Token: 0x06017E0D RID: 97805 RVA: 0x0090A0ED File Offset: 0x009082ED
		public override string ID
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "__Mobile_PeoplePickerForm";
			}
		}

		// Token: 0x17007358 RID: 29528
		// (get) Token: 0x06017E0E RID: 97806 RVA: 0x0090A0F4 File Offset: 0x009082F4
		public bool PeopleOnly
		{
			get
			{
				string text = "IsPeopleOnlyField";
				string text2 = base.MobilePage.HiddenVariables[text] as string;
				return !string.IsNullOrEmpty(text2) && text2.Equals("1");
			}
		}

		// Token: 0x17007359 RID: 29529
		// (get) Token: 0x06017E0F RID: 97807 RVA: 0x0090A134 File Offset: 0x00908334
		public int SelectionGroup
		{
			get
			{
				string text = "SelectionGroup";
				int num = 0;
				string text2 = base.MobilePage.HiddenVariables[text] as string;
				if (!string.IsNullOrEmpty(text2) && int.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out num) && num > 0)
				{
					return num;
				}
				return 0;
			}
		}
	}
}
