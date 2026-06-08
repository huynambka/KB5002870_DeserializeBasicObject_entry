using System;
using System.Diagnostics;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A86 RID: 6790
	internal class SPBackgroundFillerManager
	{
		// Token: 0x170053AA RID: 21418
		// (get) Token: 0x06010F99 RID: 69529 RVA: 0x00692D63 File Offset: 0x00690F63
		public static SPBackgroundFillerManager Current
		{
			get
			{
				return SPThreadContext.Get<SPBackgroundFillerManager>();
			}
		}

		// Token: 0x06010F9A RID: 69530 RVA: 0x00692D6C File Offset: 0x00690F6C
		public SPBackgroundFillerManager()
		{
			SPWebService contentService = SPWebService.ContentService;
			if (contentService != null && contentService.MaximumFileFillersPerOperation > 0)
			{
				this.m_semaCount = contentService.MaximumFileFillersPerOperation;
				return;
			}
			this.m_semaCount = -1;
		}

		// Token: 0x06010F9B RID: 69531 RVA: 0x00692DB8 File Offset: 0x00690FB8
		public void AddRef()
		{
			lock (this.m_lockObj)
			{
				long refCount;
				this.m_refCount = (refCount = this.m_refCount) + 1L;
				if (refCount == 0L)
				{
					if (this.m_semaCount != -1)
					{
						this.m_sema = new SemaphoreSlim(this.m_semaCount, this.m_semaCount);
					}
					else
					{
						this.m_sema = null;
					}
				}
			}
		}

		// Token: 0x06010F9C RID: 69532 RVA: 0x00692E34 File Offset: 0x00691034
		public void Release()
		{
			lock (this.m_lockObj)
			{
				if ((this.m_refCount -= 1L) == 0L && this.m_sema != null)
				{
					if (this.m_sema.CurrentCount != this.m_semaCount)
					{
						ULS.SendTraceTag(6051352U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Current background filler manager count {0} does not match expected.", new object[] { this.m_sema.CurrentCount });
					}
					this.m_sema.Dispose();
					this.m_sema = null;
				}
			}
		}

		// Token: 0x06010F9D RID: 69533 RVA: 0x00692EE4 File Offset: 0x006910E4
		public void Increment()
		{
			if (this.m_sema != null && !this.m_sema.Wait(500))
			{
				ULS.SendTraceTag(5646048U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Could not wait 500ms on background filler manager.");
				if (!this.m_sema.Wait(50000))
				{
					ULS.SendTraceTag(5646049U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Could not wait an extra 50000ms on background filler manager. {0}", new object[]
					{
						new StackTrace()
					});
					throw new TimeoutException("Timeout Occurred waiting for free threads on background filler");
				}
			}
		}

		// Token: 0x06010F9E RID: 69534 RVA: 0x00692F64 File Offset: 0x00691164
		public void Decrement()
		{
			if (this.m_sema != null)
			{
				try
				{
					this.m_sema.Release();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5646050U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "Could not release on background filler manager. {0}", new object[] { ex });
					throw;
				}
			}
		}

		// Token: 0x0400AE2D RID: 44589
		private SemaphoreSlim m_sema;

		// Token: 0x0400AE2E RID: 44590
		private long m_refCount;

		// Token: 0x0400AE2F RID: 44591
		private object m_lockObj = new object();

		// Token: 0x0400AE30 RID: 44592
		private int m_semaCount;
	}
}
