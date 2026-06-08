using System;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM
{
	// Token: 0x0200367D RID: 13949
	[ClientCallableType(ServerTypeId = "48264C2B-6775-458B-88DE-0C2A11938A03", CollectionChildItemType = typeof(FieldValueDictionary))]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal class ReturnParameterCollection : ReadOnlyCollection<FieldValueDictionary>
	{
		// Token: 0x060204FF RID: 132351 RVA: 0x00B30026 File Offset: 0x00B2E226
		internal ReturnParameterCollection()
			: base(5)
		{
		}

		// Token: 0x06020500 RID: 132352 RVA: 0x00B3002F File Offset: 0x00B2E22F
		internal ReturnParameterCollection(int capacity)
			: base(capacity)
		{
		}
	}
}
