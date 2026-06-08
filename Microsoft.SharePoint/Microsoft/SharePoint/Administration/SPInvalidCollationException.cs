using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000892 RID: 2194
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPInvalidCollationException : ArgumentException
	{
		// Token: 0x060059C0 RID: 22976 RVA: 0x002B2338 File Offset: 0x002B0538
		internal SPInvalidCollationException(string expectedCollation)
			: base(SPResource.GetString("InvalidDatabaseCollation", new object[] { expectedCollation }))
		{
		}
	}
}
