using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("6CEF670D-FE58-4b38-AF3B-43E7C9365E99")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServiceCollection : SPPersistedChildCollection<SPService>
{
	internal SPServiceCollection(SPFarm farm)
		: base((SPPersistedObject)farm)
	{
	}
}
