using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002246 RID: 8774
	[NonVisualControl]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ModifySettingsLink : Control
	{
		// Token: 0x17006627 RID: 26151
		// (get) Token: 0x06015818 RID: 88088 RVA: 0x00842DDC File Offset: 0x00840FDC
		public override string ClientID
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.m_idPrefix == null)
				{
					this.m_idPrefix = SPUtility.GetNewIdPrefix(this.Context);
				}
				return SPUtility.GetShortId(this.m_idPrefix, this);
			}
		}

		// Token: 0x06015819 RID: 88089 RVA: 0x00842E03 File Offset: 0x00841003
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
		}

		// Token: 0x0400DE89 RID: 56969
		private string m_idPrefix;
	}
}
