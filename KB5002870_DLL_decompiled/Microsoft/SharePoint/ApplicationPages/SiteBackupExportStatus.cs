using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SiteBackupExportStatus : SiteBackupExportPageBase
{
	protected ToolBarButton idDeleteBackupJob;

	protected ToolBarButton idDeleteExportJob;

	protected bool DisplaySiteDeleteButton => MakeButtonVisible((SPUnattachedContentDatabaseJobDefinition)(object)base.BackupJob);

	protected bool DisplayExportDeleteButton => MakeButtonVisible((SPUnattachedContentDatabaseJobDefinition)(object)base.ExportJob);

	private static bool MakeButtonVisible(SPUnattachedContentDatabaseJobDefinition jobDef)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		if ((SPPersistedObject)(object)jobDef == (SPPersistedObject)null)
		{
			return false;
		}
		if ((int)jobDef.Status == 1)
		{
			return !jobDef.IsRunning;
		}
		return false;
	}

	protected void Refresh_Click(object sender, EventArgs e)
	{
	}

	protected void DeleteBackupJob_Click(object sender, EventArgs e)
	{
		DeleteJob((SPUnattachedContentDatabaseJobDefinition)(object)base.BackupJob);
	}

	protected void DeleteExportJob_Click(object sender, EventArgs e)
	{
		DeleteJob((SPUnattachedContentDatabaseJobDefinition)(object)base.ExportJob);
	}

	private void DeleteJob(SPUnattachedContentDatabaseJobDefinition jobDef)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (((SPPersistedObject)(object)jobDef != (SPPersistedObject)null && (int)jobDef.Status == 3) || ((int)jobDef.Status == 1 && !jobDef.IsRunning))
		{
			((SPPersistedObject)jobDef).Delete();
		}
		SPUtility.Redirect("SiteBackupOrExportStatus.aspx", (SPRedirectFlags)17, Context);
	}

	protected void DisplayInformation(TextWriter textWriter)
	{
		SPBackupRestoreConfigurationSettings val = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
		Guid jobId = Guid.Empty;
		Guid jobId2 = Guid.Empty;
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			jobId = val.PreviousSiteCollectionBackupJobId;
			jobId2 = val.PreviousExportJobId;
		}
		BackupStatusPage.BackupOutputWriter.WriteBlankLine(textWriter, 2);
		DisplayTitle(textWriter, SPHttpUtility.HtmlEncode(SPResource.GetString("SiteCollectionBackupTimerJobName", new object[0])));
		DisplaySubTitle(textWriter, SPResource.GetString("BackupStatusCurrentJob", new object[0]));
		DisplayTimerJobInformation(textWriter, (SPUnattachedContentDatabaseJobDefinition)(object)base.BackupJob);
		DisplaySubTitle(textWriter, SPResource.GetString("BackupStatusPreviousJob", new object[0]));
		GetJobDefinitionHistory(textWriter, base.Web, jobId, isBackup: true);
		DisplayLine(textWriter);
		DisplayTitle(textWriter, SPHttpUtility.HtmlEncode(SPResource.GetString("ExportTimerJobName", new object[0])));
		DisplaySubTitle(textWriter, SPResource.GetString("BackupStatusCurrentJob", new object[0]));
		DisplayTimerJobInformation(textWriter, (SPUnattachedContentDatabaseJobDefinition)(object)base.ExportJob);
		DisplaySubTitle(textWriter, SPResource.GetString("BackupStatusPreviousJob", new object[0]));
		GetJobDefinitionHistory(textWriter, base.Web, jobId2, isBackup: false);
	}

	private static void DisplayTitle(TextWriter textWriter, string title)
	{
		textWriter.WriteLine("     <tr><td class=\"ms-linksectionheader\" style=\"padding:4px;\" colspan=\"2\">{0}</td></tr>", title);
	}

	private static void DisplaySubTitle(TextWriter textWriter, string subtitle)
	{
		textWriter.WriteLine("     <tr><td style=\"padding:4px;\" colspan=\"2\"><b>{0}</b></td></tr>", subtitle);
	}

	private static void DisplayLine(TextWriter textWriter)
	{
		textWriter.WriteLine("    <tr><td class=\"ms-sectionline\" height=\"1px\" colspan=\"2\"><img src=\"{0}\" width=\"1\" height=\"1\" alt=\"\" /></td></tr>", AdminPageNames.BlankImage);
	}

	private static void DisplayTimerJobInformation(TextWriter textWriter, SPUnattachedContentDatabaseJobDefinition jobDef)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Invalid comparison between Unknown and I4
		if ((SPPersistedObject)(object)jobDef == (SPPersistedObject)null)
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusStatus", new object[0]), SPResource.GetString("BackupStatusNoStatus", new object[0]));
			return;
		}
		SPSiteCollectionBackupJobDefinition val = (SPSiteCollectionBackupJobDefinition)(object)((jobDef is SPSiteCollectionBackupJobDefinition) ? jobDef : null);
		SPExportJobDefinition val2 = (SPExportJobDefinition)(object)((jobDef is SPExportJobDefinition) ? jobDef : null);
		if ((int)jobDef.Status == 2)
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusStatus", new object[0]), SPResource.GetString("BackupStatusSucceeded", new object[0]));
		}
		else if ((int)jobDef.Status == 3)
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusStatus", new object[0]), SPResource.GetString("BackupStatusFailed", new object[0]));
		}
		else if ((int)jobDef.Status == 1 && !jobDef.IsRunning)
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusStatus", new object[0]), SPResource.GetString("BackupStatusInitializing", new object[0]));
		}
		else
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusStatus", new object[0]), SPResource.GetString("BackupStatusRunning", new object[0]));
		}
		BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusRequestedBy", new object[0]), jobDef.RequestedBy);
		BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusSiteCollectionUrl", new object[0]), jobDef.SiteCollectionUrl);
		if ((SPPersistedObject)(object)val2 != (SPPersistedObject)null)
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusServerRelativeUrl", new object[0]), val2.Url);
		}
		if (jobDef.IsUnattached)
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusContentDatabaseAttached", new object[0]), SPResource.GetString("No", new object[0]));
		}
		if (!string.IsNullOrEmpty(jobDef.FailureMessage))
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusFailureMessage", new object[0]), jobDef.FailureMessage);
		}
		string value = null;
		bool? flag = null;
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			value = val.Filename;
			flag = val.Overwrite;
		}
		if ((SPPersistedObject)(object)val2 != (SPPersistedObject)null)
		{
			value = val2.Filename;
			flag = val2.Overwrite;
		}
		if (!string.IsNullOrEmpty(value))
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusFilename", new object[0]), value);
		}
		if ((SPPersistedObject)(object)val2 != (SPPersistedObject)null)
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, SPResource.GetString("ExportOperationLogFile", new object[0]), val2.LogFilename);
		}
		if (flag.HasValue)
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusFilenameOverwrite", new object[0]), flag.Value ? SPResource.GetString("Yes", new object[0]) : SPResource.GetString("No", new object[0]));
		}
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, AdminUtil.GetResource("SCBackupExportStatus_RecoveryStep"), AdminUtil.GetResource("SCBackupExportStatus_SiteBackupRecoveryStep"));
		}
		if ((SPPersistedObject)(object)val2 != (SPPersistedObject)null)
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, AdminUtil.GetResource("SCBackupExportStatus_RecoveryStep"), AdminUtil.GetResource("SCBackupExportStatus_ExportRecoveryStep"));
		}
	}

	internal static void GetJobDefinitionHistory(TextWriter textWriter, SPWeb web, Guid jobId, bool isBackup)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		if (jobId == Guid.Empty)
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusStatus", new object[0]), SPResource.GetString("BackupStatusNoPreviousStatus", new object[0]));
			return;
		}
		using IEnumerator<SPJobHistory> enumerator = new SPJobHistoryEnumerator(SPFarm.Local, (HistoryScope)0, jobId, 1u);
		if (!enumerator.MoveNext())
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, SPResource.GetString("BackupStatusStatus", new object[0]), SPResource.GetString("BackupStatusNoPreviousStatus", new object[0]));
			return;
		}
		SPJobHistory current = enumerator.Current;
		BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, AdminUtil.GetResource("multipages_status"), TimerJobsPage.LocalizeJobStatus(current.Status), ltr: false, allowSimpleFormatting: true);
		BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, AdminUtil.GetResource("JobHistory_Completed"), SPUtility.FormatDate(web, current.EndTime, (SPDateFormat)0));
		TimeSpan timeSpan = current.EndTime - current.StartTime;
		BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, AdminUtil.GetResource("Timer_Duration"), string.Format(CultureInfo.InvariantCulture, AdminUtil.GetResource("Timer_DurationFormat"), new object[3]
		{
			(int)timeSpan.TotalHours,
			timeSpan.Minutes,
			timeSpan.Seconds
		}));
		if (isBackup)
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, AdminUtil.GetResource("SCBackupExportStatus_RecoveryStep"), AdminUtil.GetResource("SCBackupExportStatus_SiteBackupRecoveryStep"));
		}
		else
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, AdminUtil.GetResource("SCBackupExportStatus_RecoveryStep"), AdminUtil.GetResource("SCBackupExportStatus_ExportRecoveryStep"));
		}
		string errorMessage = current.ErrorMessage;
		if (!string.IsNullOrEmpty(errorMessage))
		{
			BackupStatusPage.BackupOutputWriter.WriteGlobalValue(textWriter, AdminUtil.GetResource("JobHistory_ErrorMessage"), current.ErrorMessage);
		}
	}
}
