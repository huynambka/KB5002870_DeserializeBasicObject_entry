using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002334 RID: 9012
	[ParseChildren(true)]
	[PersistChildren(false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class RenderingTemplate : Control
	{
		// Token: 0x17006970 RID: 26992
		// (get) Token: 0x060161BD RID: 90557 RVA: 0x00875632 File Offset: 0x00873832
		// (set) Token: 0x060161BE RID: 90558 RVA: 0x0087563A File Offset: 0x0087383A
		[TemplateContainer(typeof(RenderingTemplateContainer))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ITemplate Template
		{
			get
			{
				return this.m_renderTemplate;
			}
			set
			{
				this.m_renderTemplate = value;
			}
		}

		// Token: 0x0400E2D4 RID: 58068
		private ITemplate m_renderTemplate;
	}
}
