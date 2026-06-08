using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("75C7C4A3-0FC7-4967-98E8-9FDF4FF9A2CA")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPersistedCustomWebTemplateCollection : SPPersistedChildCollection<SPPersistedCustomWebTemplate>
{
	internal SPPersistedCustomWebTemplateCollection(SPPersistedObject parent)
		: base(parent)
	{
	}
}
