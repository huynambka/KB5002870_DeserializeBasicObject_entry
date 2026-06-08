using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.MetadataModel;

internal interface IParameterInternal : IParameter, IMetadataObject, IMetadataStruct
{
	object CreateDefaultInstanceInternal(IMethodInstance forMethodInstance);
}
