using System;
using System.Collections;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup;

internal class SPBackupRestoreHistoryCollection
{
	private class HistoryContainer
	{
		private DateTime m_LastUpdate;

		private SPBackupRestoreHistory m_History;

		public SPBackupRestoreHistory History
		{
			get
			{
				return m_History;
			}
			set
			{
				m_LastUpdate = DateTime.UtcNow;
				m_History = value;
			}
		}

		public DateTime LastUpdate => m_LastUpdate;
	}

	private static Hashtable m_HistoryCollection = new Hashtable();

	[MethodImpl(MethodImplOptions.Synchronized)]
	internal static SPBackupRestoreHistory Get(string directory)
	{
		HistoryContainer historyContainer = null;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(directory);
				if (directoryInfo == null || !directoryInfo.Exists)
				{
					throw new DirectoryNotFoundException(SPResource.GetString("BackupDirNotFound", directory, Environment.UserDomainName, Environment.UserName));
				}
				string fullName = directoryInfo.FullName;
				historyContainer = (HistoryContainer)m_HistoryCollection[fullName];
				if (historyContainer == null)
				{
					historyContainer = new HistoryContainer();
					historyContainer.History = new SPBackupRestoreHistory(fullName);
					historyContainer.History.Open();
					if (historyContainer.History.History.Count > 0)
					{
						m_HistoryCollection[fullName] = historyContainer;
					}
				}
				else if (historyContainer.LastUpdate < DateTime.UtcNow.AddHours(-4.0))
				{
					historyContainer.History.Open();
					if (historyContainer.History.History.Count > 0)
					{
						m_HistoryCollection[fullName] = historyContainer;
					}
				}
			}
		}
		catch
		{
			throw;
		}
		return historyContainer.History;
	}

	private SPBackupRestoreHistoryCollection()
	{
	}
}
