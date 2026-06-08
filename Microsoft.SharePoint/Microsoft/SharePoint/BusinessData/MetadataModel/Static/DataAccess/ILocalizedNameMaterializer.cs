using System;
using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200382B RID: 14379
	internal interface ILocalizedNameMaterializer
	{
		// Token: 0x060212B2 RID: 135858
		ILocalizedNameDictionary GetLocalizedNamesForObject(uint metadataObjectId);
	}
}
