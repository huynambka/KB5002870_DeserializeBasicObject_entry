using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200124C RID: 4684
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPSecurityEventReceiver : SPEventReceiverBase
	{
		// Token: 0x0600B9BF RID: 47551 RVA: 0x004B705A File Offset: 0x004B525A
		private void BaseSecurityEventReceiver(SPSecurityEventProperties properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			properties.Status = SPEventReceiverStatus.Continue;
		}

		// Token: 0x0600B9C0 RID: 47552 RVA: 0x004B7071 File Offset: 0x004B5271
		public virtual void GroupAdding(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9C1 RID: 47553 RVA: 0x004B707A File Offset: 0x004B527A
		public virtual void GroupUpdating(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9C2 RID: 47554 RVA: 0x004B7083 File Offset: 0x004B5283
		public virtual void GroupDeleting(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9C3 RID: 47555 RVA: 0x004B708C File Offset: 0x004B528C
		public virtual void GroupUserAdding(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9C4 RID: 47556 RVA: 0x004B7095 File Offset: 0x004B5295
		public virtual void GroupUserDeleting(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9C5 RID: 47557 RVA: 0x004B709E File Offset: 0x004B529E
		public virtual void RoleDefinitionAdding(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9C6 RID: 47558 RVA: 0x004B70A7 File Offset: 0x004B52A7
		public virtual void RoleDefinitionUpdating(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9C7 RID: 47559 RVA: 0x004B70B0 File Offset: 0x004B52B0
		public virtual void RoleDefinitionDeleting(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9C8 RID: 47560 RVA: 0x004B70B9 File Offset: 0x004B52B9
		public virtual void RoleAssignmentAdding(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9C9 RID: 47561 RVA: 0x004B70C2 File Offset: 0x004B52C2
		public virtual void RoleAssignmentDeleting(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9CA RID: 47562 RVA: 0x004B70CB File Offset: 0x004B52CB
		public virtual void InheritanceBreaking(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9CB RID: 47563 RVA: 0x004B70D4 File Offset: 0x004B52D4
		public virtual void InheritanceResetting(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9CC RID: 47564 RVA: 0x004B70DD File Offset: 0x004B52DD
		public virtual void GroupAdded(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9CD RID: 47565 RVA: 0x004B70E6 File Offset: 0x004B52E6
		public virtual void GroupUpdated(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9CE RID: 47566 RVA: 0x004B70EF File Offset: 0x004B52EF
		public virtual void GroupDeleted(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9CF RID: 47567 RVA: 0x004B70F8 File Offset: 0x004B52F8
		public virtual void GroupUserAdded(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9D0 RID: 47568 RVA: 0x004B7101 File Offset: 0x004B5301
		public virtual void GroupUserDeleted(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9D1 RID: 47569 RVA: 0x004B710A File Offset: 0x004B530A
		public virtual void RoleDefinitionAdded(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9D2 RID: 47570 RVA: 0x004B7113 File Offset: 0x004B5313
		public virtual void RoleDefinitionUpdated(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9D3 RID: 47571 RVA: 0x004B711C File Offset: 0x004B531C
		public virtual void RoleDefinitionDeleted(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9D4 RID: 47572 RVA: 0x004B7125 File Offset: 0x004B5325
		public virtual void RoleAssignmentAdded(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9D5 RID: 47573 RVA: 0x004B712E File Offset: 0x004B532E
		public virtual void RoleAssignmentDeleted(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9D6 RID: 47574 RVA: 0x004B7137 File Offset: 0x004B5337
		public virtual void InheritanceBroken(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}

		// Token: 0x0600B9D7 RID: 47575 RVA: 0x004B7140 File Offset: 0x004B5340
		public virtual void InheritanceReset(SPSecurityEventProperties properties)
		{
			this.BaseSecurityEventReceiver(properties);
		}
	}
}
