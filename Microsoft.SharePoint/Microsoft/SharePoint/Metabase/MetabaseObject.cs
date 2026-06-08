using System;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Metabase
{
	// Token: 0x02002C29 RID: 11305
	internal class MetabaseObject : IDisposable
	{
		// Token: 0x0601B420 RID: 111648 RVA: 0x0095E717 File Offset: 0x0095C917
		internal MetabaseObject()
		{
		}

		// Token: 0x0601B421 RID: 111649 RVA: 0x0095E71F File Offset: 0x0095C91F
		public MetabaseObject(string serverName)
		{
			if (serverName == null)
			{
				throw new ArgumentNullException("serverName");
			}
			this.m_ServerManager = ServerManager.OpenRemote(serverName);
		}

		// Token: 0x17008A65 RID: 35429
		// (get) Token: 0x0601B422 RID: 111650 RVA: 0x0095E741 File Offset: 0x0095C941
		// (set) Token: 0x0601B423 RID: 111651 RVA: 0x0095E749 File Offset: 0x0095C949
		internal ServerManager InternalServerManager
		{
			get
			{
				return this.m_ServerManager;
			}
			set
			{
				this.m_ServerManager = value;
			}
		}

		// Token: 0x0601B424 RID: 111652 RVA: 0x0095E752 File Offset: 0x0095C952
		public virtual void Update()
		{
			if (this.m_ServerManager == null)
			{
				throw new ObjectDisposedException(base.GetType().Name);
			}
			this.m_ServerManager.CommitChanges();
		}

		// Token: 0x0601B425 RID: 111653 RVA: 0x0095E778 File Offset: 0x0095C978
		public virtual void Dispose()
		{
			if (this.m_ServerManager != null)
			{
				this.m_ServerManager.Dispose();
				this.m_ServerManager = null;
			}
		}

		// Token: 0x04011F1E RID: 73502
		private ServerManager m_ServerManager;
	}
}
