using System;
using System.Collections;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Service
{
	// Token: 0x020020CF RID: 8399
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPServiceDiagnosticsContext : IExtension<OperationContext>
	{
		// Token: 0x170062AE RID: 25262
		// (get) Token: 0x060149EF RID: 84463 RVA: 0x007FAA07 File Offset: 0x007F8C07
		public IDictionary Items
		{
			get
			{
				return this.m_Items;
			}
		}

		// Token: 0x060149F0 RID: 84464 RVA: 0x007FAA0F File Offset: 0x007F8C0F
		public void ServiceDiagnosticsContext()
		{
		}

		// Token: 0x060149F1 RID: 84465 RVA: 0x007FAA11 File Offset: 0x007F8C11
		void IExtension<OperationContext>.Attach(OperationContext owner)
		{
		}

		// Token: 0x060149F2 RID: 84466 RVA: 0x007FAA13 File Offset: 0x007F8C13
		void IExtension<OperationContext>.Detach(OperationContext owner)
		{
		}

		// Token: 0x0400D72A RID: 55082
		private Hashtable m_Items = new Hashtable();
	}
}
