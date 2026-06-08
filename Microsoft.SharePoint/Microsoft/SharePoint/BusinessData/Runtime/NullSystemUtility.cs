using System;
using System.Collections;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003714 RID: 14100
	internal class NullSystemUtility : ISystemUtility
	{
		// Token: 0x1700A62F RID: 42543
		// (get) Token: 0x060209E1 RID: 133601 RVA: 0x00B53FCD File Offset: 0x00B521CD
		public ITypeReflector DefaultTypeReflector
		{
			get
			{
				throw new InvalidProgramException();
			}
		}

		// Token: 0x1700A630 RID: 42544
		// (get) Token: 0x060209E2 RID: 133602 RVA: 0x00B53FD4 File Offset: 0x00B521D4
		public IConnectionManager DefaultConnectionManager
		{
			get
			{
				throw new InvalidProgramException();
			}
		}

		// Token: 0x060209E3 RID: 133603 RVA: 0x00B53FDB File Offset: 0x00B521DB
		public void ExecuteStatic(IMethodInstance mi, ILobSystemInstance si, object[] args, IExecutionContext context)
		{
			throw new InvalidProgramException();
		}

		// Token: 0x060209E4 RID: 133604 RVA: 0x00B53FE2 File Offset: 0x00B521E2
		public IEnumerator CreateEntityInstanceDataEnumerator(object rawStream, ISharedEntityState sharedEntityState)
		{
			throw new InvalidProgramException();
		}
	}
}
