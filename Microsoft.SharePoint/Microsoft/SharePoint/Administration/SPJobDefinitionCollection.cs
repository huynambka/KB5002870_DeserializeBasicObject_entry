using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200091C RID: 2332
	[Guid("7F6DCB2C-ED53-4576-8272-ADEF121B6F42")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPJobDefinitionCollection : SPPersistedChildCollection<SPJobDefinition>
	{
		// Token: 0x060060E4 RID: 24804 RVA: 0x002DD4A0 File Offset: 0x002DB6A0
		internal SPJobDefinitionCollection(SPService service)
			: base(service)
		{
		}

		// Token: 0x060060E5 RID: 24805 RVA: 0x002DD4A9 File Offset: 0x002DB6A9
		internal SPJobDefinitionCollection(SPWebApplication webApplication)
			: base(webApplication)
		{
		}
	}
}
