using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001370 RID: 4976
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPWebEventReceiver : SPEventReceiverBase
	{
		// Token: 0x0600C6D6 RID: 50902 RVA: 0x004FED14 File Offset: 0x004FCF14
		private void BaseWebEventReceiver(SPWebEventProperties properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			properties.Status = SPEventReceiverStatus.Continue;
		}

		// Token: 0x0600C6D7 RID: 50903 RVA: 0x004FED2B File Offset: 0x004FCF2B
		public virtual void SiteDeleting(SPWebEventProperties properties)
		{
			this.BaseWebEventReceiver(properties);
		}

		// Token: 0x0600C6D8 RID: 50904 RVA: 0x004FED34 File Offset: 0x004FCF34
		public virtual void WebDeleting(SPWebEventProperties properties)
		{
			this.BaseWebEventReceiver(properties);
		}

		// Token: 0x0600C6D9 RID: 50905 RVA: 0x004FED3D File Offset: 0x004FCF3D
		public virtual void WebMoving(SPWebEventProperties properties)
		{
			this.BaseWebEventReceiver(properties);
		}

		// Token: 0x0600C6DA RID: 50906 RVA: 0x004FED46 File Offset: 0x004FCF46
		public virtual void SiteMovingFromGeoLocation(SPWebEventProperties properties)
		{
			this.BaseWebEventReceiver(properties);
		}

		// Token: 0x0600C6DB RID: 50907 RVA: 0x004FED4F File Offset: 0x004FCF4F
		public virtual void WebAdding(SPWebEventProperties properties)
		{
			this.BaseWebEventReceiver(properties);
		}

		// Token: 0x0600C6DC RID: 50908 RVA: 0x004FED58 File Offset: 0x004FCF58
		public virtual void SiteDeleted(SPWebEventProperties properties)
		{
			this.BaseWebEventReceiver(properties);
		}

		// Token: 0x0600C6DD RID: 50909 RVA: 0x004FED61 File Offset: 0x004FCF61
		public virtual void WebDeleted(SPWebEventProperties properties)
		{
			this.BaseWebEventReceiver(properties);
		}

		// Token: 0x0600C6DE RID: 50910 RVA: 0x004FED6A File Offset: 0x004FCF6A
		public virtual void WebRestored(SPWebEventProperties properties)
		{
			this.BaseWebEventReceiver(properties);
		}

		// Token: 0x0600C6DF RID: 50911 RVA: 0x004FED73 File Offset: 0x004FCF73
		public virtual void WebMoved(SPWebEventProperties properties)
		{
			this.BaseWebEventReceiver(properties);
		}

		// Token: 0x0600C6E0 RID: 50912 RVA: 0x004FED7C File Offset: 0x004FCF7C
		public virtual void WebProvisioned(SPWebEventProperties properties)
		{
			this.BaseWebEventReceiver(properties);
		}
	}
}
