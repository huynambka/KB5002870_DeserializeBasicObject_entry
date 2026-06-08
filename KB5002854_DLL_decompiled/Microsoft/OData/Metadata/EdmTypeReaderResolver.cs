using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.Metadata;

internal sealed class EdmTypeReaderResolver : EdmTypeResolver
{
	private readonly IEdmModel model;

	private readonly Func<IEdmType, string, IEdmType> clientCustomTypeResolver;

	public EdmTypeReaderResolver(IEdmModel model, Func<IEdmType, string, IEdmType> clientCustomTypeResolver)
	{
		this.model = model;
		this.clientCustomTypeResolver = clientCustomTypeResolver;
	}

	internal override IEdmEntityType GetElementType(IEdmNavigationSource navigationSource)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		IEdmEntityType val = ExtensionMethods.EntityType(navigationSource);
		if (val == null)
		{
			return null;
		}
		return (IEdmEntityType)ResolveType((IEdmType)(object)val);
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "operationImport.ReturnType is allowed here and the reader code paths should call this method to get to the ReturnType of a operation import.")]
	internal override IEdmTypeReference GetReturnType(IEdmOperationImport operationImport)
	{
		if (operationImport != null && operationImport.Operation.ReturnType != null)
		{
			return ResolveTypeReference(operationImport.Operation.ReturnType);
		}
		return null;
	}

	internal override IEdmTypeReference GetReturnType(IEnumerable<IEdmOperationImport> functionImportGroup)
	{
		IEdmOperationImport operationImport = functionImportGroup.FirstOrDefault();
		return GetReturnType(operationImport);
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "operationParameter.Type is allowed here and the reader code paths should call this method to get to the Type of a operation parameter.")]
	internal override IEdmTypeReference GetParameterType(IEdmOperationParameter operationParameter)
	{
		if (operationParameter != null)
		{
			return ResolveTypeReference(operationParameter.Type);
		}
		return null;
	}

	private IEdmTypeReference ResolveTypeReference(IEdmTypeReference typeReferenceToResolve)
	{
		if (clientCustomTypeResolver == null)
		{
			return typeReferenceToResolve;
		}
		return ResolveType(typeReferenceToResolve.Definition).ToTypeReference(typeReferenceToResolve.IsNullable);
	}

	private IEdmType ResolveType(IEdmType typeToResolve)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		if (clientCustomTypeResolver == null)
		{
			return typeToResolve;
		}
		IEdmCollectionType val = (IEdmCollectionType)(object)((typeToResolve is IEdmCollectionType) ? typeToResolve : null);
		EdmTypeKind typeKind;
		if (val != null && EdmTypeSemantics.IsEntity(val.ElementType))
		{
			IEdmTypeReference elementType = val.ElementType;
			IEdmType type = MetadataUtils.ResolveTypeName(model, null, ExtensionMethods.FullName(elementType), clientCustomTypeResolver, out typeKind);
			return (IEdmType)new EdmCollectionType(type.ToTypeReference(elementType.IsNullable));
		}
		return MetadataUtils.ResolveTypeName(model, null, ExtensionMethods.FullTypeName(typeToResolve), clientCustomTypeResolver, out typeKind);
	}
}
