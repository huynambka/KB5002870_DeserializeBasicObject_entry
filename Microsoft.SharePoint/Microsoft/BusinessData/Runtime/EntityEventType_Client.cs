using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.Runtime
{
	// Token: 0x020036F9 RID: 14073
	[ClientCallableType(Name = "EntityEventType", ServerTypeId = "7D5E72A8-E4CA-4813-84C4-A479614927D0", ScriptClientNamespace = "SP.BusinessData.Runtime", ValueObject = true)]
	[SubsetCallableType]
	internal enum EntityEventType_Client
	{
		// Token: 0x0401A98E RID: 108942
		None,
		// Token: 0x0401A98F RID: 108943
		ItemAdded,
		// Token: 0x0401A990 RID: 108944
		ItemUpdated,
		// Token: 0x0401A991 RID: 108945
		ItemDeleted
	}
}
