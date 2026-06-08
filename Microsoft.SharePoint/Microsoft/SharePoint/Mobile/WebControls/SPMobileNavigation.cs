using System;
using System.Security.Permissions;
using System.Web;
using System.Web.Configuration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025AE RID: 9646
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileNavigation : SPMobileComponent
	{
		// Token: 0x17007108 RID: 28936
		// (get) Token: 0x060178F2 RID: 96498 RVA: 0x008F86AB File Offset: 0x008F68AB
		// (set) Token: 0x060178F3 RID: 96499 RVA: 0x008F86B3 File Offset: 0x008F68B3
		public virtual string Text
		{
			get
			{
				return this.m_Text;
			}
			set
			{
				this.m_Text = value;
			}
		}

		// Token: 0x17007109 RID: 28937
		// (get) Token: 0x060178F4 RID: 96500 RVA: 0x008F86BC File Offset: 0x008F68BC
		protected HttpCapabilitiesBase Capability
		{
			get
			{
				return this.Page.Request.Browser;
			}
		}

		// Token: 0x1700710A RID: 28938
		// (get) Token: 0x060178F5 RID: 96501 RVA: 0x008F86CE File Offset: 0x008F68CE
		protected virtual bool DisplayNavigation
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400F258 RID: 62040
		private string m_Text = string.Empty;
	}
}
