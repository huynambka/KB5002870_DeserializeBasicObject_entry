using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("7F6DCB2C-ED53-4576-8272-ADEF121B6F42")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPJobDefinitionCollection : SPPersistedChildCollection<SPJobDefinition>
{
	internal SPJobDefinitionCollection(SPService service)
		: base((SPPersistedObject)service)
	{
	}

	internal SPJobDefinitionCollection(SPWebApplication webApplication)
		: base((SPPersistedObject)webApplication)
	{
	}
}
