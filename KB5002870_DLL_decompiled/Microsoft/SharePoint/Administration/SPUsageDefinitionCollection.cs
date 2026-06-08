using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("C00EB2EA-9C38-44f3-AC77-64A376EB64C4")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageDefinitionCollection : SPPersistedChildCollection<SPUsageDefinition>
{
	public SPUsageDefinitionCollection(SPFarm farm)
		: base((SPPersistedObject)farm)
	{
	}

	public SPUsageDefinitionCollection(SPFarm farm, Comparison<SPUsageDefinition> comparison)
		: base((SPPersistedObject)farm, comparison)
	{
	}
}
