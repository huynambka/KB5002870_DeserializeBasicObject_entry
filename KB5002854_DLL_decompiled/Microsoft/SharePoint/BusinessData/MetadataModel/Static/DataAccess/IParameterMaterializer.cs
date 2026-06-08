using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface IParameterMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	uint[] GetParameterIdsForMethod(uint methodId);

	ParameterCollection GetParameterCollection(uint[] parameterIds);

	ParameterCollection GetInputParameterCollection(uint[] parameterIds);
}
