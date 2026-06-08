using System;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants
{
	// Token: 0x0200366D RID: 13933
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class MetadataCatalogConstants
	{
		// Token: 0x060204A1 RID: 132257 RVA: 0x00B2F220 File Offset: 0x00B2D420
		internal static string GetElementNamespaceForPackageContents(PackageContents packageContents)
		{
			if ((packageContents & PackageContents.Model) == PackageContents.None)
			{
				return "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources";
			}
			return "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog";
		}

		// Token: 0x0401A700 RID: 108288
		public const string BdcMetadataModelElementNamespace = "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog";

		// Token: 0x0401A701 RID: 108289
		public const string BdcMetadataResourceElementNamespace = "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources";

		// Token: 0x0401A702 RID: 108290
		internal const string SpGetAdministrationMetadataCatalogByPartitionId = "proc_ar_GetAdministrationMetadataCatalogByPartitionId";

		// Token: 0x0401A703 RID: 108291
		internal const string SpGetAdministrationMetadataCatalogById = "proc_ar_GetAdministrationMetadataCatalogById";

		// Token: 0x0401A704 RID: 108292
		internal const string SpCreateAdministrationMetadataCatalog = "proc_ar_CreateAdministrationMetadataCatalog";

		// Token: 0x0401A705 RID: 108293
		internal const string SpDeleteAdministrationMetadataCatalog = "proc_ar_DeleteAdministrationMetadataCatalog";

		// Token: 0x0401A706 RID: 108294
		internal const string SpGetCacheInvalidationCountersWithCount = "proc_ar_GetCacheInvalidationCountersWithCount";

		// Token: 0x0401A707 RID: 108295
		internal const string SPGetImportProgress = "proc_ar_RetrieveProgress";

		// Token: 0x0401A708 RID: 108296
		internal const string ParamNameLastModified = "@LastModified";

		// Token: 0x0401A709 RID: 108297
		internal const string ColNameCacheLine = "CacheLine";

		// Token: 0x0401A70A RID: 108298
		internal const string ColNameCounter = "Counter";

		// Token: 0x0401A70B RID: 108299
		internal const string ColNameLastModified = "LastModified";
	}
}
