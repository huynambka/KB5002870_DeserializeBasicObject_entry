using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.Controls
{
	// Token: 0x02002565 RID: 9573
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class Panel : Control
	{
		// Token: 0x1700709F RID: 28831
		// (get) Token: 0x06017794 RID: 96148 RVA: 0x008F2185 File Offset: 0x008F0385
		// (set) Token: 0x06017793 RID: 96147 RVA: 0x008F217C File Offset: 0x008F037C
		public bool BreakAfter
		{
			get
			{
				return this.m_breakAfter;
			}
			set
			{
				this.m_breakAfter = value;
			}
		}

		// Token: 0x0400F1EB RID: 61931
		private bool m_breakAfter = true;
	}
}
