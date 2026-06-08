using System;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal interface IMethodInstanceMaterializer : IMetadataObjectMaterializer
{
	uint[] GetMethodInstanceIdsForMethod(uint methodId);

	NamedMethodInstanceDictionary GetNamedMethodInstanceDictionary(uint[] methodInstanceIds);

	uint[] GetMethodInstanceIdsForDataClass(uint dataClassId);

	uint GetFinderMethodInstanceIdForEntity(uint entityId);

	uint GetSpecificFinderMethodInstanceIdForEntity(uint entityId);

	uint[] GetViewAccessorMethodInstanceIdsForEntity(uint entityId);

	uint GetCheckAccessMethodInstanceIdForEntity(uint entityId);
}
