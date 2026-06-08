using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x0200365E RID: 13918
	[ClientCallableType(ServerTypeId = "E33CCA95-E780-4A9E-8704-FEE069A29E02", CollectionChildItemType = typeof(Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM.TypeDescriptor))]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class TypeDescriptorCollection : ReadOnlyCollection<ITypeDescriptor>, ITypeDescriptorCollection, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<ITypeDescriptor>, IEnumerable<ITypeDescriptor>, IEnumerable
	{
		// Token: 0x0602049F RID: 132255 RVA: 0x00B2F20E File Offset: 0x00B2D40E
		public TypeDescriptorCollection()
			: base(5)
		{
		}

		// Token: 0x060204A0 RID: 132256 RVA: 0x00B2F217 File Offset: 0x00B2D417
		public TypeDescriptorCollection(int capacity)
			: base(capacity)
		{
		}
	}
}
