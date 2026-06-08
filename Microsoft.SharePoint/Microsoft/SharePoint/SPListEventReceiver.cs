using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200136E RID: 4974
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPListEventReceiver : SPEventReceiverBase
	{
		// Token: 0x0600C6B6 RID: 50870 RVA: 0x004FE89A File Offset: 0x004FCA9A
		private void BaseListEventReceiver(SPListEventProperties properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			properties.Status = SPEventReceiverStatus.Continue;
		}

		// Token: 0x0600C6B7 RID: 50871 RVA: 0x004FE8B1 File Offset: 0x004FCAB1
		public virtual void FieldAdding(SPListEventProperties properties)
		{
			this.BaseListEventReceiver(properties);
		}

		// Token: 0x0600C6B8 RID: 50872 RVA: 0x004FE8BA File Offset: 0x004FCABA
		public virtual void FieldUpdating(SPListEventProperties properties)
		{
			this.BaseListEventReceiver(properties);
		}

		// Token: 0x0600C6B9 RID: 50873 RVA: 0x004FE8C3 File Offset: 0x004FCAC3
		public virtual void FieldDeleting(SPListEventProperties properties)
		{
			this.BaseListEventReceiver(properties);
		}

		// Token: 0x0600C6BA RID: 50874 RVA: 0x004FE8CC File Offset: 0x004FCACC
		public virtual void ListAdding(SPListEventProperties properties)
		{
			this.BaseListEventReceiver(properties);
		}

		// Token: 0x0600C6BB RID: 50875 RVA: 0x004FE8D5 File Offset: 0x004FCAD5
		public virtual void ListDeleting(SPListEventProperties properties)
		{
			this.BaseListEventReceiver(properties);
		}

		// Token: 0x0600C6BC RID: 50876 RVA: 0x004FE8DE File Offset: 0x004FCADE
		public virtual void FieldAdded(SPListEventProperties properties)
		{
			this.BaseListEventReceiver(properties);
		}

		// Token: 0x0600C6BD RID: 50877 RVA: 0x004FE8E7 File Offset: 0x004FCAE7
		public virtual void FieldUpdated(SPListEventProperties properties)
		{
			this.BaseListEventReceiver(properties);
		}

		// Token: 0x0600C6BE RID: 50878 RVA: 0x004FE8F0 File Offset: 0x004FCAF0
		public virtual void FieldDeleted(SPListEventProperties properties)
		{
			this.BaseListEventReceiver(properties);
		}

		// Token: 0x0600C6BF RID: 50879 RVA: 0x004FE8F9 File Offset: 0x004FCAF9
		public virtual void ListAdded(SPListEventProperties properties)
		{
			this.BaseListEventReceiver(properties);
		}

		// Token: 0x0600C6C0 RID: 50880 RVA: 0x004FE902 File Offset: 0x004FCB02
		public virtual void ListDeleted(SPListEventProperties properties)
		{
			this.BaseListEventReceiver(properties);
		}
	}
}
