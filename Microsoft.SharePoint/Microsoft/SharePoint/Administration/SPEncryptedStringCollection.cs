using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200088A RID: 2186
	[Guid("42177D7E-659A-4cca-9012-E29D1E9E0A90")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPEncryptedStringCollection : SPPersistedTypeCollection<SPEncryptedString>
	{
		// Token: 0x060059B0 RID: 22960 RVA: 0x002B219C File Offset: 0x002B039C
		internal SPEncryptedStringCollection(SPFarm farm)
			: base(farm)
		{
		}
	}
}
