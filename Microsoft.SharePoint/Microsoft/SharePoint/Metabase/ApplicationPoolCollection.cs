using System;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Metabase
{
	// Token: 0x02002C2B RID: 11307
	internal sealed class ApplicationPoolCollection
	{
		// Token: 0x0601B437 RID: 111671 RVA: 0x0095EBBD File Offset: 0x0095CDBD
		internal ApplicationPoolCollection(ServerManager serverManager)
		{
			this.m_ServerManager = serverManager;
			this.m_ApplicationPools = this.m_ServerManager.ApplicationPools;
		}

		// Token: 0x0601B438 RID: 111672 RVA: 0x0095EBE0 File Offset: 0x0095CDE0
		public ApplicationPool Add(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			ApplicationPool applicationPool = this.m_ApplicationPools.Add(name);
			ApplicationPool applicationPool2 = new ApplicationPool(applicationPool);
			this.m_ServerManager.CommitChanges();
			return applicationPool2;
		}

		// Token: 0x0601B439 RID: 111673 RVA: 0x0095EC1C File Offset: 0x0095CE1C
		public void Remove(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			ApplicationPool applicationPool = this.m_ApplicationPools[name];
			this.m_ApplicationPools.Remove(applicationPool);
			this.m_ServerManager.CommitChanges();
		}

		// Token: 0x0601B43A RID: 111674 RVA: 0x0095EC5B File Offset: 0x0095CE5B
		public bool Contains(string name)
		{
			return this.m_ApplicationPools[name] != null;
		}

		// Token: 0x17008A6F RID: 35439
		public ApplicationPool this[string name]
		{
			get
			{
				ApplicationPool applicationPool = null;
				ApplicationPool applicationPool2 = this.m_ApplicationPools[name];
				if (applicationPool2 != null)
				{
					applicationPool = new ApplicationPool(applicationPool2);
				}
				return applicationPool;
			}
		}

		// Token: 0x04011F2A RID: 73514
		private ServerManager m_ServerManager;

		// Token: 0x04011F2B RID: 73515
		private ApplicationPoolCollection m_ApplicationPools;
	}
}
