using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020011F9 RID: 4601
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPItemEventReceiver : SPEventReceiverBase
	{
		// Token: 0x0600B749 RID: 46921 RVA: 0x00499808 File Offset: 0x00497A08
		private void BaseItemEventReceiver(SPItemEventProperties properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			properties.Status = SPEventReceiverStatus.Continue;
		}

		// Token: 0x0600B74A RID: 46922 RVA: 0x0049981F File Offset: 0x00497A1F
		public virtual void ItemAdding(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B74B RID: 46923 RVA: 0x00499828 File Offset: 0x00497A28
		public virtual void ItemUpdating(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B74C RID: 46924 RVA: 0x00499831 File Offset: 0x00497A31
		public virtual void ItemDeleting(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B74D RID: 46925 RVA: 0x0049983A File Offset: 0x00497A3A
		public virtual void ItemCheckingIn(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B74E RID: 46926 RVA: 0x00499843 File Offset: 0x00497A43
		public virtual void ItemCheckingOut(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B74F RID: 46927 RVA: 0x0049984C File Offset: 0x00497A4C
		public virtual void ItemUncheckingOut(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B750 RID: 46928 RVA: 0x00499855 File Offset: 0x00497A55
		public virtual void ItemAttachmentAdding(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B751 RID: 46929 RVA: 0x0049985E File Offset: 0x00497A5E
		public virtual void ItemAttachmentDeleting(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B752 RID: 46930 RVA: 0x00499867 File Offset: 0x00497A67
		public virtual void ItemFileMoving(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B753 RID: 46931 RVA: 0x00499870 File Offset: 0x00497A70
		public virtual void ItemVersionDeleting(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B754 RID: 46932 RVA: 0x00499879 File Offset: 0x00497A79
		public virtual void ItemAdded(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B755 RID: 46933 RVA: 0x00499882 File Offset: 0x00497A82
		public virtual void ItemUpdated(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B756 RID: 46934 RVA: 0x0049988B File Offset: 0x00497A8B
		public virtual void ItemDeleted(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B757 RID: 46935 RVA: 0x00499894 File Offset: 0x00497A94
		public virtual void ItemCheckedIn(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B758 RID: 46936 RVA: 0x0049989D File Offset: 0x00497A9D
		public virtual void ItemCheckedOut(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B759 RID: 46937 RVA: 0x004998A6 File Offset: 0x00497AA6
		public virtual void ItemUncheckedOut(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B75A RID: 46938 RVA: 0x004998AF File Offset: 0x00497AAF
		public virtual void ItemAttachmentAdded(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B75B RID: 46939 RVA: 0x004998B8 File Offset: 0x00497AB8
		public virtual void ItemAttachmentDeleted(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B75C RID: 46940 RVA: 0x004998C1 File Offset: 0x00497AC1
		public virtual void ItemFileMoved(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B75D RID: 46941 RVA: 0x004998CA File Offset: 0x00497ACA
		public virtual void ItemFileConverted(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B75E RID: 46942 RVA: 0x004998D3 File Offset: 0x00497AD3
		public virtual void ItemVersionDeleted(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}

		// Token: 0x0600B75F RID: 46943 RVA: 0x004998DC File Offset: 0x00497ADC
		public virtual void ContextEvent(SPItemEventProperties properties)
		{
			this.BaseItemEventReceiver(properties);
		}
	}
}
