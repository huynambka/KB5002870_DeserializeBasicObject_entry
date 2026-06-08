using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200088D RID: 2189
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPConcurrencyException : SPDatabaseException
	{
		// Token: 0x060059B8 RID: 22968 RVA: 0x002B21EB File Offset: 0x002B03EB
		internal SPConcurrencyException(string message)
			: base(message)
		{
		}
	}
}
