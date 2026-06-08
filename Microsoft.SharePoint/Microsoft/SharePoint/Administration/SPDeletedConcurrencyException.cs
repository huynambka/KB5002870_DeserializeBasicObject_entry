using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200088E RID: 2190
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDeletedConcurrencyException : SPConcurrencyException
	{
		// Token: 0x060059B9 RID: 22969 RVA: 0x002B21F4 File Offset: 0x002B03F4
		internal SPDeletedConcurrencyException()
			: base(SPResource.GetString("DeletedConcurrencyException", new object[0]))
		{
		}

		// Token: 0x060059BA RID: 22970 RVA: 0x002B220C File Offset: 0x002B040C
		internal SPDeletedConcurrencyException(object obj)
			: base(SPResource.GetString("DeletedObjectConcurrencyException", new object[] { obj }))
		{
		}
	}
}
