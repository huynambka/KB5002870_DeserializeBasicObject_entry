using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002316 RID: 8982
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	internal class SPPageComponent : WebControl
	{
		// Token: 0x060160B4 RID: 90292 RVA: 0x0086CDCE File Offset: 0x0086AFCE
		public SPPageComponent(string id)
		{
			this.m_id = id;
		}

		// Token: 0x1700692B RID: 26923
		// (get) Token: 0x060160B5 RID: 90293 RVA: 0x0086CDDD File Offset: 0x0086AFDD
		// (set) Token: 0x060160B6 RID: 90294 RVA: 0x0086CDE5 File Offset: 0x0086AFE5
		public virtual string Id
		{
			get
			{
				return this.m_id;
			}
			internal set
			{
				this.m_id = value;
			}
		}

		// Token: 0x060160B7 RID: 90295 RVA: 0x0086CDEE File Offset: 0x0086AFEE
		public void RenderOutput(HtmlTextWriter output)
		{
			this.Render(output);
		}

		// Token: 0x1700692C RID: 26924
		// (get) Token: 0x060160B8 RID: 90296 RVA: 0x0086CDF7 File Offset: 0x0086AFF7
		// (set) Token: 0x060160B9 RID: 90297 RVA: 0x0086CE0D File Offset: 0x0086B00D
		public SPContext RenderContext
		{
			get
			{
				if (this.m_renderContext == null)
				{
					return SPContext.Current;
				}
				return this.m_renderContext;
			}
			set
			{
				this.m_renderContext = value;
			}
		}

		// Token: 0x0400E209 RID: 57865
		private string m_id;

		// Token: 0x0400E20A RID: 57866
		private SPContext m_renderContext;
	}
}
