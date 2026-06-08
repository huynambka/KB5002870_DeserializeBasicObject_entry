using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "9DB7D5D7-AD5D-45cd-A08E-75F12FC5D3F4", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public enum ChangedOperationType
{
	Unknown,
	Add,
	Edit,
	[ClientCallable(Name = "DeleteObject", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	Delete,
	Move,
	Copy,
	PathChange,
	Merge,
	[ClientCallable(Name = "ImportObject", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	Import,
	Restore
}
