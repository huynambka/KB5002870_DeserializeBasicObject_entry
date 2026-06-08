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
	// Token: 0x02003656 RID: 13910
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class NamedLobSystemDictionary : ReadOnlyNamedMetadataObjectDictionary<ILobSystem>, INamedLobSystemDictionary, IReadOnlyNamedDictionary<ILobSystem>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, ILobSystem>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, ILobSystem>>, IEnumerable<KeyValuePair<string, ILobSystem>>, IEnumerable
	{
		// Token: 0x06020481 RID: 132225 RVA: 0x00B2EF48 File Offset: 0x00B2D148
		public NamedLobSystemDictionary()
			: base(5)
		{
		}

		// Token: 0x06020482 RID: 132226 RVA: 0x00B2EF51 File Offset: 0x00B2D151
		public NamedLobSystemDictionary(int size)
			: base(size)
		{
		}

		// Token: 0x1700A537 RID: 42295
		public override KeyValuePair<string, ILobSystem> this[int index]
		{
			get
			{
				return base[index];
			}
		}
	}
}
