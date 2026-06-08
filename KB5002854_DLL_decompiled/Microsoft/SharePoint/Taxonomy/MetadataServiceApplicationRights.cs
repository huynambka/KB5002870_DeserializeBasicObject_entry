using Microsoft.SharePoint.Administration.AccessControl;

namespace Microsoft.SharePoint.Taxonomy;

internal static class MetadataServiceApplicationRights
{
	private enum RightsMask : ulong
	{
		MetadataRead = 0x1000uL,
		MetadataPartialWrite = 0x2000uL,
		MetadataFullWrite = 0x4000uL
	}

	internal const SPIisWebServiceApplicationRights MetadataRead = (SPIisWebServiceApplicationRights)4096uL;

	internal const SPIisWebServiceApplicationRights MetadataPartialWrite = (SPIisWebServiceApplicationRights)8192uL;

	internal const SPIisWebServiceApplicationRights MetadataFullWrite = (SPIisWebServiceApplicationRights)16384uL;
}
