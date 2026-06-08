using System;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C56 RID: 3158
	internal sealed class SPAdministrationMutex
	{
		// Token: 0x0600882D RID: 34861 RVA: 0x003C2AFC File Offset: 0x003C0CFC
		public SPAdministrationMutex(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			this.m_Name = name;
		}

		// Token: 0x0600882E RID: 34862 RVA: 0x003C2B20 File Offset: 0x003C0D20
		public IDisposable Acquire()
		{
			Mutex mutex = null;
			IDisposable disposable;
			try
			{
				try
				{
					ULS.SendTraceTag(1701999922U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Opening mutex '{0}'", new object[] { this.m_Name });
					mutex = Mutex.OpenExisting(this.m_Name);
					ULS.SendTraceTag(1701999923U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Opened mutex '{0}'", new object[] { this.m_Name });
				}
				catch (WaitHandleCannotBeOpenedException)
				{
					ULS.SendTraceTag(1701999924U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Mutex does not exist. Creating new mutex...");
					MutexSecurity mutexSecurity = new MutexSecurity();
					mutexSecurity.AddAccessRule(new MutexAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), MutexRights.FullControl, AccessControlType.Allow));
					mutexSecurity.AddAccessRule(new MutexAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), MutexRights.FullControl, AccessControlType.Allow));
					bool flag;
					mutex = new Mutex(false, this.m_Name, out flag, mutexSecurity);
					ULS.SendTraceTag(1701999925U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Created mutex '{0}'", new object[] { this.m_Name });
				}
				ULS.SendTraceTag(1701999926U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Waiting on mutex '{0}'", new object[] { this.m_Name });
				try
				{
					mutex.WaitOne();
					ULS.SendTraceTag(1701999927U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Acquired mutex '{0}'", new object[] { this.m_Name });
				}
				catch (AbandonedMutexException)
				{
					ULS.SendTraceTag(1701999928U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Acquired abandoned mutex '{0}'", new object[] { this.m_Name });
				}
				disposable = new SPAdministrationMutex.SPAcquiredMutex(mutex, this.m_Name);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1701999929U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Failed to acquire mutex '{0}': {1}", new object[]
				{
					this.m_Name,
					ex.ToString()
				});
				if (mutex != null)
				{
					ULS.SendTraceTag(1702000176U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Closing mutex '{0}'", new object[] { this.m_Name });
					mutex.Close();
					ULS.SendTraceTag(1702000177U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Closed mutex '{0}'", new object[] { this.m_Name });
				}
				throw;
			}
			return disposable;
		}

		// Token: 0x04004C5D RID: 19549
		private string m_Name;

		// Token: 0x02000C57 RID: 3159
		private sealed class SPAcquiredMutex : IDisposable
		{
			// Token: 0x0600882F RID: 34863 RVA: 0x003C2DA0 File Offset: 0x003C0FA0
			internal SPAcquiredMutex(Mutex mutex, string name)
			{
				if (mutex == null)
				{
					throw new ArgumentNullException("mutex");
				}
				this.m_Mutex = mutex;
				this.m_Name = name;
			}

			// Token: 0x06008830 RID: 34864 RVA: 0x003C2DD0 File Offset: 0x003C0FD0
			void IDisposable.Dispose()
			{
				lock (this.m_DisposeLock)
				{
					if (this.m_Mutex == null)
					{
						throw new ObjectDisposedException("SPAcquiredMutex", this.m_Name);
					}
					ULS.SendTraceTag(1701999920U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Releasing mutex '{0}'", new object[] { this.m_Name });
					this.m_Mutex.ReleaseMutex();
					this.m_Mutex = null;
					ULS.SendTraceTag(1701999921U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Released mutex '{0}'", new object[] { this.m_Name });
				}
			}

			// Token: 0x04004C5E RID: 19550
			private Mutex m_Mutex;

			// Token: 0x04004C5F RID: 19551
			private object m_DisposeLock = new object();

			// Token: 0x04004C60 RID: 19552
			private string m_Name;
		}
	}
}
