using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("4E68C56F-8A4B-499a-8EF3-DA981579A826")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPOutboundMobileServiceAccountCollection : SPPersistedChildCollection<SPOutboundMobileServiceAccount>
{
	internal SPOutboundMobileServiceAccountCollection(SPWebApplication parent)
		: base((SPPersistedObject)parent)
	{
	}
}
