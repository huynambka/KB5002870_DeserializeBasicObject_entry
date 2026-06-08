using System;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003713 RID: 14099
	internal class NullConnectionManager : IConnectionManager
	{
		// Token: 0x060209DB RID: 133595 RVA: 0x00B53FB4 File Offset: 0x00B521B4
		public void CloseConnection(object connection)
		{
		}

		// Token: 0x060209DC RID: 133596 RVA: 0x00B53FB6 File Offset: 0x00B521B6
		public void FlushConnections()
		{
		}

		// Token: 0x060209DD RID: 133597 RVA: 0x00B53FB8 File Offset: 0x00B521B8
		public object GetConnection()
		{
			return this;
		}

		// Token: 0x060209DE RID: 133598 RVA: 0x00B53FBB File Offset: 0x00B521BB
		public void Initialize(ILobSystemInstance lobSystemInstance)
		{
		}
	}
}
