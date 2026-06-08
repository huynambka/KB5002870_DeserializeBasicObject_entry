using System;

namespace Microsoft.SharePoint.Taxonomy;

[Flags]
public enum TaxonomyRights : ulong
{
	None = 0uL,
	EditTerm = 1uL,
	EditTermSet = 2uL,
	EditGroup = 4uL,
	AddTermSetEditPermissions = 8uL,
	ManageTermStore = 0x10uL,
	AddManageTermStorePermissions = 0x20uL,
	Contributor = 0x40uL,
	GroupManager = 0x80uL,
	TermStoreAdministrator = 0x100uL,
	All = 0xFFFuL
}
