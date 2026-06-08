using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("BAC62979-E2CF-41E5-80DD-FE634E2F9FF8")]
internal class SearchBaseBackupRestoreTimerJob : SPJobDefinition
{
	private const string DateTimeFormat = "yyyy.MM.dd HH:mm:ss";

	[Persisted]
	private string m_Error;

	[Persisted]
	private BackupRestoreOperation m_Operation;

	[Persisted]
	private string m_appName;

	[Persisted]
	private int m_Progress;

	[Persisted]
	private bool m_isStartedLongOperation;

	[Persisted]
	private bool m_IsAborted;

	public bool IsAborted
	{
		get
		{
			SearchBaseBackupRestoreTimerJob searchBaseBackupRestoreTimerJob = ((SPPersistedObject)this).Farm.GetObject(((SPPersistedObject)this).Id) as SearchBaseBackupRestoreTimerJob;
			if ((SPPersistedObject)(object)searchBaseBackupRestoreTimerJob != (SPPersistedObject)null)
			{
				return searchBaseBackupRestoreTimerJob.m_IsAborted;
			}
			return false;
		}
		set
		{
			SearchBaseBackupRestoreTimerJob searchBaseBackupRestoreTimerJob = ((SPPersistedObject)this).Farm.GetObject(((SPPersistedObject)this).Id) as SearchBaseBackupRestoreTimerJob;
			if (!((SPPersistedObject)(object)searchBaseBackupRestoreTimerJob != (SPPersistedObject)null))
			{
				return;
			}
			int num = 0;
			while (num < 10)
			{
				searchBaseBackupRestoreTimerJob.m_IsAborted = value;
				try
				{
					((SPPersistedObject)searchBaseBackupRestoreTimerJob).Update();
				}
				catch (SPUpdatedConcurrencyException)
				{
					num++;
					continue;
				}
				break;
			}
			if (num >= 10)
			{
				ULS.SendTraceTag(1718051638u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to set SearchBaseBackupRestoreTimerJob.IsAborted for application {0}. Not aborting timer job.", m_appName);
			}
		}
	}

	public override string Description => StringResourceManager.GetStringWithCultureInfo(LocStringId.SearchBaseBackupRestoreTimerJob_ServerJob_Description, CultureInfo.CurrentCulture);

	internal BackupRestoreOperation Operation => m_Operation;

	internal string FailureMessage
	{
		get
		{
			return m_Error;
		}
		set
		{
			m_Error = value;
		}
	}

	public string AppName => m_appName;

	internal int Progress
	{
		get
		{
			return m_Progress;
		}
		set
		{
			m_Progress = value;
		}
	}

	internal bool IsStartedLongOperation
	{
		get
		{
			return m_isStartedLongOperation;
		}
		private set
		{
			if (m_isStartedLongOperation != value)
			{
				m_isStartedLongOperation = value;
			}
		}
	}

	public SearchBaseBackupRestoreTimerJob()
	{
	}

	protected SearchBaseBackupRestoreTimerJob(SPServer server, string appName, string jobName, string jobTitle, BackupRestoreOperation operation)
		: base(GetName(jobName, operation, appName, ((SPPersistedObject)server).Id.ToString()), (SPService)(object)((SPPersistedObject)server).Farm.TimerService, server, (SPJobLockType)2)
	{
		if (!Enum.IsDefined(typeof(BackupRestoreOperation), operation))
		{
			throw new InvalidEnumArgumentException("operation", (int)operation, typeof(BackupRestoreOperation));
		}
		((SPJobDefinition)this).Title = string.Format(CultureInfo.CurrentCulture, jobTitle, new object[3]
		{
			GetOperationTitle(operation, invariantCulture: false),
			appName,
			((SPPersistedObject)server).Name
		});
		m_Operation = operation;
		m_appName = appName;
	}

	internal void CopyIndexFiles(string src, string dst, bool bValidateDestination)
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)local)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(src);
			if (!directoryInfo.Exists)
			{
				ULS.SendTraceTag(1684697911u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Source directory '" + directoryInfo.FullName + "' not found");
				return;
			}
			long num = 0L;
			if (bValidateDestination)
			{
				DirectoryInfo directoryInfo2 = new DirectoryInfo(dst);
				if (directoryInfo2.Exists)
				{
					DirTreeNode dirTreeNode = new DirTreeNode();
					num = dirTreeNode.Populate(directoryInfo2, 100L);
				}
			}
			DirTreeNode dirTreeNode2 = new DirTreeNode();
			long num2 = dirTreeNode2.Populate(directoryInfo, 100L);
			if (bValidateDestination)
			{
				long num3 = int.Parse("60000000", CultureInfo.InvariantCulture);
				if (num2 > num)
				{
					num3 += num2 - num;
				}
				SearchAdminUtils.ValidateApplicationPath(dst, num3);
			}
			BackupRestoreProgress progress = new BackupRestoreProgress(this, num2);
			IsStartedLongOperation = true;
			((SPPersistedObject)this).Update();
			dirTreeNode2.CopyTo(dst, bCleanupDestination: true, progress);
		}
		else
		{
			ULS.SendTraceTag(1684697912u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SPFarm.Local is null. Skipping CopyIndexFiles.");
		}
	}

	internal static void CreateJobAndWaitForCompletion(SearchBaseBackupRestoreTimerJob job)
	{
		CreateJobAndWaitForCompletion(job, null, 0, TimeSpan.FromDays(30.0));
	}

	internal static void CreateJobAndWaitForCompletion(SearchBaseBackupRestoreTimerJob job, SPBackupRestoreInformation args)
	{
		CreateJobAndWaitForCompletion(job, args, 100, TimeSpan.FromDays(30.0));
	}

	internal static void CreateJobAndWaitForCompletion(SearchBaseBackupRestoreTimerJob job, SPBackupRestoreInformation args, int finalProgress, TimeSpan timeoutTillTimerJobCompletes)
	{
		CreateBackupTimerJob(job);
		WaitTillTimerJobCompletes(job, args, finalProgress, timeoutTillTimerJobCompletes);
	}

	internal static void CreateBackupTimerJob(SearchBaseBackupRestoreTimerJob newJob)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		if ((SPPersistedObject)(object)newJob == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("newJob");
		}
		SearchBaseBackupRestoreTimerJob searchBaseBackupRestoreTimerJob = (SearchBaseBackupRestoreTimerJob)(object)((SPPersistedObject)newJob).Farm.GetObject(((SPPersistedObject)newJob).Name, ((SPPersistedObject)newJob).Parent.Id, ((object)newJob).GetType());
		if ((SPPersistedObject)(object)searchBaseBackupRestoreTimerJob != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1684697913u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Delete existing Search timer job '{0}'.", ((SPPersistedObject)newJob).Name);
			((SPPersistedObject)searchBaseBackupRestoreTimerJob).Delete();
		}
		((SPJobDefinition)newJob).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
		((SPPersistedObject)newJob).Update();
		ULS.SendTraceTag(1684698160u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search timer job '{0}' (id = '{1}') registered.", ((SPPersistedObject)newJob).Name, ((SPPersistedObject)newJob).Id.ToString());
	}

	internal static void WaitTillTimerJobCompletes(SearchBaseBackupRestoreTimerJob job, SPBackupRestoreInformation args, int finalProgress)
	{
		WaitTillTimerJobCompletes(job, args, finalProgress, TimeSpan.FromMinutes(15.0));
	}

	internal static void WaitTillTimerJobCompletes(SearchBaseBackupRestoreTimerJob job, SPBackupRestoreInformation args, int finalProgress, TimeSpan timeoutTillTimerJobCompletes)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Invalid comparison between Unknown and I4
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Invalid comparison between Unknown and I4
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1684698161u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Waiting for Search timer job '{0}' to complete.", ((SPPersistedObject)job).Id.ToString());
		int num = 0;
		if (args != null)
		{
			num = args.CurrentProgress;
		}
		DateTime dateTime = DateTime.Now + timeoutTillTimerJobCompletes;
		while (dateTime > DateTime.Now)
		{
			SearchBaseBackupRestoreTimerJob searchBaseBackupRestoreTimerJob = ((SPPersistedObject)job).Farm.GetObject(((SPPersistedObject)job).Id) as SearchBaseBackupRestoreTimerJob;
			if ((SPPersistedObject)(object)searchBaseBackupRestoreTimerJob != (SPPersistedObject)null && args != null)
			{
				int num2 = num + (int)((double)(finalProgress - num) * (double)searchBaseBackupRestoreTimerJob.Progress / 100.0);
				if (args.CurrentProgress != num2)
				{
					args.CurrentProgress = num2;
				}
			}
			IEnumerable<SPJobHistory> historyEntries = ((SPJobDefinition)job).HistoryEntries;
			if (historyEntries.Count() > 0 || (SPPersistedObject)(object)searchBaseBackupRestoreTimerJob == (SPPersistedObject)null)
			{
				bool flag = false;
				bool flag2 = false;
				string text = string.Empty;
				foreach (SPJobHistory item in historyEntries)
				{
					if ((int)item.Status == 3)
					{
						ULS.SendTraceTag(1684698162u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search timer job '{0}' (id = '{1}') failed on server '{2}': {3}", ((SPPersistedObject)job).Name, ((SPPersistedObject)job).Id.ToString(), ((SPPersistedObject)((SPJobDefinition)job).Server).Name, item.ErrorMessage);
						text = item.ErrorMessage;
						flag = true;
					}
					else if ((int)item.Status == 2)
					{
						flag2 = true;
					}
					else if (string.IsNullOrEmpty(text))
					{
						text = ((object)item.Status).ToString();
					}
				}
				if (flag || (!flag2 && (SPPersistedObject)(object)searchBaseBackupRestoreTimerJob == (SPPersistedObject)null))
				{
					throw new InvalidOperationException(text);
				}
				if (flag2)
				{
					return;
				}
			}
			Thread.Sleep(5000);
		}
		ULS.SendTraceTag(1684698164u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Failed to {0} because timeout reached (Search timer job '{1}'). Check the logs on server '{2}'.", GetOperationTitle(job.Operation, invariantCulture: true), ((SPPersistedObject)job).Id.ToString(), ((SPPersistedObject)((SPJobDefinition)job).Server).Name);
		((SPPersistedObject)job).Delete();
		throw new TimeoutException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.OperationTimeout, CultureInfo.CurrentUICulture), new object[1] { timeoutTillTimerJobCompletes.TotalSeconds }));
	}

	internal static string GetName(string jobName, BackupRestoreOperation operation, string applicationName, string serverName)
	{
		return string.Format(CultureInfo.InvariantCulture, jobName, new object[3]
		{
			GetOperationTitle(operation, invariantCulture: true),
			applicationName,
			serverName
		});
	}

	private static string GetOperationTitle(BackupRestoreOperation operation, bool invariantCulture)
	{
		switch (operation)
		{
		case BackupRestoreOperation.Pause:
			if (!invariantCulture)
			{
				return StringResourceManager.GetString(LocStringId.BackupRestoreOperation_Pause);
			}
			return StringResourceManager.GetInvariantCultureString(LocStringId.BackupRestoreOperation_Pause);
		case BackupRestoreOperation.Resume:
			if (!invariantCulture)
			{
				return StringResourceManager.GetString(LocStringId.BackupRestoreOperation_Resume);
			}
			return StringResourceManager.GetInvariantCultureString(LocStringId.BackupRestoreOperation_Resume);
		case BackupRestoreOperation.Backup:
			if (!invariantCulture)
			{
				return StringResourceManager.GetString(LocStringId.BackupRestoreOperation_Backup);
			}
			return StringResourceManager.GetInvariantCultureString(LocStringId.BackupRestoreOperation_Backup);
		case BackupRestoreOperation.Restore:
			if (!invariantCulture)
			{
				return StringResourceManager.GetString(LocStringId.BackupRestoreOperation_Restore);
			}
			return StringResourceManager.GetInvariantCultureString(LocStringId.BackupRestoreOperation_Restore);
		case BackupRestoreOperation.Unprovision:
			if (!invariantCulture)
			{
				return StringResourceManager.GetString(LocStringId.BackupRestoreOperation_Unprovision);
			}
			return StringResourceManager.GetInvariantCultureString(LocStringId.BackupRestoreOperation_Unprovision);
		case BackupRestoreOperation.Provision:
			if (!invariantCulture)
			{
				return StringResourceManager.GetString(LocStringId.BackupRestoreOperation_Provision);
			}
			return StringResourceManager.GetInvariantCultureString(LocStringId.BackupRestoreOperation_Provision);
		case BackupRestoreOperation.Dismount:
			if (!invariantCulture)
			{
				return StringResourceManager.GetString(LocStringId.BackupRestoreOperation_Dismount);
			}
			return StringResourceManager.GetInvariantCultureString(LocStringId.BackupRestoreOperation_Dismount);
		case BackupRestoreOperation.Mount:
			if (!invariantCulture)
			{
				return StringResourceManager.GetString(LocStringId.BackupRestoreOperation_Mount);
			}
			return StringResourceManager.GetInvariantCultureString(LocStringId.BackupRestoreOperation_Mount);
		case BackupRestoreOperation.FirstPhase:
			if (!invariantCulture)
			{
				return StringResourceManager.GetString(LocStringId.BackupRestoreOperation_FirstPhase);
			}
			return StringResourceManager.GetInvariantCultureString(LocStringId.BackupRestoreOperation_FirstPhase);
		case BackupRestoreOperation.SecondPhase:
			if (!invariantCulture)
			{
				return StringResourceManager.GetString(LocStringId.BackupRestoreOperation_SecondPhase);
			}
			return StringResourceManager.GetInvariantCultureString(LocStringId.BackupRestoreOperation_SecondPhase);
		case BackupRestoreOperation.UnprovisionComponents:
			if (!invariantCulture)
			{
				return StringResourceManager.GetString(LocStringId.BackupRestoreOperation_UnprovisionComponents);
			}
			return StringResourceManager.GetInvariantCultureString(LocStringId.BackupRestoreOperation_UnprovisionComponents);
		default:
			throw new ArgumentOutOfRangeException("operation", operation, string.Empty);
		}
	}
}
