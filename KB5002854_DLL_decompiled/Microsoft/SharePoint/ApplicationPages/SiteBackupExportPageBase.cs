using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Deployment;

namespace Microsoft.SharePoint.ApplicationPages;

public class SiteBackupExportPageBase : BackupAdminPageBase
{
	private SPSiteCollectionBackupJobDefinition siteBackupJobDef;

	private SPExportJobDefinition exportJobDef;

	internal SPSiteCollectionBackupJobDefinition BackupJob
	{
		get
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected O, but got Unknown
			if ((SPPersistedObject)(object)siteBackupJobDef == (SPPersistedObject)null)
			{
				siteBackupJobDef = (SPSiteCollectionBackupJobDefinition)SPFarm.Local.GetObject("Site Collection Backup", ((SPPersistedObject)SPFarm.Local.TimerService).Id, typeof(SPSiteCollectionBackupJobDefinition));
			}
			return siteBackupJobDef;
		}
	}

	public bool BackupJobExists => (SPPersistedObject)(object)BackupJob != (SPPersistedObject)null;

	protected SPRunningJobStatus SiteBackupJobStatus => ((SPUnattachedContentDatabaseJobDefinition)BackupJob).Status;

	internal SPExportJobDefinition ExportJob
	{
		get
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected O, but got Unknown
			if ((SPPersistedObject)(object)exportJobDef == (SPPersistedObject)null)
			{
				exportJobDef = (SPExportJobDefinition)SPFarm.Local.GetObject("Export Site", ((SPPersistedObject)SPFarm.Local.TimerService).Id, typeof(SPExportJobDefinition));
			}
			return exportJobDef;
		}
	}

	public bool ExportJobExists => (SPPersistedObject)(object)ExportJob != (SPPersistedObject)null;

	public SPRunningJobStatus ExportJobStatus => ((SPUnattachedContentDatabaseJobDefinition)ExportJob).Status;
}
