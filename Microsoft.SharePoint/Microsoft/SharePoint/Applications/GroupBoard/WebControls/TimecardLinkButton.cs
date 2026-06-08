using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x0200357C RID: 13692
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class TimecardLinkButton : SPLinkButton
	{
		// Token: 0x1700A389 RID: 41865
		// (get) Token: 0x0601FD8C RID: 130444 RVA: 0x00B0A4C4 File Offset: 0x00B086C4
		// (set) Token: 0x0601FD8D RID: 130445 RVA: 0x00B0A502 File Offset: 0x00B08702
		public override SPContext RenderContext
		{
			get
			{
				if (this.m_renderContext == null)
				{
					TemplateBasedControl parentTemplateBasedControl = TemplateBasedControl.GetParentTemplateBasedControl(this);
					if (parentTemplateBasedControl != null)
					{
						this.m_renderContext = parentTemplateBasedControl.RenderContext;
					}
					else
					{
						this.m_renderContext = SPContext.Current;
					}
				}
				return this.m_renderContext;
			}
			set
			{
				this.m_renderContext = value;
			}
		}

		// Token: 0x04019FCB RID: 106443
		private SPContext m_renderContext;
	}
}
