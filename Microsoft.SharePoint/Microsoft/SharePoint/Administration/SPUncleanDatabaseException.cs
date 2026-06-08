using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000891 RID: 2193
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPUncleanDatabaseException : ArgumentException
	{
		// Token: 0x060059BF RID: 22975 RVA: 0x002B2308 File Offset: 0x002B0508
		internal SPUncleanDatabaseException(string databaseName, string serverName)
			: base(SPResource.GetString("UncleanDatabase", new object[] { databaseName, serverName }))
		{
		}
	}
}
