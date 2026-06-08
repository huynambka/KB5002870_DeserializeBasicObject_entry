using System;
using System.ComponentModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020011F8 RID: 4600
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPEventReceiverBase
	{
		// Token: 0x17003725 RID: 14117
		// (get) Token: 0x0600B743 RID: 46915 RVA: 0x004997D4 File Offset: 0x004979D4
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Use EventFiringEnabled")]
		protected bool EventFiringDisabled
		{
			get
			{
				return SPEventManager.EventFiringDisabled;
			}
		}

		// Token: 0x0600B744 RID: 46916 RVA: 0x004997DB File Offset: 0x004979DB
		[Obsolete("Use EventFiringEnabled")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected void EnableEventFiring()
		{
			SPEventManager.EventFiringDisabled = false;
		}

		// Token: 0x0600B745 RID: 46917 RVA: 0x004997E3 File Offset: 0x004979E3
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Use EventFiringEnabled")]
		protected void DisableEventFiring()
		{
			SPEventManager.EventFiringDisabled = true;
		}

		// Token: 0x17003726 RID: 14118
		// (get) Token: 0x0600B746 RID: 46918 RVA: 0x004997EB File Offset: 0x004979EB
		// (set) Token: 0x0600B747 RID: 46919 RVA: 0x004997F5 File Offset: 0x004979F5
		protected bool EventFiringEnabled
		{
			get
			{
				return !SPEventManager.EventFiringDisabled;
			}
			set
			{
				SPEventManager.EventFiringDisabled = !value;
			}
		}
	}
}
