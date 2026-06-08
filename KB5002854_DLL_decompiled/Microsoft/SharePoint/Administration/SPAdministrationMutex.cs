using System;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAdministrationMutex
{
	private sealed class SPAcquiredMutex : IDisposable
	{
		private Mutex m_Mutex;

		private object m_DisposeLock = new object();

		private string m_Name;

		internal SPAcquiredMutex(Mutex mutex, string name)
		{
			if (mutex == null)
			{
				throw new ArgumentNullException("mutex");
			}
			m_Mutex = mutex;
			m_Name = name;
		}

		void IDisposable.Dispose()
		{
			lock (m_DisposeLock)
			{
				if (m_Mutex != null)
				{
					ULS.SendTraceTag(1701999920u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Releasing mutex '{0}'", m_Name);
					m_Mutex.ReleaseMutex();
					m_Mutex = null;
					ULS.SendTraceTag(1701999921u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Released mutex '{0}'", m_Name);
					return;
				}
				throw new ObjectDisposedException("SPAcquiredMutex", m_Name);
			}
		}
	}

	private string m_Name;

	public SPAdministrationMutex(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		m_Name = name;
	}

	public IDisposable Acquire()
	{
		Mutex mutex = null;
		try
		{
			try
			{
				ULS.SendTraceTag(1701999922u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Opening mutex '{0}'", m_Name);
				mutex = Mutex.OpenExisting(m_Name);
				ULS.SendTraceTag(1701999923u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Opened mutex '{0}'", m_Name);
			}
			catch (WaitHandleCannotBeOpenedException)
			{
				ULS.SendTraceTag(1701999924u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Mutex does not exist. Creating new mutex...");
				MutexSecurity mutexSecurity = new MutexSecurity();
				mutexSecurity.AddAccessRule(new MutexAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), MutexRights.FullControl, AccessControlType.Allow));
				mutexSecurity.AddAccessRule(new MutexAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), MutexRights.FullControl, AccessControlType.Allow));
				mutex = new Mutex(initiallyOwned: false, m_Name, out var _, mutexSecurity);
				ULS.SendTraceTag(1701999925u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Created mutex '{0}'", m_Name);
			}
			ULS.SendTraceTag(1701999926u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Waiting on mutex '{0}'", m_Name);
			try
			{
				mutex.WaitOne();
				ULS.SendTraceTag(1701999927u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Acquired mutex '{0}'", m_Name);
			}
			catch (AbandonedMutexException)
			{
				ULS.SendTraceTag(1701999928u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Acquired abandoned mutex '{0}'", m_Name);
			}
			return new SPAcquiredMutex(mutex, m_Name);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1701999929u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to acquire mutex '{0}': {1}", m_Name, ex3.ToString());
			if (mutex != null)
			{
				ULS.SendTraceTag(1702000176u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Closing mutex '{0}'", m_Name);
				mutex.Close();
				ULS.SendTraceTag(1702000177u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Closed mutex '{0}'", m_Name);
			}
			throw;
		}
	}
}
