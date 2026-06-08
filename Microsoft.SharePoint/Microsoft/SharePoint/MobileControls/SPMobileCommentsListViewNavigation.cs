using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002663 RID: 9827
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileCommentsListViewNavigation : SPMobileCommentsNavigation
	{
		// Token: 0x170072E6 RID: 29414
		// (get) Token: 0x06017D08 RID: 97544 RVA: 0x009071DE File Offset: 0x009053DE
		protected override string PageFileName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "viewcomment.aspx";
			}
		}

		// Token: 0x170072E7 RID: 29415
		// (get) Token: 0x06017D09 RID: 97545 RVA: 0x009071E8 File Offset: 0x009053E8
		// (set) Token: 0x06017D0A RID: 97546 RVA: 0x0090723F File Offset: 0x0090543F
		public override string Text
		{
			get
			{
				string text = "NumComments";
				if (SPMobileUtility.IsValidField(this.Item, text))
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					string text2 = Convert.ToString(this.Item[text], invariantCulture);
					return base.Text + " (" + text2 + ")";
				}
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x06017D0B RID: 97547 RVA: 0x00907248 File Offset: 0x00905448
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string text = base.GenerateUrl();
			return SPMobileUtility.AppendViewModeQueryString(text, SPMobilePageViewMode.Detail);
		}
	}
}
