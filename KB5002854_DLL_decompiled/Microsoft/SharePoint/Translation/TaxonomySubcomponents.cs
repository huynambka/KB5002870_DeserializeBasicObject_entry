using System;

namespace Microsoft.SharePoint.Translation;

[Flags]
internal enum TaxonomySubcomponents
{
	None = 0,
	Labels = 1,
	Description = 2,
	BasicTerm = 3,
	NavigationTitle = 4,
	NavigationHoverText = 8,
	NavigationFriendlyUrlSegment = 0x10,
	NavigationProperties = 0x1C,
	SeoBrowserTitle = 0x20,
	SeoDescription = 0x40,
	SeoKeywords = 0x80,
	SeoProperties = 0xE0,
	TranslationSystemProperties = 0x100,
	LocalCustomProperties = 0x1FC,
	FullTerm = 0x1FF,
	VariationsRibbon = 0x1FC,
	VariationsTermStoreManager = 0x1FF,
	StandardTermStoreManagerExport = 0x103,
	StandardTermStoreManagerImport = 0x1FF
}
