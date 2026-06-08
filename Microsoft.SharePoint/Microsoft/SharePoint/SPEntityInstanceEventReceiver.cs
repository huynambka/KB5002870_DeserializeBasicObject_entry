using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001371 RID: 4977
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPEntityInstanceEventReceiver : SPEventReceiverBase
	{
		// Token: 0x0600C6E2 RID: 50914 RVA: 0x004FED8D File Offset: 0x004FCF8D
		private void BaseEntityInstanceEventReceiver(SPEntityInstanceEventProperties properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			properties.Status = SPEventReceiverStatus.Continue;
		}

		// Token: 0x0600C6E3 RID: 50915 RVA: 0x004FEDA4 File Offset: 0x004FCFA4
		public virtual void EntityInstanceAdded(SPEntityInstanceEventProperties properties)
		{
			this.BaseEntityInstanceEventReceiver(properties);
		}

		// Token: 0x0600C6E4 RID: 50916 RVA: 0x004FEDAD File Offset: 0x004FCFAD
		public virtual void EntityInstanceUpdated(SPEntityInstanceEventProperties properties)
		{
			this.BaseEntityInstanceEventReceiver(properties);
		}

		// Token: 0x0600C6E5 RID: 50917 RVA: 0x004FEDB6 File Offset: 0x004FCFB6
		public virtual void EntityInstanceDeleted(SPEntityInstanceEventProperties properties)
		{
			this.BaseEntityInstanceEventReceiver(properties);
		}
	}
}
