using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal class BackupRestoreProgress : FileCopyProgressIndicator
{
	private SearchBaseBackupRestoreTimerJob m_Job;

	private long m_TotalSize;

	internal override ulong Processed
	{
		set
		{
			//IL_0079: Expected O, but got Unknown
			int num = ((m_TotalSize != 0) ? ((int)((double)value / (double)m_TotalSize * 100.0)) : 0);
			if (num < 0)
			{
				num = 0;
			}
			if (num > 100)
			{
				num = 100;
			}
			if (num - m_Job.Progress <= 0)
			{
				return;
			}
			if (m_Job.IsAborted)
			{
				throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.BackupRestore_OperationAborted));
			}
			m_Job.Progress = num;
			try
			{
				((SPPersistedObject)m_Job).Update();
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				SPUpdatedConcurrencyException ex2 = ex;
				if (m_Job.IsAborted)
				{
					throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.BackupRestore_OperationAborted));
				}
				ULS.SendTraceTag(1718051636u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Ignoring exception in BackupRestoreProgress.Processed: {0}", ((object)ex2).ToString());
			}
		}
	}

	internal BackupRestoreProgress(SearchBaseBackupRestoreTimerJob job, long totalSize)
	{
		if ((SPPersistedObject)(object)job == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("job");
		}
		m_Job = job;
		m_TotalSize = totalSize;
	}
}
