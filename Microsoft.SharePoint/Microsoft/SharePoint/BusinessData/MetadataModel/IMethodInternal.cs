using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel
{
	// Token: 0x0200363C RID: 13884
	internal interface IMethodInternal : IMethod, IMetadataObject, IMetadataStruct
	{
		// Token: 0x060203FA RID: 132090
		object[] CreateDefaultParameterInstancesInternal(IMethodInstance forMethodInstance, IParameterCollection nonReturnParameters);

		// Token: 0x060203FB RID: 132091
		IParameterCollection GetNonReturnParameters();

		// Token: 0x060203FC RID: 132092
		IFilterDescriptorCollection GetAllFilterDescriptors();
	}
}
