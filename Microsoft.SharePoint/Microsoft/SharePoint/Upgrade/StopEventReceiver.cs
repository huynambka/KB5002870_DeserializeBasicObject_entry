using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003050 RID: 12368
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class StopEventReceiver
	{
		// Token: 0x170099EE RID: 39406
		// (get) Token: 0x0601DECD RID: 122573 RVA: 0x00A52D92 File Offset: 0x00A50F92
		// (set) Token: 0x0601DECE RID: 122574 RVA: 0x00A52D9A File Offset: 0x00A50F9A
		protected bool Stopped
		{
			get
			{
				return this.m_fStopped;
			}
			set
			{
				this.m_fStopped = value;
			}
		}

		// Token: 0x0601DECF RID: 122575 RVA: 0x00A52DA3 File Offset: 0x00A50FA3
		internal void StopEventHandlerMethod(object sender, EventArgs args)
		{
			this.m_fStopped = true;
		}

		// Token: 0x04019061 RID: 102497
		private bool m_fStopped;
	}
}
