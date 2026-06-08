using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Metadata;

internal static class MetadataUtils
{
	internal static IEnumerable<IEdmDirectValueAnnotation> GetODataAnnotations(this IEdmModel model, IEdmElement annotatable)
	{
		return ExtensionMethods.DirectValueAnnotations(model, annotatable)?.Where((IEdmDirectValueAnnotation a) => a.NamespaceUri == "http://docs.oasis-open.org/odata/ns/metadata");
	}

	internal static IEdmType ResolveTypeNameForWrite(IEdmModel model, string typeName)
	{
		EdmTypeKind typeKind;
		return ResolveTypeName(model, null, typeName, null, out typeKind);
	}

	internal static IEdmType ResolveTypeNameForRead(IEdmModel model, IEdmType expectedType, string typeName, Func<IEdmType, string, IEdmType> clientCustomTypeResolver, out EdmTypeKind typeKind)
	{
		return ResolveTypeName(model, expectedType, typeName, clientCustomTypeResolver, out typeKind);
	}

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "IEdmModel.FindType is allowed here and all other places should call this method to get to the type.")]
	internal static IEdmType ResolveTypeName(IEdmModel model, IEdmType expectedType, string typeName, Func<IEdmType, string, IEdmType> customTypeResolver, out EdmTypeKind typeKind)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		IEdmType val = null;
		string collectionItemTypeName = EdmLibraryExtensions.GetCollectionItemTypeName(typeName);
		if (collectionItemTypeName == null)
		{
			if (customTypeResolver != null && model.IsUserModel())
			{
				val = customTypeResolver(expectedType, typeName);
				if (val == null)
				{
					throw new ODataException(Strings.MetadataUtils_ResolveTypeName(typeName));
				}
			}
			else
			{
				val = (IEdmType)(object)ExtensionMethods.FindType(model, typeName);
			}
			typeKind = (EdmTypeKind)((val != null) ? ((int)val.TypeKind) : 0);
		}
		else
		{
			typeKind = (EdmTypeKind)4;
			IEdmType expectedType2 = null;
			if (customTypeResolver != null && expectedType != null && (int)expectedType.TypeKind == 4)
			{
				expectedType2 = ((IEdmCollectionType)expectedType).ElementType.Definition;
			}
			EdmTypeKind typeKind2;
			IEdmType val2 = ResolveTypeName(model, expectedType2, collectionItemTypeName, customTypeResolver, out typeKind2);
			if (val2 != null)
			{
				val = (IEdmType)(object)EdmLibraryExtensions.GetCollectionType(val2);
			}
		}
		return val;
	}

	[SuppressMessage("DataWeb.Usage", "AC0014:DoNotHandleProhibitedExceptionsRule", Justification = "ExceptionUtils.IsCatchableExceptionType is being used correctly")]
	internal static IEdmOperation[] CalculateBindableOperationsForType(IEdmType bindingType, IEdmModel model, EdmTypeResolver edmTypeResolver)
	{
		List<IEdmOperation> list = null;
		try
		{
			list = ExtensionMethods.FindBoundOperations(model, bindingType).ToList();
		}
		catch (Exception ex)
		{
			if (!ExceptionUtils.IsCatchableExceptionType(ex))
			{
				throw;
			}
			throw new ODataException(Strings.MetadataUtils_CalculateBindableOperationsForType(ExtensionMethods.FullTypeName(bindingType)), ex);
		}
		List<IEdmOperation> list2 = new List<IEdmOperation>();
		foreach (IEdmOperation item in list.EnsureOperationsBoundWithBindingParameter())
		{
			IEdmOperationParameter operationParameter = item.Parameters.FirstOrDefault();
			IEdmType definition = edmTypeResolver.GetParameterType(operationParameter).Definition;
			if (definition.IsAssignableFrom(bindingType))
			{
				list2.Add(item);
			}
		}
		return list2.ToArray();
	}

	internal static IEdmTypeReference LookupTypeOfTerm(string qualifiedTermName, IEdmModel model)
	{
		IEdmTypeReference result = null;
		IEdmTerm val = ExtensionMethods.FindTerm(model, qualifiedTermName);
		if (val != null)
		{
			result = val.Type;
		}
		return result;
	}

	internal static IEdmTypeReference GetNullablePayloadTypeReference(IEdmType payloadType)
	{
		return payloadType?.ToTypeReference(nullable: true);
	}
}
