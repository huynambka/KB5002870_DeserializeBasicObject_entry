using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Authentication
{
	// Token: 0x02001022 RID: 4130
	internal sealed class SPApplicationDelegationTable
	{
		// Token: 0x0600A706 RID: 42758 RVA: 0x0043B5E2 File Offset: 0x004397E2
		internal SPApplicationDelegationTable(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			this.m_ServiceContext = serviceContext;
		}

		// Token: 0x0600A707 RID: 42759 RVA: 0x0043B610 File Offset: 0x00439810
		internal SPApplicationDelegation CreateOrUpdateDelegation(SPApplicationDelegationCreationParameters creationParameters)
		{
			if (creationParameters == null)
			{
				throw new ArgumentNullException("creationParameters");
			}
			return this.DelegationTable.CreateOrUpdateDelegation(creationParameters);
		}

		// Token: 0x0600A708 RID: 42760 RVA: 0x0043B62C File Offset: 0x0043982C
		internal IEnumerable<SPApplicationDelegation> LookupDelegations(SPApplicationDelegationLookupKey lookupKey)
		{
			if (lookupKey == null)
			{
				throw new ArgumentNullException("lookupKey");
			}
			return this.DelegationTable.LookupDelegations(lookupKey);
		}

		// Token: 0x0600A709 RID: 42761 RVA: 0x0043B648 File Offset: 0x00439848
		internal void DeleteDelegation(SPApplicationDelegationLookupKey lookupKey)
		{
			if (lookupKey == null)
			{
				throw new ArgumentNullException("lookupKey");
			}
			this.DelegationTable.DeleteDelegation(lookupKey);
		}

		// Token: 0x170032BA RID: 12986
		// (get) Token: 0x0600A70A RID: 42762 RVA: 0x0043B664 File Offset: 0x00439864
		private IApplicationDelegationTable DelegationTable
		{
			get
			{
				if (this.m_DelegationTable == null)
				{
					lock (this.m_DelegationTableLock)
					{
						if (this.m_DelegationTable == null)
						{
							this.m_DelegationTable = new SPAzureAccessControlDelegationTable(this.m_ServiceContext);
						}
					}
				}
				return this.m_DelegationTable;
			}
		}

		// Token: 0x04006084 RID: 24708
		private SPServiceContext m_ServiceContext;

		// Token: 0x04006085 RID: 24709
		private IApplicationDelegationTable m_DelegationTable;

		// Token: 0x04006086 RID: 24710
		private object m_DelegationTableLock = new object();
	}
}
