using System;
using System.Runtime.InteropServices;
using System.Threading;
using BihConsumerInterop;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("8358683D-F548-49bd-98B6-AADCF106FCEA")]
internal class SearchBackupStatusMonitor : SPPersistedObject
{
	[Persisted]
	private bool currentlyRunning;

	[Persisted]
	private DateTime lastPingedTime;

	private EventWaitHandle backupCompleteEvent = new EventWaitHandle(initialState: false, EventResetMode.ManualReset);

	private Thread pingThread;

	private static BihConsumerInterop.BihConsumerRetail bihConsumer = new BihConsumerInterop.BihConsumerRetail("", "SearchBackupRestore");

	private void PingThread()
	{
		//IL_0039: Expected O, but got Unknown
		try
		{
			while (!backupCompleteEvent.WaitOne(TimeSpan.FromMinutes(5.0), exitContext: false))
			{
				int num = 0;
				while (true)
				{
					try
					{
						SearchBackupStatusMonitor searchBackupStatusMonitor = (SearchBackupStatusMonitor)((SPPersistedObject)this).Clone();
						searchBackupStatusMonitor.lastPingedTime = DateTime.Now;
						bihConsumer.Behave("SearchBackupStatusMonitor::PingThread");
						((SPPersistedObject)searchBackupStatusMonitor).Update();
					}
					catch (SPUpdatedConcurrencyException ex)
					{
						SPUpdatedConcurrencyException ex2 = ex;
						num++;
						ULS.SendTraceTag(2373836u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0} occurred.\nRetrying'(Iteration-{2})' to store persisted object '{1}'", ((Exception)(object)ex2).GetType(), ((object)this).ToString(), num);
						if (num > 3)
						{
							ULS.SendTraceTag(2373837u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exceeded the maximum retry count, exiting the retry loop.");
							break;
						}
						continue;
					}
					catch (ThreadAbortException)
					{
						continue;
					}
					catch (OutOfMemoryException)
					{
						throw;
					}
					catch (Exception ex5)
					{
						ULS.SendTraceTag(1357063u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Ignoring exception in SearchBackupStatusMonitor.PingStatus(): {0}", ex5.GetType());
					}
					break;
				}
			}
		}
		catch (Exception ex6)
		{
			ULS.SendTraceTag(1718040175u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unexpected exception in SearchBackupStatusMonitor.PingStatus(): {0}", ex6.GetType());
		}
	}

	private void UpdateBackupStatusMonitor(bool currentlyRunning, bool updateLastPingTime)
	{
		//IL_002c: Expected O, but got Unknown
		int num = 0;
		while (true)
		{
			try
			{
				SearchBackupStatusMonitor searchBackupStatusMonitor = (SearchBackupStatusMonitor)((SPPersistedObject)this).Clone();
				searchBackupStatusMonitor.currentlyRunning = currentlyRunning;
				if (updateLastPingTime)
				{
					searchBackupStatusMonitor.lastPingedTime = DateTime.Now;
				}
				((SPPersistedObject)searchBackupStatusMonitor).Update();
				break;
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				SPUpdatedConcurrencyException ex2 = ex;
				num++;
				ULS.SendTraceTag(2373838u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0} occurred.\nRetrying'(Iteration-{2})' to store persisted object '{1}'", ((Exception)(object)ex2).GetType(), ((object)this).ToString(), num);
				if (num > 3)
				{
					ULS.SendTraceTag(2373839u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exceeded the maximum retry count, throwing the SPUpdatedConcurrencyException.");
					throw;
				}
			}
		}
	}

	public SearchBackupStatusMonitor()
	{
	}

	private SearchBackupStatusMonitor(SearchServiceApplication app)
		: base(string.Empty, (SPPersistedObject)(object)app)
	{
	}

	public static SearchBackupStatusMonitor Create(SearchServiceApplication app)
	{
		if ((SPPersistedObject)(object)app == (SPPersistedObject)null)
		{
			return null;
		}
		SPPersistedObject val = ((SPPersistedObject)app).Farm.GetObject(string.Empty, ((SPPersistedObject)app).Id, typeof(SearchBackupStatusMonitor));
		if (val == (SPPersistedObject)null)
		{
			val = (SPPersistedObject)(object)new SearchBackupStatusMonitor(app);
			val.Update(true);
		}
		return (SearchBackupStatusMonitor)(object)val;
	}

	public void StartBackup()
	{
		UpdateBackupStatusMonitor(currentlyRunning: true, updateLastPingTime: true);
		pingThread = new Thread(PingThread);
		pingThread.Start();
	}

	public void EndBackup()
	{
		if (pingThread != null)
		{
			backupCompleteEvent.Set();
			pingThread.Join();
		}
		UpdateBackupStatusMonitor(currentlyRunning: false, updateLastPingTime: false);
	}

	public bool IsBackupRunning()
	{
		if (currentlyRunning && DateTime.Now.Subtract(lastPingedTime) > TimeSpan.FromMinutes(60.0))
		{
			ULS.SendTraceTag(2373840u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Resetting backup monitor status since last ping time reported was '{0}' minutes before.", DateTime.Now.Subtract(lastPingedTime).Minutes);
			UpdateBackupStatusMonitor(currentlyRunning: false, updateLastPingTime: false);
		}
		return currentlyRunning;
	}
}
