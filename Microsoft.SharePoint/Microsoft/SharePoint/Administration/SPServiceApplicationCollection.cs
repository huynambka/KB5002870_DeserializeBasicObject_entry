using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B5C RID: 2908
	[Guid("4DB7B1AA-D0ED-459E-A37A-42BD393DFFFC")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPServiceApplicationCollection : SPPersistedChildCollection<SPServiceApplication>
	{
		// Token: 0x06007C20 RID: 31776 RVA: 0x0038F8EC File Offset: 0x0038DAEC
		internal SPServiceApplicationCollection(SPService service)
			: base(service)
		{
		}

		// Token: 0x06007C21 RID: 31777 RVA: 0x0038F8F8 File Offset: 0x0038DAF8
		internal bool MigrateUserAccount(Guid subscriptionId, string oldLogin, string newLogin, IEnumerable<byte[]> allowedOldBinaryIds, byte[] newBinaryId)
		{
			bool flag = false;
			foreach (SPServiceApplication spserviceApplication in this)
			{
				if (spserviceApplication.MigrateUserAccount(subscriptionId, oldLogin, newLogin, allowedOldBinaryIds, newBinaryId))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06007C22 RID: 31778 RVA: 0x0038F950 File Offset: 0x0038DB50
		internal bool MigrateGroupAccount(Guid subscriptionId, string oldLogin, string newLogin, IEnumerable<byte[]> allowedOldBinaryIds, byte[] newBinaryId)
		{
			bool flag = false;
			foreach (SPServiceApplication spserviceApplication in this)
			{
				if (spserviceApplication.MigrateGroupAccount(subscriptionId, oldLogin, newLogin, allowedOldBinaryIds, newBinaryId))
				{
					flag = true;
				}
			}
			return flag;
		}
	}
}
