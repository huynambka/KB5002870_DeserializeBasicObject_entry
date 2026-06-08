using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200091D RID: 2333
	[Guid("7F6DCB2C-ED53-4576-8272-ADEF121B6F42")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal class SPAdministrationServiceJobDefinitionCollection : SPPersistedChildCollection<SPAdministrationServiceJobDefinition>
	{
		// Token: 0x060060E6 RID: 24806 RVA: 0x002DD4B2 File Offset: 0x002DB6B2
		internal SPAdministrationServiceJobDefinitionCollection(SPService service)
			: base(service)
		{
		}

		// Token: 0x060060E7 RID: 24807 RVA: 0x002DD4BB File Offset: 0x002DB6BB
		internal SPAdministrationServiceJobDefinitionCollection(SPWebApplication webApplication)
			: base(webApplication)
		{
		}
	}
}
