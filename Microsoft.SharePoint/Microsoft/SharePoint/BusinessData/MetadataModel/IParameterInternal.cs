using System;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.MetadataModel
{
	// Token: 0x0200363D RID: 13885
	internal interface IParameterInternal : IParameter, IMetadataObject, IMetadataStruct
	{
		// Token: 0x060203FD RID: 132093
		object CreateDefaultInstanceInternal(IMethodInstance forMethodInstance);
	}
}
