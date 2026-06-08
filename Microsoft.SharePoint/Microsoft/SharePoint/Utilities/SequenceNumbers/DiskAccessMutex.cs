using System;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers
{
	// Token: 0x020021B2 RID: 8626
	internal class DiskAccessMutex : IDisposable
	{
		// Token: 0x170064E9 RID: 25833
		// (get) Token: 0x0601533B RID: 86843 RVA: 0x0082853C File Offset: 0x0082673C
		// (set) Token: 0x0601533C RID: 86844 RVA: 0x00828544 File Offset: 0x00826744
		public bool IsAcquired { get; private set; }

		// Token: 0x0601533D RID: 86845 RVA: 0x0082854D File Offset: 0x0082674D
		public DiskAccessMutex(string mutexName)
			: this(mutexName, DiskAccessMutex.DefaultAcquisitionTimeout)
		{
		}

		// Token: 0x0601533E RID: 86846 RVA: 0x0082855C File Offset: 0x0082675C
		public DiskAccessMutex(string mutexName, TimeSpan acquisitionTimeout)
		{
			MutexSecurity mutexSecurity = new MutexSecurity();
			mutexSecurity.AddAccessRule(DiskAccessMutex.AccessRule);
			bool flag;
			this.mutex = new Mutex(false, mutexName, out flag, mutexSecurity);
			this.IsAcquired = false;
			try
			{
				if (this.mutex.WaitOne(acquisitionTimeout))
				{
					this.IsAcquired = true;
				}
			}
			catch (AbandonedMutexException)
			{
				ULS.SendTraceTag(21608092U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Monitorable, "Acquired the mutex {0} after it was abanadoned by another process.", new object[] { mutexName });
				this.IsAcquired = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21608093U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Acquiring the mutex {0} failed with exception: {1}", new object[]
				{
					mutexName,
					ex.ToString()
				});
			}
		}

		// Token: 0x0601533F RID: 86847 RVA: 0x00828628 File Offset: 0x00826828
		public void Dispose()
		{
			if (this.IsAcquired)
			{
				this.mutex.ReleaseMutex();
				this.IsAcquired = false;
			}
		}

		// Token: 0x0400DC3C RID: 56380
		private Mutex mutex;

		// Token: 0x0400DC3D RID: 56381
		private static readonly MutexAccessRule AccessRule = new MutexAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), MutexRights.Modify | MutexRights.Synchronize, AccessControlType.Allow);

		// Token: 0x0400DC3E RID: 56382
		private static readonly TimeSpan DefaultAcquisitionTimeout = new TimeSpan(0, 0, 1);
	}
}
