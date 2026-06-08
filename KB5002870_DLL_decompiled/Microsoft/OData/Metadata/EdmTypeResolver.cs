using System.Collections.Generic;
using Microsoft.OData.Edm;

namespace Microsoft.OData.Metadata;

internal abstract class EdmTypeResolver
{
	internal abstract IEdmEntityType GetElementType(IEdmNavigationSource navigationSource);

	internal abstract IEdmTypeReference GetReturnType(IEdmOperationImport operationImport);

	internal abstract IEdmTypeReference GetReturnType(IEnumerable<IEdmOperationImport> functionImportGroup);

	internal abstract IEdmTypeReference GetParameterType(IEdmOperationParameter operationParameter);
}
