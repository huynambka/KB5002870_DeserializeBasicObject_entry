using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ClientCallableType(ServerTypeId = "E651F3AF-BF88-44BA-8208-798EBF7D4F1F", Name = "NavigationTermCollection", CollectionChildItemType = typeof(NavigationTerm), ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class NavigationTermCollectionCsom : ReadOnlyCollection<NavigationTerm>
{
	public NavigationTermCollectionCsom(IList<NavigationTerm> list)
		: base(list)
	{
	}
}
