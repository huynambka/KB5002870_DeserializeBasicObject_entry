using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.OData.Edm;

namespace Microsoft.OData.Metadata;

internal sealed class EdmTypeWriterResolver : EdmTypeResolver
{
	internal static EdmTypeWriterResolver Instance = new EdmTypeWriterResolver();

	private EdmTypeWriterResolver()
	{
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "IEntitySetBase.ElementType is allowed here and the writer code paths should call this method to get to the ElementType of a set.")]
	internal override IEdmEntityType GetElementType(IEdmNavigationSource navigationSource)
	{
		return ExtensionMethods.EntityType(navigationSource);
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "operationImport.ReturnType is allowed here and the writer code paths should call this method to get to the ReturnType of a operation import.")]
	internal override IEdmTypeReference GetReturnType(IEdmOperationImport operationImport)
	{
		if (operationImport != null)
		{
			return operationImport.Operation.ReturnType;
		}
		return null;
	}

	internal override IEdmTypeReference GetReturnType(IEnumerable<IEdmOperationImport> functionImportGroup)
	{
		throw new ODataException(Strings.General_InternalError(InternalErrorCodes.EdmTypeWriterResolver_GetReturnTypeForOperationImportGroup));
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "operationParameter.Type is allowed here and the writer code paths should call this method to get to the Type of a function parameter.")]
	internal override IEdmTypeReference GetParameterType(IEdmOperationParameter operationParameter)
	{
		if (operationParameter != null)
		{
			return operationParameter.Type;
		}
		return null;
	}
}
