using System;
using Cobalt;
using Cobalt.Base;

namespace Microsoft.SharePoint.Utilities;

internal static class SPStaticGuids
{
	public static ExtendedGuid HeaderCellIdContext = new ExtendedGuid(new ArrayGuid(new Guid("84defab9-aaa3-4a0d-a3a8-520c77ac7073"), cacheToString: true), 1u);

	public static ExtendedGuid HeaderCellIdValue = new ExtendedGuid(new ArrayGuid(new Guid("111E4CF3-7FEF-4087-AF6A-B9544ACD334D"), cacheToString: true), 1u);

	public static ExtendedGuid DefaultRootIdValue = new ExtendedGuid(new ArrayGuid(new Guid("4a3717f8-1c14-49e7-9526-81d942de1741"), cacheToString: true), 1u);

	public static ExtendedGuid RootObjectIdValue = new ExtendedGuid(new ArrayGuid(new Guid("B4760B1A-FBDF-4AE3-9D08-53219D8A8D21"), cacheToString: true), 1u);

	public static ExtendedGuid BsnOpaqueKnowledgeGuid = new ExtendedGuid(new ArrayGuid(new Guid("60D8C359-88AE-43ed-9564-C4433552529D"), cacheToString: true), 1u);

	public static ExtendedGuid VersionIdPostFileSchemaUpgrade = new ExtendedGuid(new ArrayGuid(new Guid("e047b4fd-ef92-41df-9c1d-2e66c64e57a5"), cacheToString: true), 0u);

	public static ExtendedGuid VersionIdPostBlobStoreUpgrade = new ExtendedGuid(new ArrayGuid(new Guid("e047b4fd-ef92-41df-9c1d-2e66c64e57a5"), cacheToString: true), 1u);

	public static ExtendedGuid VersionIdPostWaterlineGuidMigration = new ExtendedGuid(new ArrayGuid(new Guid("e047b4fd-ef92-41df-9c1d-2e66c64e57a5"), cacheToString: true), 2u);

	public static ExtendedGuid NonOdbContent = new ExtendedGuid(new ArrayGuid(new Guid("06BCB97B-866A-4fc3-A215-9A23E191AE95"), cacheToString: true), 1u);
}
