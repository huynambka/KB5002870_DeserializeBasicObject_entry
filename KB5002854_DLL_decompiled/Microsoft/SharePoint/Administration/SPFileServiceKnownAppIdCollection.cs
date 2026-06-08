using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("50D55252-597E-4C60-A130-E63941D69262")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPFileServiceKnownAppIdCollection : SPPersistedChildCollection<SPFileServiceKnownAppId>
{
	internal SPFileServiceKnownAppIdCollection(SPPersistedObject parent)
		: base(parent)
	{
	}
}
