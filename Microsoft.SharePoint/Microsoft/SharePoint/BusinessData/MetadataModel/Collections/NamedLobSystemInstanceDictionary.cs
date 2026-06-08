using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x02003657 RID: 13911
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class NamedLobSystemInstanceDictionary : ReadOnlyNamedMetadataObjectDictionary<ILobSystemInstance>, INamedLobSystemInstanceDictionary, IReadOnlyNamedDictionary<ILobSystemInstance>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, ILobSystemInstance>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, ILobSystemInstance>>, IEnumerable<KeyValuePair<string, ILobSystemInstance>>, IEnumerable
	{
		// Token: 0x06020484 RID: 132228 RVA: 0x00B2EF63 File Offset: 0x00B2D163
		public NamedLobSystemInstanceDictionary()
			: base(5)
		{
		}

		// Token: 0x06020485 RID: 132229 RVA: 0x00B2EF6C File Offset: 0x00B2D16C
		public NamedLobSystemInstanceDictionary(int size)
			: base(size)
		{
		}

		// Token: 0x1700A538 RID: 42296
		public override KeyValuePair<string, ILobSystemInstance> this[int index]
		{
			get
			{
				return base[index];
			}
		}
	}
}
