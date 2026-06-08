using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("7F6DCB2C-ED53-4576-8272-ADEF121B6F42")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class SPAdministrationServiceJobDefinitionCollection : SPPersistedChildCollection<SPAdministrationServiceJobDefinition>
{
	internal SPAdministrationServiceJobDefinitionCollection(SPService service)
		: base((SPPersistedObject)service)
	{
	}

	internal SPAdministrationServiceJobDefinitionCollection(SPWebApplication webApplication)
		: base((SPPersistedObject)webApplication)
	{
	}
}
