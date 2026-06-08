using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM
{
	// Token: 0x0200367E RID: 13950
	[ClientCallableType(ServerTypeId = "EA36AF83-3D6A-4AE3-9EB1-4ED8E85EB179")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal class MethodExecutionResult
	{
		// Token: 0x06020501 RID: 132353 RVA: 0x00B30038 File Offset: 0x00B2E238
		internal MethodExecutionResult(ReturnParameterCollection returnParameterCollection)
		{
			this.m_returnParamCollection = returnParameterCollection;
		}

		// Token: 0x1700A561 RID: 42337
		// (get) Token: 0x06020502 RID: 132354 RVA: 0x00B30047 File Offset: 0x00B2E247
		[ClientCallable]
		internal ReturnParameterCollection ReturnParameterCollection
		{
			get
			{
				return this.m_returnParamCollection;
			}
		}

		// Token: 0x0401A853 RID: 108627
		private ReturnParameterCollection m_returnParamCollection;
	}
}
