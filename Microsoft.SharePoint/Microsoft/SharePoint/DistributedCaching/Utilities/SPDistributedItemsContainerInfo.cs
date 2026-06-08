using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A46 RID: 6726
	[Guid("39F83A90-619B-41E5-994B-9B293D1FFE68")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPDistributedItemsContainerInfo : SPPersistedObject
	{
		// Token: 0x06010D9E RID: 69022 RVA: 0x00683882 File Offset: 0x00681A82
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPDistributedItemsContainerInfo()
		{
		}

		// Token: 0x06010D9F RID: 69023 RVA: 0x0068388A File Offset: 0x00681A8A
		public SPDistributedItemsContainerInfo(string name, SPDistributedItemsContainerAttributes attributes, SPDistributedCacheContainerType containerType, SPDistributedCacheClusterInfo parent)
			: base(name, parent)
		{
			this._attributes = attributes;
			this._containerType = containerType;
		}

		// Token: 0x1700534A RID: 21322
		// (get) Token: 0x06010DA0 RID: 69024 RVA: 0x006838A3 File Offset: 0x00681AA3
		internal SPDistributedItemsContainerAttributes Attributes
		{
			get
			{
				return this._attributes;
			}
		}

		// Token: 0x1700534B RID: 21323
		// (get) Token: 0x06010DA1 RID: 69025 RVA: 0x006838AB File Offset: 0x00681AAB
		internal SPDistributedCacheContainerType ContainerType
		{
			get
			{
				return this._containerType;
			}
		}

		// Token: 0x0400AD49 RID: 44361
		[Persisted]
		private SPDistributedItemsContainerAttributes _attributes;

		// Token: 0x0400AD4A RID: 44362
		[Persisted]
		private SPDistributedCacheContainerType _containerType;
	}
}
