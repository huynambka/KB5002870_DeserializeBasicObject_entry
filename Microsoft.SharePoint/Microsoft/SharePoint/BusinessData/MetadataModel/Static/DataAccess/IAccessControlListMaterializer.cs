using System;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200380B RID: 14347
	internal interface IAccessControlListMaterializer : ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x06021217 RID: 135703
		IAccessControlList GetAccessControlListForObject(MetadataObjectStruct mdo);
	}
}
