using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.FileStore;

internal class StoreConfig
{
	public long MaxSizePerPartition { get; private set; }

	public bool NeedRemoveRequestGuid { get; private set; }

	public bool SupportsDirectWriteToAzure { get; private set; }

	public bool SupportsNonContentDirectWrite { get; private set; }

	public bool EnableDirectWriteToAbs { get; private set; }

	public bool EnableNonContentDirectWrite { get; private set; }

	public bool EnableAbsLocationIdOnAbsWrite { get; private set; }

	public bool SupportsPreviewAlloc { get; private set; }

	public bool SupportsNewSiteKeyNotification { get; private set; }

	public bool SiteHasSiteKeyEnabled { get; private set; }

	public bool DirectWriteToAzureEnabled { get; private set; }

	public StoreConfig(SPFarm farm, ConciseFileStateInfo conciseFileStateInfo, bool isForContent)
	{
		MaxSizePerPartition = long.MaxValue;
		SiteHasSiteKeyEnabled = conciseFileStateInfo.IsSiteKeyEnabled;
		SPContentDatabase sPContentDatabase = ((farm != null) ? (farm.GetObject(conciseFileStateInfo.ConciseFileInfo.ContentDatabaseId) as SPContentDatabase) : null);
		if (sPContentDatabase != null)
		{
			NeedRemoveRequestGuid = !sPContentDatabase.SupportsABSForDocStreams;
			MaxSizePerPartition = (long)sPContentDatabase.WebApplication.GetMaxFileSizeForExtensionInBytes(conciseFileStateInfo.FileType.Extension);
			SupportsDirectWriteToAzure = sPContentDatabase.SupportsDirectWriteToAzure;
			SupportsNonContentDirectWrite = sPContentDatabase.SupportsNonContentDirectWriteToAzure;
			EnableDirectWriteToAbs = sPContentDatabase.EnableDirectWriteToAbs;
			EnableNonContentDirectWrite = sPContentDatabase.EnableNonContentDirectWriteToAbs;
			EnableAbsLocationIdOnAbsWrite = sPContentDatabase.SupportsAbsDirectWriteWithAbsLocator;
			SupportsPreviewAlloc = sPContentDatabase.SupportsPreviewAlloc;
			SupportsNewSiteKeyNotification = sPContentDatabase.SupportsNewSiteKeyNotification;
		}
		if (!SupportsNewSiteKeyNotification && SiteHasSiteKeyEnabled)
		{
			SiteHasSiteKeyEnabled = SPFileStreamManager.ForceCheckSiteForSiteKeyEnabled(conciseFileStateInfo.ConciseFileInfo.SiteId);
		}
		DirectWriteToAzureEnabled = ((!isForContent) ? (SupportsNonContentDirectWrite && EnableNonContentDirectWrite) : (SupportsDirectWriteToAzure && EnableDirectWriteToAbs)) && SPFileStreamStore.IsDirectWriteToAzureEnabled(farm, conciseFileStateInfo.ConciseFileInfo.ContentDatabaseId, null, conciseFileStateInfo.Partition.SqlId, conciseFileStateInfo.FileType.Extension, out var _);
	}
}
