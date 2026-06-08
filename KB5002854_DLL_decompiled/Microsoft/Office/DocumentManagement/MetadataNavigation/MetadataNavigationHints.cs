using System;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

[Flags]
internal enum MetadataNavigationHints
{
	NoSettings = 0,
	HasMetadataHierarchies = 1,
	HidesFoldersHierarchy = 2,
	HasKeyFilters = 4,
	HasPlvSettings = 8
}
