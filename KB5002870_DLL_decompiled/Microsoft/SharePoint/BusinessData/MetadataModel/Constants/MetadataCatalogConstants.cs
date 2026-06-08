using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class MetadataCatalogConstants
{
	public const string BdcMetadataModelElementNamespace = "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog";

	public const string BdcMetadataResourceElementNamespace = "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources";

	internal const string SpGetAdministrationMetadataCatalogByPartitionId = "proc_ar_GetAdministrationMetadataCatalogByPartitionId";

	internal const string SpGetAdministrationMetadataCatalogById = "proc_ar_GetAdministrationMetadataCatalogById";

	internal const string SpCreateAdministrationMetadataCatalog = "proc_ar_CreateAdministrationMetadataCatalog";

	internal const string SpDeleteAdministrationMetadataCatalog = "proc_ar_DeleteAdministrationMetadataCatalog";

	internal const string SpGetCacheInvalidationCountersWithCount = "proc_ar_GetCacheInvalidationCountersWithCount";

	internal const string SPGetImportProgress = "proc_ar_RetrieveProgress";

	internal const string ParamNameLastModified = "@LastModified";

	internal const string ColNameCacheLine = "CacheLine";

	internal const string ColNameCounter = "Counter";

	internal const string ColNameLastModified = "LastModified";

	internal static string GetElementNamespaceForPackageContents(PackageContents packageContents)
	{
		if ((packageContents & PackageContents.Model) == 0)
		{
			return "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog/Resources";
		}
		return "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog";
	}
}
