using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023B2 RID: 9138
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPCalendarTabContainer : RenderingTemplateContainer
	{
		// Token: 0x060166BB RID: 91835 RVA: 0x008946BA File Offset: 0x008928BA
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.m_spContext = SPContext.GetContext(this.Context);
		}

		// Token: 0x060166BC RID: 91836 RVA: 0x008946D4 File Offset: 0x008928D4
		public SPCalendarTabContainer(object obj)
		{
			this.m_Obj = obj;
		}

		// Token: 0x17006B5A RID: 27482
		// (get) Token: 0x060166BD RID: 91837 RVA: 0x008946EE File Offset: 0x008928EE
		public new object DataItem
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_Obj;
			}
		}

		// Token: 0x17006B5B RID: 27483
		// (get) Token: 0x060166BE RID: 91838 RVA: 0x008946F6 File Offset: 0x008928F6
		// (set) Token: 0x060166BF RID: 91839 RVA: 0x00894721 File Offset: 0x00892921
		public string Direction
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_Direction))
				{
					this.m_Direction = SPResource.GetString("DirectionDirValue", new object[0]);
				}
				return this.m_Direction;
			}
			set
			{
				this.m_Direction = value;
			}
		}

		// Token: 0x0400E57C RID: 58748
		private object m_Obj;

		// Token: 0x0400E57D RID: 58749
		private SPContext m_spContext;

		// Token: 0x0400E57E RID: 58750
		private string m_Direction = string.Empty;
	}
}
