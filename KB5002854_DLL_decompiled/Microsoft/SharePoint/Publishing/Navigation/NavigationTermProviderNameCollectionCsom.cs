using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ClientCallableType(ServerTypeId = "4C6CC6D4-AEBF-4C8E-9575-BCBB7034AA92", Name = "NavigationTermProviderNameCollection", CollectionChildItemType = typeof(string), ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class NavigationTermProviderNameCollectionCsom : Collection<string>
{
	public NavigationTermProviderNameCollectionCsom(IList<string> list)
		: base(list)
	{
	}

	[ClientCallableMethod(ClientMethodEndCodeSnippet = "OnAdd({0});", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new void Add(string item)
	{
		base.Add(item);
	}

	[ClientCallableMethod(ClientMethodEndCodeSnippet = "OnClear();", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new void Clear()
	{
		base.Clear();
	}

	[ClientCallableMethod(ClientMethodEndCodeSnippet = "OnRemove({0});", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public new bool Remove(string item)
	{
		return base.Remove(item);
	}
}
