using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.Controls
{
	// Token: 0x02002541 RID: 9537
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class TextBox : TextBox
	{
		// Token: 0x1700700E RID: 28686
		// (get) Token: 0x06017689 RID: 95881 RVA: 0x008EE4E9 File Offset: 0x008EC6E9
		// (set) Token: 0x06017688 RID: 95880 RVA: 0x008EE4E0 File Offset: 0x008EC6E0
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

		// Token: 0x1700700F RID: 28687
		// (get) Token: 0x0601768A RID: 95882 RVA: 0x008EE4F1 File Offset: 0x008EC6F1
		// (set) Token: 0x0601768B RID: 95883 RVA: 0x008EE4F9 File Offset: 0x008EC6F9
		public bool Numeric { get; set; }

		// Token: 0x17007010 RID: 28688
		// (get) Token: 0x0601768D RID: 95885 RVA: 0x008EE50B File Offset: 0x008EC70B
		// (set) Token: 0x0601768C RID: 95884 RVA: 0x008EE502 File Offset: 0x008EC702
		public int Size
		{
			get
			{
				return this.MaxLength;
			}
			set
			{
				this.MaxLength = value;
			}
		}

		// Token: 0x17007011 RID: 28689
		// (get) Token: 0x0601768F RID: 95887 RVA: 0x008EE51C File Offset: 0x008EC71C
		// (set) Token: 0x0601768E RID: 95886 RVA: 0x008EE513 File Offset: 0x008EC713
		public new string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x06017690 RID: 95888 RVA: 0x008EE524 File Offset: 0x008EC724
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			base.Render(writer);
			if (this.m_breakAfter)
			{
				writer.WriteBreak();
			}
		}

		// Token: 0x0400F1A8 RID: 61864
		private bool m_breakAfter = true;
	}
}
