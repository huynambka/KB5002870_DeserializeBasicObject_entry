using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.Office.SharePoint.ClientExtensions;

internal static class BdcServiceApplicationHelper
{
	internal static AdministrationMetadataCatalog GetAdministrationMetadataCatalog()
	{
		return GetAdministrationMetadataCatalog(SPServiceContext.Current);
	}

	internal static AdministrationMetadataCatalog GetAdministrationMetadataCatalog(SPServiceContext serviceContext)
	{
		AdministrationMetadataCatalog result = null;
		BdcService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<BdcService>(string.Empty);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
		{
			result = value.GetAdministrationMetadataCatalog(serviceContext);
		}
		return result;
	}

	internal static DatabaseBackedMetadataCatalog GetDatabaseBackedMetadataCatalog()
	{
		return GetDatabaseBackedMetadataCatalog(SPServiceContext.Current);
	}

	internal static DatabaseBackedMetadataCatalog GetDatabaseBackedMetadataCatalog(SPServiceContext serviceContext)
	{
		DatabaseBackedMetadataCatalog result = null;
		BdcService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<BdcService>(string.Empty);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)value)
		{
			result = value.GetDatabaseBackedMetadataCatalog(serviceContext);
		}
		return result;
	}
}
