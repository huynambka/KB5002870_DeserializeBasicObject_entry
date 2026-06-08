using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001FD2 RID: 8146
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPLongOperationState : IDisposable
	{
		// Token: 0x17006087 RID: 24711
		// (get) Token: 0x06014153 RID: 82259 RVA: 0x007C73C8 File Offset: 0x007C55C8
		// (set) Token: 0x06014154 RID: 82260 RVA: 0x007C7408 File Offset: 0x007C5608
		public string Status
		{
			get
			{
				string status;
				using (this.m_lock.AcquireReaderLock())
				{
					status = this.m_status;
				}
				return status;
			}
			set
			{
				using (this.m_lock.AcquireWriterLock())
				{
					this.m_status = value;
				}
			}
		}

		// Token: 0x06014155 RID: 82261 RVA: 0x007C7444 File Offset: 0x007C5644
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Dispose()
		{
			if (this.m_lock != null)
			{
				this.m_lock.Dispose();
			}
		}

		// Token: 0x0400D260 RID: 53856
		private string m_status;

		// Token: 0x0400D261 RID: 53857
		private SPReaderWriterLock m_lock = new SPReaderWriterLock("SPLongOperationState.Status");
	}
}
