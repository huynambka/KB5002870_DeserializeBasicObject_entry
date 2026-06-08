using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "745E28B9-978E-4625-B668-FFABB1B8035A", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public enum ChangedItemType
{
	Unknown,
	Term,
	TermSet,
	Group,
	TermStore,
	Site
}
