using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Web.Http;
using System.Web.OData.Properties;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Deserialization;

public class ODataResourceDeserializer : ODataEdmTypeDeserializer
{
	public ODataResourceDeserializer(ODataDeserializerProvider deserializerProvider)
		: base((ODataPayloadKind)1, deserializerProvider)
	{
	}

	public override object Read(ODataMessageReader messageReader, Type type, ODataDeserializerContext readContext)
	{
		if (messageReader == null)
		{
			throw Error.ArgumentNull("messageReader");
		}
		if (readContext == null)
		{
			throw Error.ArgumentNull("readContext");
		}
		IEdmTypeReference edmType = readContext.GetEdmType(type);
		if (!EdmTypeSemantics.IsStructured(edmType))
		{
			throw Error.Argument("type", SRResources.ArgumentMustBeOfType, "Structured");
		}
		IEdmStructuredTypeReference val = EdmTypeSemantics.AsStructured(edmType);
		IEdmNavigationSource val2 = null;
		if (EdmTypeSemantics.IsEntity((IEdmTypeReference)(object)val))
		{
			if (readContext.Path == null)
			{
				throw Error.Argument("readContext", SRResources.ODataPathMissing);
			}
			val2 = readContext.Path.NavigationSource;
			if (val2 == null)
			{
				throw new SerializationException(SRResources.NavigationSourceMissingDuringDeserialization);
			}
		}
		ODataReader reader = messageReader.CreateODataResourceReader(val2, ExtensionMethods.StructuredDefinition(val));
		ODataResourceWrapper item = reader.ReadResourceOrResourceSet() as ODataResourceWrapper;
		return ReadInline(item, (IEdmTypeReference)(object)val, readContext);
	}

	public sealed override object ReadInline(object item, IEdmTypeReference edmType, ODataDeserializerContext readContext)
	{
		if (EdmTypeSemantics.IsComplex(edmType) && item == null)
		{
			return null;
		}
		if (item == null)
		{
			throw Error.ArgumentNull("item");
		}
		if (edmType == null)
		{
			throw Error.ArgumentNull("edmType");
		}
		if (!EdmTypeSemantics.IsStructured(edmType))
		{
			throw Error.Argument("edmType", SRResources.ArgumentMustBeOfType, "Entity or Complex");
		}
		if (!(item is ODataResourceWrapper resourceWrapper))
		{
			throw Error.Argument("item", SRResources.ArgumentMustBeOfType, typeof(ODataResource).Name);
		}
		RuntimeHelpers.EnsureSufficientExecutionStack();
		return ReadResource(resourceWrapper, EdmTypeSemantics.AsStructured(edmType), readContext);
	}

	public virtual object ReadResource(ODataResourceWrapper resourceWrapper, IEdmStructuredTypeReference structuredType, ODataDeserializerContext readContext)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		if (resourceWrapper == null)
		{
			throw Error.ArgumentNull("resourceWrapper");
		}
		if (readContext == null)
		{
			throw Error.ArgumentNull("readContext");
		}
		if (!string.IsNullOrEmpty(resourceWrapper.Resource.TypeName) && ExtensionMethods.FullName((IEdmTypeReference)(object)structuredType) != resourceWrapper.Resource.TypeName)
		{
			IEdmModel model = readContext.Model;
			if (model == null)
			{
				throw Error.Argument("readContext", SRResources.ModelMissingFromReadContext);
			}
			IEdmSchemaType obj = ExtensionMethods.FindType(model, resourceWrapper.Resource.TypeName);
			IEdmStructuredType val = (IEdmStructuredType)(object)((obj is IEdmStructuredType) ? obj : null);
			if (val == null)
			{
				throw new ODataException(Error.Format(SRResources.ResourceTypeNotInModel, resourceWrapper.Resource.TypeName));
			}
			if (val.IsAbstract)
			{
				string text = Error.Format(SRResources.CannotInstantiateAbstractResourceType, resourceWrapper.Resource.TypeName);
				throw new ODataException(text);
			}
			IEdmEntityType val2 = (IEdmEntityType)(object)((val is IEdmEntityType) ? val : null);
			IEdmTypeReference edmType = (IEdmTypeReference)((val2 == null) ? ((object)new EdmComplexTypeReference((IEdmComplexType)(object)((val is IEdmComplexType) ? val : null), false)) : ((object)new EdmEntityTypeReference(val2, false)));
			ODataEdmTypeDeserializer edmTypeDeserializer = base.DeserializerProvider.GetEdmTypeDeserializer(edmType);
			if (edmTypeDeserializer == null)
			{
				throw new SerializationException(Error.Format(SRResources.TypeCannotBeDeserialized, ExtensionMethods.FullName((IEdmSchemaElement)(object)val2), typeof(ODataMediaTypeFormatter).Name));
			}
			object obj2 = edmTypeDeserializer.ReadInline(resourceWrapper, edmType, readContext);
			if (obj2 is EdmStructuredObject edmStructuredObject)
			{
				edmStructuredObject.ExpectedEdmType = ExtensionMethods.StructuredDefinition(structuredType);
			}
			return obj2;
		}
		object obj3 = CreateResourceInstance(structuredType, readContext);
		ApplyResourceProperties(obj3, resourceWrapper, structuredType, readContext);
		return obj3;
	}

	public virtual object CreateResourceInstance(IEdmStructuredTypeReference structuredType, ODataDeserializerContext readContext)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (readContext == null)
		{
			throw Error.ArgumentNull("readContext");
		}
		if (structuredType == null)
		{
			throw Error.ArgumentNull("structuredType");
		}
		IEdmModel model = readContext.Model;
		if (model == null)
		{
			throw Error.Argument("readContext", SRResources.ModelMissingFromReadContext);
		}
		if (readContext.IsUntyped)
		{
			if (EdmTypeSemantics.IsEntity((IEdmTypeReference)(object)structuredType))
			{
				return new EdmEntityObject(EdmTypeSemantics.AsEntity((IEdmTypeReference)(object)structuredType));
			}
			return new EdmComplexObject(EdmTypeSemantics.AsComplex((IEdmTypeReference)(object)structuredType));
		}
		Type clrType = EdmLibHelpers.GetClrType((IEdmTypeReference)(object)structuredType, model);
		if (clrType == null)
		{
			throw new ODataException(Error.Format(SRResources.MappingDoesNotContainResourceType, ExtensionMethods.FullName((IEdmTypeReference)(object)structuredType)));
		}
		if (readContext.IsDeltaOfT)
		{
			IEnumerable<string> enumerable = from edmProperty in ExtensionMethods.StructuralProperties(structuredType)
				select EdmLibHelpers.GetClrPropertyName((IEdmProperty)(object)edmProperty, model);
			if (ExtensionMethods.IsOpen(structuredType))
			{
				PropertyInfo dynamicPropertyDictionary = EdmLibHelpers.GetDynamicPropertyDictionary(ExtensionMethods.StructuredDefinition(structuredType), model);
				return Activator.CreateInstance(readContext.ResourceType, clrType, enumerable, dynamicPropertyDictionary);
			}
			return Activator.CreateInstance(readContext.ResourceType, clrType, enumerable);
		}
		return Activator.CreateInstance(clrType);
	}

	public virtual void ApplyNestedProperties(object resource, ODataResourceWrapper resourceWrapper, IEdmStructuredTypeReference structuredType, ODataDeserializerContext readContext)
	{
		if (resourceWrapper == null)
		{
			throw Error.ArgumentNull("resourceWrapper");
		}
		foreach (ODataNestedResourceInfoWrapper nestedResourceInfo in resourceWrapper.NestedResourceInfos)
		{
			ApplyNestedProperty(resource, nestedResourceInfo, structuredType, readContext);
		}
	}

	public virtual void ApplyNestedProperty(object resource, ODataNestedResourceInfoWrapper resourceInfoWrapper, IEdmStructuredTypeReference structuredType, ODataDeserializerContext readContext)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (resource == null)
		{
			throw Error.ArgumentNull("resource");
		}
		if (resourceInfoWrapper == null)
		{
			throw Error.ArgumentNull("resourceInfoWrapper");
		}
		IEdmProperty val = ExtensionMethods.FindProperty(structuredType, resourceInfoWrapper.NestedResourceInfo.Name);
		if (val == null && !ExtensionMethods.IsOpen(structuredType))
		{
			throw new ODataException(Error.Format(SRResources.NestedPropertyNotfound, resourceInfoWrapper.NestedResourceInfo.Name, ExtensionMethods.FullName((IEdmTypeReference)(object)structuredType)));
		}
		foreach (ODataItemBase nestedItem in resourceInfoWrapper.NestedItems)
		{
			ODataEntityReferenceLinkBase oDataEntityReferenceLinkBase = nestedItem as ODataEntityReferenceLinkBase;
			if (oDataEntityReferenceLinkBase != null)
			{
				continue;
			}
			if (nestedItem is ODataResourceSetWrapper resourceSetWrapper)
			{
				if (val == null)
				{
					ApplyDynamicResourceSetInNestedProperty(resourceInfoWrapper.NestedResourceInfo.Name, resource, structuredType, resourceSetWrapper, readContext);
				}
				else
				{
					ApplyResourceSetInNestedProperty(val, resource, resourceSetWrapper, readContext);
				}
				continue;
			}
			ODataResourceWrapper oDataResourceWrapper = (ODataResourceWrapper)nestedItem;
			if (oDataResourceWrapper != null)
			{
				if (val == null)
				{
					ApplyDynamicResourceInNestedProperty(resourceInfoWrapper.NestedResourceInfo.Name, resource, structuredType, oDataResourceWrapper, readContext);
				}
				else
				{
					ApplyResourceInNestedProperty(val, resource, oDataResourceWrapper, readContext);
				}
			}
		}
	}

	public virtual void ApplyStructuralProperties(object resource, ODataResourceWrapper resourceWrapper, IEdmStructuredTypeReference structuredType, ODataDeserializerContext readContext)
	{
		if (resourceWrapper == null)
		{
			throw Error.ArgumentNull("resourceWrapper");
		}
		foreach (ODataProperty property in resourceWrapper.Resource.Properties)
		{
			ApplyStructuralProperty(resource, property, structuredType, readContext);
		}
	}

	public virtual void ApplyStructuralProperty(object resource, ODataProperty structuralProperty, IEdmStructuredTypeReference structuredType, ODataDeserializerContext readContext)
	{
		if (resource == null)
		{
			throw Error.ArgumentNull("resource");
		}
		if (structuralProperty == null)
		{
			throw Error.ArgumentNull("structuralProperty");
		}
		DeserializationHelpers.ApplyProperty(structuralProperty, structuredType, resource, base.DeserializerProvider, readContext);
	}

	private void ApplyResourceProperties(object resource, ODataResourceWrapper resourceWrapper, IEdmStructuredTypeReference structuredType, ODataDeserializerContext readContext)
	{
		ApplyStructuralProperties(resource, resourceWrapper, structuredType, readContext);
		ApplyNestedProperties(resource, resourceWrapper, structuredType, readContext);
	}

	private void ApplyResourceInNestedProperty(IEdmProperty nestedProperty, object resource, ODataResourceWrapper resourceWrapper, ODataDeserializerContext readContext)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (readContext.IsDeltaOfT)
		{
			IEdmNavigationProperty val = (IEdmNavigationProperty)(object)((nestedProperty is IEdmNavigationProperty) ? nestedProperty : null);
			if (val != null)
			{
				string text = Error.Format(SRResources.CannotPatchNavigationProperties, ((IEdmNamedElement)val).Name, ExtensionMethods.FullName((IEdmSchemaElement)(object)ExtensionMethods.DeclaringEntityType(val)));
				throw new ODataException(text);
			}
		}
		object value = ReadNestedResourceInline(resourceWrapper, nestedProperty.Type, readContext);
		string clrPropertyName = EdmLibHelpers.GetClrPropertyName(nestedProperty, readContext.Model);
		DeserializationHelpers.SetProperty(resource, clrPropertyName, value);
	}

	private void ApplyDynamicResourceInNestedProperty(string propertyName, object resource, IEdmStructuredTypeReference resourceStructuredType, ODataResourceWrapper resourceWrapper, ODataDeserializerContext readContext)
	{
		IEdmSchemaType edmType = readContext.Model.FindDeclaredType(resourceWrapper.Resource.TypeName);
		IEdmTypeReference edmType2 = ((IEdmType)(object)edmType).ToEdmTypeReference(isNullable: true);
		object value = ReadNestedResourceInline(resourceWrapper, edmType2, readContext);
		DeserializationHelpers.SetDynamicProperty(resource, propertyName, value, ExtensionMethods.StructuredDefinition(resourceStructuredType), readContext.Model);
	}

	private object ReadNestedResourceInline(ODataResourceWrapper resourceWrapper, IEdmTypeReference edmType, ODataDeserializerContext readContext)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		ODataEdmTypeDeserializer edmTypeDeserializer = base.DeserializerProvider.GetEdmTypeDeserializer(edmType);
		if (edmTypeDeserializer == null)
		{
			throw new SerializationException(Error.Format(SRResources.TypeCannotBeDeserialized, ExtensionMethods.FullName(edmType), typeof(ODataMediaTypeFormatter)));
		}
		IEdmStructuredTypeReference val = EdmTypeSemantics.AsStructured(edmType);
		ODataDeserializerContext oDataDeserializerContext = new ODataDeserializerContext();
		oDataDeserializerContext.Path = readContext.Path;
		oDataDeserializerContext.Model = readContext.Model;
		ODataDeserializerContext oDataDeserializerContext2 = oDataDeserializerContext;
		if (readContext.IsUntyped)
		{
			if (EdmTypeSemantics.IsEntity((IEdmTypeReference)(object)val))
			{
				oDataDeserializerContext2.ResourceType = typeof(EdmEntityObject);
			}
			else
			{
				oDataDeserializerContext2.ResourceType = typeof(EdmComplexObject);
			}
		}
		else
		{
			Type clrType = EdmLibHelpers.GetClrType((IEdmTypeReference)(object)val, readContext.Model);
			if (clrType == null)
			{
				throw new ODataException(Error.Format(SRResources.MappingDoesNotContainResourceType, ExtensionMethods.FullName((IEdmTypeReference)(object)val)));
			}
			oDataDeserializerContext2.ResourceType = clrType;
		}
		return edmTypeDeserializer.ReadInline(resourceWrapper, edmType, oDataDeserializerContext2);
	}

	private void ApplyResourceSetInNestedProperty(IEdmProperty nestedProperty, object resource, ODataResourceSetWrapper resourceSetWrapper, ODataDeserializerContext readContext)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (readContext.IsDeltaOfT)
		{
			IEdmNavigationProperty val = (IEdmNavigationProperty)(object)((nestedProperty is IEdmNavigationProperty) ? nestedProperty : null);
			if (val != null)
			{
				string text = Error.Format(SRResources.CannotPatchNavigationProperties, ((IEdmNamedElement)val).Name, ExtensionMethods.FullName((IEdmSchemaElement)(object)ExtensionMethods.DeclaringEntityType(val)));
				throw new ODataException(text);
			}
		}
		object value = ReadNestedResourceSetInline(resourceSetWrapper, nestedProperty.Type, readContext);
		string clrPropertyName = EdmLibHelpers.GetClrPropertyName(nestedProperty, readContext.Model);
		DeserializationHelpers.SetCollectionProperty(resource, nestedProperty, value, clrPropertyName);
	}

	private void ApplyDynamicResourceSetInNestedProperty(string propertyName, object resource, IEdmStructuredTypeReference structuredType, ODataResourceSetWrapper resourceSetWrapper, ODataDeserializerContext readContext)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(resourceSetWrapper.ResourceSet.TypeName))
		{
			string text = Error.Format(SRResources.DynamicResourceSetTypeNameIsRequired, propertyName);
			throw new ODataException(text);
		}
		string collectionElementTypeName = DeserializationHelpers.GetCollectionElementTypeName(resourceSetWrapper.ResourceSet.TypeName, isNested: false);
		IEdmSchemaType edmType = readContext.Model.FindDeclaredType(collectionElementTypeName);
		IEdmTypeReference val = ((IEdmType)(object)edmType).ToEdmTypeReference(isNullable: true);
		EdmCollectionTypeReference val2 = new EdmCollectionTypeReference((IEdmCollectionType)new EdmCollectionType(val));
		ODataEdmTypeDeserializer edmTypeDeserializer = base.DeserializerProvider.GetEdmTypeDeserializer((IEdmTypeReference)(object)val2);
		if (edmTypeDeserializer == null)
		{
			throw new SerializationException(Error.Format(SRResources.TypeCannotBeDeserialized, ExtensionMethods.FullName((IEdmTypeReference)(object)val2), typeof(ODataMediaTypeFormatter)));
		}
		IEnumerable enumerable = ReadNestedResourceSetInline(resourceSetWrapper, (IEdmTypeReference)(object)val2, readContext) as IEnumerable;
		object propertyValue = enumerable;
		if (enumerable != null && readContext.IsUntyped)
		{
			propertyValue = enumerable.ConvertToEdmObject((IEdmCollectionTypeReference)(object)val2);
		}
		DeserializationHelpers.SetDynamicProperty(resource, structuredType, (EdmTypeKind)4, propertyName, propertyValue, (IEdmTypeReference)(object)val2, readContext.Model);
	}

	private object ReadNestedResourceSetInline(ODataResourceSetWrapper resourceSetWrapper, IEdmTypeReference edmType, ODataDeserializerContext readContext)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		ODataEdmTypeDeserializer edmTypeDeserializer = base.DeserializerProvider.GetEdmTypeDeserializer(edmType);
		if (edmTypeDeserializer == null)
		{
			throw new SerializationException(Error.Format(SRResources.TypeCannotBeDeserialized, ExtensionMethods.FullName(edmType), typeof(ODataMediaTypeFormatter)));
		}
		IEdmStructuredTypeReference val = EdmTypeSemantics.AsStructured(ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(edmType)));
		ODataDeserializerContext oDataDeserializerContext = new ODataDeserializerContext();
		oDataDeserializerContext.Path = readContext.Path;
		oDataDeserializerContext.Model = readContext.Model;
		ODataDeserializerContext oDataDeserializerContext2 = oDataDeserializerContext;
		if (readContext.IsUntyped)
		{
			if (EdmTypeSemantics.IsEntity((IEdmTypeReference)(object)val))
			{
				oDataDeserializerContext2.ResourceType = typeof(EdmEntityObjectCollection);
			}
			else
			{
				oDataDeserializerContext2.ResourceType = typeof(EdmComplexObjectCollection);
			}
		}
		else
		{
			Type clrType = EdmLibHelpers.GetClrType((IEdmTypeReference)(object)val, readContext.Model);
			if (clrType == null)
			{
				throw new ODataException(Error.Format(SRResources.MappingDoesNotContainResourceType, ExtensionMethods.FullName((IEdmTypeReference)(object)val)));
			}
			oDataDeserializerContext2.ResourceType = typeof(List<>).MakeGenericType(clrType);
		}
		return edmTypeDeserializer.ReadInline(resourceSetWrapper, edmType, oDataDeserializerContext2);
	}
}
