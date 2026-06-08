using System;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200382E RID: 14382
	internal interface IParameterMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x060212BB RID: 135867
		uint[] GetParameterIdsForMethod(uint methodId);

		// Token: 0x060212BC RID: 135868
		ParameterCollection GetParameterCollection(uint[] parameterIds);

		// Token: 0x060212BD RID: 135869
		ParameterCollection GetInputParameterCollection(uint[] parameterIds);
	}
}
