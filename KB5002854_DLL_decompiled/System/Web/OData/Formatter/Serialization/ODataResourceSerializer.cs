using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Runtime.Serialization;
using System.Web.Http;
using System.Web.OData.Builder;
using System.Web.OData.Extensions;
using System.Web.OData.Properties;
using System.Web.OData.Query.Expressions;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Formatter.Serialization;

public class ODataResourceSerializer : ODataEdmTypeSerializer
{
	private const string Resource = "Resource";

	public ODataResourceSerializer(ODataSerializerProvider serializerProvider)
		: base((ODataPayloadKind)1, serializerProvider)
	{
	}

	public override void WriteObject(object graph, Type type, ODataMessageWriter messageWriter, ODataSerializerContext writeContext)
	{
		if (messageWriter == null)
		{
			throw Error.ArgumentNull("messageWriter");
		}
		if (writeContext == null)
		{
			throw Error.ArgumentNull("writeContext");
		}
		IEdmTypeReference edmType = writeContext.GetEdmType(graph, type);
		IEdmNavigationSource navigationSource = writeContext.NavigationSource;
		ODataWriter writer = messageWriter.CreateODataResourceWriter(navigationSource, ExtensionMethods.ToStructuredType(edmType));
		WriteObjectInline(graph, edmType, writer, writeContext);
	}

	public override void WriteObjectInline(object graph, IEdmTypeReference expectedType, ODataWriter writer, ODataSerializerContext writeContext)
	{
		if (writer == null)
		{
			throw Error.ArgumentNull("writer");
		}
		if (writeContext == null)
		{
			throw Error.ArgumentNull("writeContext");
		}
		if (graph == null || graph is NullEdmComplexObject)
		{
			throw new SerializationException(Error.Format(SRResources.CannotSerializerNull, "Resource"));
		}
		WriteResource(graph, writer, writeContext, expectedType);
	}

	public virtual void WriteDeltaObjectInline(object graph, IEdmTypeReference expectedType, ODataDeltaWriter writer, ODataSerializerContext writeContext)
	{
		if (writer == null)
		{
			throw Error.ArgumentNull("writer");
		}
		if (writeContext == null)
		{
			throw Error.ArgumentNull("writeContext");
		}
		if (graph == null)
		{
			throw new SerializationException(Error.Format(SRResources.CannotSerializerNull, "Resource"));
		}
		WriteDeltaResource(graph, writer, writeContext);
	}

	private void WriteDeltaResource(object graph, ODataDeltaWriter writer, ODataSerializerContext writeContext)
	{
		IEdmStructuredTypeReference resourceType = GetResourceType(graph, writeContext);
		ResourceContext resourceContext = new ResourceContext(writeContext, resourceType, graph);
		SelectExpandNode selectExpandNode = CreateSelectExpandNode(resourceContext);
		if (selectExpandNode != null)
		{
			ODataResource val = CreateResource(selectExpandNode, resourceContext);
			if (val != null)
			{
				writer.WriteStart(val);
				writer.WriteEnd();
			}
		}
	}

	private static IEnumerable<ODataProperty> CreateODataPropertiesFromDynamicType(EdmEntityType entityType, object graph, Dictionary<IEdmProperty, object> dynamicTypeProperties = null)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		List<ODataProperty> list = new List<ODataProperty>();
		DynamicTypeWrapper dynamicTypeWrapper = graph as DynamicTypeWrapper;
		PropertyInfo[] properties = graph.GetType().GetProperties();
		foreach (PropertyInfo prop in properties)
		{
			ODataProperty val = null;
			if (!dynamicTypeWrapper.TryGetPropertyValue(prop.Name, out var value))
			{
				continue;
			}
			if (value != null && EdmLibHelpers.IsDynamicTypeWrapper(value.GetType()))
			{
				IEdmProperty val2 = ExtensionMethods.Properties((IEdmStructuredType)(object)entityType).FirstOrDefault((IEdmProperty p) => ((IEdmNamedElement)p).Name.Equals(prop.Name));
				if (val2 != null)
				{
					dynamicTypeProperties.Add(val2, value);
				}
			}
			else
			{
				ODataProperty val3 = new ODataProperty();
				val3.Name = prop.Name;
				val3.Value = value;
				val = val3;
				list.Add(val);
			}
		}
		return list;
	}

	private void WriteDynamicTypeResource(object graph, ODataWriter writer, IEdmTypeReference expectedType, ODataSerializerContext writeContext)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		Dictionary<IEdmProperty, object> dictionary = new Dictionary<IEdmProperty, object>();
		IEdmType definition = expectedType.Definition;
		EdmEntityType val = (EdmEntityType)(object)((definition is EdmEntityType) ? definition : null);
		ODataResource val2 = new ODataResource();
		val2.TypeName = ExtensionMethods.FullName(expectedType);
		val2.Properties = CreateODataPropertiesFromDynamicType(val, graph, dictionary);
		ODataResource val3 = val2;
		val3.IsTransient = true;
		writer.WriteStart(val3);
		foreach (IEdmProperty property in dictionary.Keys)
		{
			ResourceContext resourceContext = new ResourceContext(writeContext, (IEdmStructuredTypeReference)(object)EdmTypeSemantics.AsEntity(expectedType), graph);
			IEnumerable<IEdmNavigationProperty> source = ExtensionMethods.NavigationProperties((IEdmStructuredType)(object)val);
			Func<IEdmNavigationProperty, bool> predicate = (IEdmNavigationProperty p) => ((object)((IEdmProperty)p).Type).Equals((object)property.Type);
			if (source.Any(predicate))
			{
				IEdmNavigationProperty navigationProperty = ExtensionMethods.NavigationProperties((IEdmStructuredType)(object)val).FirstOrDefault((IEdmNavigationProperty p) => ((object)((IEdmProperty)p).Type).Equals((object)property.Type));
				ODataNestedResourceInfo val4 = CreateNavigationLink(navigationProperty, resourceContext);
				if (val4 != null)
				{
					writer.WriteStart(val4);
					WriteDynamicTypeResource(dictionary[property], writer, property.Type, writeContext);
					writer.WriteEnd();
				}
			}
			else
			{
				ODataNestedResourceInfo val5 = new ODataNestedResourceInfo();
				val5.IsCollection = EdmTypeSemantics.IsCollection(property.Type);
				val5.Name = ((IEdmNamedElement)property).Name;
				ODataNestedResourceInfo val6 = val5;
				writer.WriteStart(val6);
				WriteComplexAndExpandedNavigationProperty(property, null, resourceContext, writer);
				writer.WriteEnd();
			}
		}
		writer.WriteEnd();
	}

	private void WriteResource(object graph, ODataWriter writer, ODataSerializerContext writeContext, IEdmTypeReference expectedType)
	{
		if (EdmLibHelpers.IsDynamicTypeWrapper(graph.GetType()))
		{
			WriteDynamicTypeResource(graph, writer, expectedType, writeContext);
			return;
		}
		IEdmStructuredTypeReference resourceType = GetResourceType(graph, writeContext);
		ResourceContext resourceContext = new ResourceContext(writeContext, resourceType, graph);
		SelectExpandNode selectExpandNode = CreateSelectExpandNode(resourceContext);
		if (selectExpandNode != null)
		{
			ODataResource val = CreateResource(selectExpandNode, resourceContext);
			if (val != null)
			{
				writer.WriteStart(val);
				WriteComplexProperties(selectExpandNode.SelectedComplexProperties, resourceContext, writer);
				WriteDynamicComplexProperties(resourceContext, writer);
				WriteNavigationLinks(selectExpandNode.SelectedNavigationProperties, resourceContext, writer);
				WriteExpandedNavigationProperties(selectExpandNode.ExpandedNavigationProperties, resourceContext, writer);
				writer.WriteEnd();
			}
		}
	}

	public virtual SelectExpandNode CreateSelectExpandNode(ResourceContext resourceContext)
	{
		if (resourceContext == null)
		{
			throw Error.ArgumentNull("resourceContext");
		}
		ODataSerializerContext serializerContext = resourceContext.SerializerContext;
		IEdmStructuredType structuredType = resourceContext.StructuredType;
		Tuple<SelectExpandClause, IEdmStructuredType> key = Tuple.Create<SelectExpandClause, IEdmStructuredType>(serializerContext.SelectExpandClause, structuredType);
		if (!serializerContext.Items.TryGetValue(key, out var value))
		{
			value = new SelectExpandNode(structuredType, serializerContext);
			serializerContext.Items[key] = value;
		}
		return value as SelectExpandNode;
	}

	public virtual ODataResource CreateResource(SelectExpandNode selectExpandNode, ResourceContext resourceContext)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Invalid comparison between Unknown and I4
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Invalid comparison between Unknown and I4
		if (selectExpandNode == null)
		{
			throw Error.ArgumentNull("selectExpandNode");
		}
		if (resourceContext == null)
		{
			throw Error.ArgumentNull("resourceContext");
		}
		string typeName = ExtensionMethods.FullTypeName((IEdmType)(object)resourceContext.StructuredType);
		ODataResource val = new ODataResource();
		val.TypeName = typeName;
		val.Properties = CreateStructuralPropertyBag(selectExpandNode.SelectedStructuralProperties, resourceContext);
		ODataResource val2 = val;
		AppendDynamicProperties(val2, selectExpandNode, resourceContext);
		IEnumerable<ODataAction> enumerable = CreateODataActions(selectExpandNode.SelectedActions, resourceContext);
		foreach (ODataAction item in enumerable)
		{
			val2.AddAction(item);
		}
		IEnumerable<ODataFunction> enumerable2 = CreateODataFunctions(selectExpandNode.SelectedFunctions, resourceContext);
		foreach (ODataFunction item2 in enumerable2)
		{
			val2.AddFunction(item2);
		}
		IEdmStructuredType oDataPathType = GetODataPathType(resourceContext.SerializerContext);
		if ((int)((IEdmType)resourceContext.StructuredType).TypeKind == 3)
		{
			AddTypeNameAnnotationAsNeededForComplex(val2, resourceContext.SerializerContext.MetadataLevel);
		}
		else
		{
			AddTypeNameAnnotationAsNeeded(val2, oDataPathType, resourceContext.SerializerContext.MetadataLevel);
		}
		if ((int)((IEdmType)resourceContext.StructuredType).TypeKind == 2 && resourceContext.NavigationSource != null)
		{
			if (!(resourceContext.NavigationSource is IEdmContainedEntitySet))
			{
				IEdmModel model = resourceContext.SerializerContext.Model;
				NavigationSourceLinkBuilderAnnotation navigationSourceLinkBuilder = model.GetNavigationSourceLinkBuilder(resourceContext.NavigationSource);
				EntitySelfLinks entitySelfLinks = navigationSourceLinkBuilder.BuildEntitySelfLinks(resourceContext, resourceContext.SerializerContext.MetadataLevel);
				if (entitySelfLinks.IdLink != null)
				{
					val2.Id = entitySelfLinks.IdLink;
				}
				if (entitySelfLinks.ReadLink != null)
				{
					val2.ReadLink = entitySelfLinks.ReadLink;
				}
				if (entitySelfLinks.EditLink != null)
				{
					val2.EditLink = entitySelfLinks.EditLink;
				}
			}
			string text = CreateETag(resourceContext);
			if (text != null)
			{
				val2.ETag = text;
			}
		}
		return val2;
	}

	public virtual void AppendDynamicProperties(ODataResource resource, SelectExpandNode selectExpandNode, ResourceContext resourceContext)
	{
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		if (!resourceContext.StructuredType.IsOpen || (!selectExpandNode.SelectAllDynamicProperties && !selectExpandNode.SelectedDynamicProperties.Any()))
		{
			return;
		}
		bool flag = false;
		if (resourceContext.Request != null)
		{
			HttpConfiguration configuration = HttpRequestMessageExtensions.GetConfiguration(resourceContext.Request);
			if (configuration != null)
			{
				flag = configuration.HasEnabledNullDynamicProperty();
			}
		}
		IEdmStructuredType structuredType = resourceContext.StructuredType;
		IEdmStructuredObject edmObject = resourceContext.EdmObject;
		object value;
		if (!(edmObject is IDelta))
		{
			PropertyInfo dynamicPropertyDictionary = EdmLibHelpers.GetDynamicPropertyDictionary(structuredType, resourceContext.EdmModel);
			if (dynamicPropertyDictionary == null || edmObject == null || !edmObject.TryGetPropertyValue(dynamicPropertyDictionary.Name, out value) || value == null)
			{
				return;
			}
		}
		else
		{
			value = ((EdmStructuredObject)edmObject).TryGetDynamicProperties();
		}
		IDictionary<string, object> source = (IDictionary<string, object>)value;
		HashSet<string> hashSet = new HashSet<string>(resource.Properties.Select((ODataProperty p) => p.Name));
		List<ODataProperty> list = new List<ODataProperty>();
		IEnumerable<KeyValuePair<string, object>> enumerable = source.Where((KeyValuePair<string, object> x) => !selectExpandNode.SelectedDynamicProperties.Any() || selectExpandNode.SelectedDynamicProperties.Contains(x.Key));
		foreach (KeyValuePair<string, object> item in enumerable)
		{
			if (string.IsNullOrEmpty(item.Key))
			{
				continue;
			}
			if (item.Value == null)
			{
				if (flag)
				{
					ODataProperty val = new ODataProperty();
					val.Name = item.Key;
					val.Value = (object)new ODataNullValue();
					list.Add(val);
				}
				continue;
			}
			if (hashSet.Contains(item.Key))
			{
				throw Error.InvalidOperation(SRResources.DynamicPropertyNameAlreadyUsedAsDeclaredPropertyName, item.Key, ExtensionMethods.FullTypeName((IEdmType)(object)structuredType));
			}
			IEdmTypeReference edmType = resourceContext.SerializerContext.GetEdmType(item.Value, item.Value.GetType());
			if (edmType == null)
			{
				throw Error.NotSupported(SRResources.TypeOfDynamicPropertyNotSupported, item.Value.GetType().FullName, item.Key);
			}
			if (EdmTypeSemantics.IsStructured(edmType) || (EdmTypeSemantics.IsCollection(edmType) && EdmTypeSemantics.IsStructured(ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(edmType)))))
			{
				if (resourceContext.DynamicComplexProperties == null)
				{
					resourceContext.DynamicComplexProperties = new ConcurrentDictionary<string, object>();
				}
				resourceContext.DynamicComplexProperties.Add(item);
				continue;
			}
			ODataEdmTypeSerializer edmTypeSerializer = base.SerializerProvider.GetEdmTypeSerializer(edmType);
			if (edmTypeSerializer == null)
			{
				throw Error.NotSupported(SRResources.DynamicPropertyCannotBeSerialized, item.Key, ExtensionMethods.FullName(edmType));
			}
			list.Add(edmTypeSerializer.CreateProperty(item.Value, edmType, item.Key, resourceContext.SerializerContext));
		}
		if (list.Any())
		{
			resource.Properties = resource.Properties.Concat(list);
		}
	}

	public virtual string CreateETag(ResourceContext resourceContext)
	{
		if (resourceContext.Request != null)
		{
			HttpConfiguration configuration = HttpRequestMessageExtensions.GetConfiguration(resourceContext.Request);
			if (configuration == null)
			{
				throw Error.InvalidOperation(SRResources.RequestMustContainConfiguration);
			}
			IEdmModel edmModel = resourceContext.EdmModel;
			IEdmNavigationSource navigationSource = resourceContext.NavigationSource;
			IEdmEntitySet val = (IEdmEntitySet)(object)((navigationSource is IEdmEntitySet) ? navigationSource : null);
			IEnumerable<IEdmStructuralProperty> enumerable = ((edmModel == null || val == null) ? Enumerable.Empty<IEdmStructuralProperty>() : (from c in edmModel.GetConcurrencyProperties(val)
				orderby ((IEdmNamedElement)c).Name
				select c));
			IDictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (IEdmStructuralProperty item in enumerable)
			{
				dictionary.Add(((IEdmNamedElement)item).Name, resourceContext.GetPropertyValue(((IEdmNamedElement)item).Name));
			}
			EntityTagHeaderValue entityTagHeaderValue = configuration.GetETagHandler().CreateETag(dictionary);
			if (entityTagHeaderValue != null)
			{
				return entityTagHeaderValue.ToString();
			}
		}
		return null;
	}

	private void WriteNavigationLinks(IEnumerable<IEdmNavigationProperty> navigationProperties, ResourceContext resourceContext, ODataWriter writer)
	{
		IEnumerable<ODataNestedResourceInfo> enumerable = CreateNavigationLinks(navigationProperties, resourceContext);
		foreach (ODataNestedResourceInfo item in enumerable)
		{
			writer.WriteStart(item);
			writer.WriteEnd();
		}
	}

	private void WriteComplexProperties(IEnumerable<IEdmStructuralProperty> complexProperties, ResourceContext resourceContext, ODataWriter writer)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		foreach (IEdmStructuralProperty complexProperty in complexProperties)
		{
			ODataNestedResourceInfo val = new ODataNestedResourceInfo();
			val.IsCollection = EdmTypeSemantics.IsCollection(((IEdmProperty)complexProperty).Type);
			val.Name = ((IEdmNamedElement)complexProperty).Name;
			ODataNestedResourceInfo val2 = val;
			writer.WriteStart(val2);
			WriteComplexAndExpandedNavigationProperty((IEdmProperty)(object)complexProperty, null, resourceContext, writer);
			writer.WriteEnd();
		}
	}

	private void WriteDynamicComplexProperties(ResourceContext resourceContext, ODataWriter writer)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		if (resourceContext.DynamicComplexProperties == null)
		{
			return;
		}
		foreach (KeyValuePair<string, object> dynamicComplexProperty in resourceContext.DynamicComplexProperties)
		{
			if (!string.IsNullOrEmpty(dynamicComplexProperty.Key) && dynamicComplexProperty.Value != null)
			{
				IEdmTypeReference edmType = resourceContext.SerializerContext.GetEdmType(dynamicComplexProperty.Value, dynamicComplexProperty.Value.GetType());
				if (EdmTypeSemantics.IsStructured(edmType) || (EdmTypeSemantics.IsCollection(edmType) && EdmTypeSemantics.IsStructured(ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(edmType)))))
				{
					ODataNestedResourceInfo val = new ODataNestedResourceInfo();
					val.IsCollection = EdmTypeSemantics.IsCollection(edmType);
					val.Name = dynamicComplexProperty.Key;
					ODataNestedResourceInfo val2 = val;
					writer.WriteStart(val2);
					WriteDynamicComplexProperty(dynamicComplexProperty.Value, edmType, resourceContext, writer);
					writer.WriteEnd();
				}
			}
		}
	}

	private void WriteDynamicComplexProperty(object propertyValue, IEdmTypeReference edmType, ResourceContext resourceContext, ODataWriter writer)
	{
		ODataSerializerContext writeContext = new ODataSerializerContext(resourceContext, null, null);
		ODataEdmTypeSerializer edmTypeSerializer = base.SerializerProvider.GetEdmTypeSerializer(edmType);
		if (edmTypeSerializer == null)
		{
			throw new SerializationException(Error.Format(SRResources.TypeCannotBeSerialized, ToTraceStringExtensionMethods.ToTraceString(edmType), typeof(ODataResourceSerializer).Name));
		}
		edmTypeSerializer.WriteObjectInline(propertyValue, edmType, writer, writeContext);
	}

	private void WriteExpandedNavigationProperties(IDictionary<IEdmNavigationProperty, SelectExpandClause> navigationPropertiesToExpand, ResourceContext resourceContext, ODataWriter writer)
	{
		foreach (KeyValuePair<IEdmNavigationProperty, SelectExpandClause> item in navigationPropertiesToExpand)
		{
			IEdmNavigationProperty key = item.Key;
			ODataNestedResourceInfo val = CreateNavigationLink(key, resourceContext);
			if (val != null)
			{
				writer.WriteStart(val);
				WriteComplexAndExpandedNavigationProperty((IEdmProperty)(object)item.Key, item.Value, resourceContext, writer);
				writer.WriteEnd();
			}
		}
	}

	private void WriteComplexAndExpandedNavigationProperty(IEdmProperty edmProperty, SelectExpandClause selectExpandClause, ResourceContext resourceContext, ODataWriter writer)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		object propertyValue = resourceContext.GetPropertyValue(((IEdmNamedElement)edmProperty).Name);
		if (propertyValue == null || propertyValue is NullEdmComplexObject)
		{
			if (EdmTypeSemantics.IsCollection(edmProperty.Type))
			{
				ODataResourceSet val = new ODataResourceSet();
				val.TypeName = ExtensionMethods.FullName(edmProperty.Type);
				writer.WriteStart(val);
			}
			else
			{
				writer.WriteStart((ODataResource)null);
			}
			writer.WriteEnd();
			return;
		}
		ODataSerializerContext writeContext = new ODataSerializerContext(resourceContext, selectExpandClause, edmProperty);
		ODataEdmTypeSerializer edmTypeSerializer = base.SerializerProvider.GetEdmTypeSerializer(edmProperty.Type);
		if (edmTypeSerializer == null)
		{
			throw new SerializationException(Error.Format(SRResources.TypeCannotBeSerialized, ToTraceStringExtensionMethods.ToTraceString(edmProperty.Type), typeof(ODataResourceSerializer).Name));
		}
		edmTypeSerializer.WriteObjectInline(propertyValue, edmProperty.Type, writer, writeContext);
	}

	private IEnumerable<ODataNestedResourceInfo> CreateNavigationLinks(IEnumerable<IEdmNavigationProperty> navigationProperties, ResourceContext resourceContext)
	{
		foreach (IEdmNavigationProperty navProperty in navigationProperties)
		{
			ODataNestedResourceInfo navigationLink = CreateNavigationLink(navProperty, resourceContext);
			if (navigationLink != null)
			{
				yield return navigationLink;
			}
		}
	}

	public virtual ODataNestedResourceInfo CreateNavigationLink(IEdmNavigationProperty navigationProperty, ResourceContext resourceContext)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		if (navigationProperty == null)
		{
			throw Error.ArgumentNull("navigationProperty");
		}
		if (resourceContext == null)
		{
			throw Error.ArgumentNull("resourceContext");
		}
		ODataSerializerContext serializerContext = resourceContext.SerializerContext;
		ODataNestedResourceInfo val = null;
		if (serializerContext.NavigationSource != null)
		{
			IEdmTypeReference type = ((IEdmProperty)navigationProperty).Type;
			IEdmModel model = serializerContext.Model;
			NavigationSourceLinkBuilderAnnotation navigationSourceLinkBuilder = model.GetNavigationSourceLinkBuilder(serializerContext.NavigationSource);
			Uri uri = navigationSourceLinkBuilder.BuildNavigationLink(resourceContext, navigationProperty, serializerContext.MetadataLevel);
			ODataNestedResourceInfo val2 = new ODataNestedResourceInfo();
			val2.IsCollection = EdmTypeSemantics.IsCollection(type);
			val2.Name = ((IEdmNamedElement)navigationProperty).Name;
			val = val2;
			if (uri != null)
			{
				val.Url = uri;
			}
		}
		return val;
	}

	private IEnumerable<ODataProperty> CreateStructuralPropertyBag(IEnumerable<IEdmStructuralProperty> structuralProperties, ResourceContext resourceContext)
	{
		List<ODataProperty> list = new List<ODataProperty>();
		foreach (IEdmStructuralProperty structuralProperty in structuralProperties)
		{
			ODataProperty val = CreateStructuralProperty(structuralProperty, resourceContext);
			if (val != null)
			{
				list.Add(val);
			}
		}
		return list;
	}

	public virtual ODataProperty CreateStructuralProperty(IEdmStructuralProperty structuralProperty, ResourceContext resourceContext)
	{
		if (structuralProperty == null)
		{
			throw Error.ArgumentNull("structuralProperty");
		}
		if (resourceContext == null)
		{
			throw Error.ArgumentNull("resourceContext");
		}
		ODataSerializerContext serializerContext = resourceContext.SerializerContext;
		ODataEdmTypeSerializer edmTypeSerializer = base.SerializerProvider.GetEdmTypeSerializer(((IEdmProperty)structuralProperty).Type);
		if (edmTypeSerializer == null)
		{
			throw new SerializationException(Error.Format(SRResources.TypeCannotBeSerialized, ExtensionMethods.FullName(((IEdmProperty)structuralProperty).Type), typeof(ODataMediaTypeFormatter).Name));
		}
		object propertyValue = resourceContext.GetPropertyValue(((IEdmNamedElement)structuralProperty).Name);
		IEdmTypeReference val = ((IEdmProperty)structuralProperty).Type;
		if (propertyValue != null && !EdmTypeSemantics.IsPrimitive(val) && !EdmTypeSemantics.IsEnum(val))
		{
			IEdmTypeReference edmType = serializerContext.GetEdmType(propertyValue, propertyValue.GetType());
			if (val != null && val != edmType)
			{
				val = edmType;
			}
		}
		return edmTypeSerializer.CreateProperty(propertyValue, val, ((IEdmNamedElement)structuralProperty).Name, serializerContext);
	}

	private IEnumerable<ODataAction> CreateODataActions(IEnumerable<IEdmAction> actions, ResourceContext resourceContext)
	{
		foreach (IEdmAction action in actions)
		{
			ODataAction oDataAction = CreateODataAction(action, resourceContext);
			if (oDataAction != null)
			{
				yield return oDataAction;
			}
		}
	}

	private IEnumerable<ODataFunction> CreateODataFunctions(IEnumerable<IEdmFunction> functions, ResourceContext resourceContext)
	{
		foreach (IEdmFunction function in functions)
		{
			ODataFunction oDataFunction = CreateODataFunction(function, resourceContext);
			if (oDataFunction != null)
			{
				yield return oDataFunction;
			}
		}
	}

	public virtual ODataAction CreateODataAction(IEdmAction action, ResourceContext resourceContext)
	{
		if (action == null)
		{
			throw Error.ArgumentNull("action");
		}
		if (resourceContext == null)
		{
			throw Error.ArgumentNull("resourceContext");
		}
		IEdmModel edmModel = resourceContext.EdmModel;
		OperationLinkBuilder operationLinkBuilder = edmModel.GetOperationLinkBuilder((IEdmOperation)(object)action);
		if (operationLinkBuilder == null)
		{
			return null;
		}
		ODataOperation obj = CreateODataOperation((IEdmOperation)(object)action, operationLinkBuilder, resourceContext);
		return (ODataAction)(object)((obj is ODataAction) ? obj : null);
	}

	public virtual ODataFunction CreateODataFunction(IEdmFunction function, ResourceContext resourceContext)
	{
		if (function == null)
		{
			throw Error.ArgumentNull("function");
		}
		if (resourceContext == null)
		{
			throw Error.ArgumentNull("resourceContext");
		}
		IEdmModel edmModel = resourceContext.EdmModel;
		OperationLinkBuilder operationLinkBuilder = edmModel.GetOperationLinkBuilder((IEdmOperation)(object)function);
		if (operationLinkBuilder == null)
		{
			return null;
		}
		ODataOperation obj = CreateODataOperation((IEdmOperation)(object)function, operationLinkBuilder, resourceContext);
		return (ODataFunction)(object)((obj is ODataFunction) ? obj : null);
	}

	private static ODataOperation CreateODataOperation(IEdmOperation operation, OperationLinkBuilder builder, ResourceContext resourceContext)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		ODataMetadataLevel metadataLevel = resourceContext.SerializerContext.MetadataLevel;
		IEdmModel edmModel = resourceContext.EdmModel;
		if (ShouldOmitOperation(operation, builder, metadataLevel))
		{
			return null;
		}
		Uri uri = builder.BuildLink(resourceContext);
		if (uri == null)
		{
			return null;
		}
		Uri baseUri = new Uri(resourceContext.Url.CreateODataLink((ODataPathSegment)MetadataSegment.Instance));
		Uri metadata = new Uri(baseUri, "#" + CreateMetadataFragment(operation));
		ODataOperation val = (ODataOperation)((!(operation is IEdmAction)) ? ((object)new ODataFunction()) : ((object)new ODataAction()));
		val.Metadata = metadata;
		if (metadataLevel == ODataMetadataLevel.FullMetadata)
		{
			EmitTitle(edmModel, operation, val);
		}
		if (!builder.FollowsConventions || metadataLevel == ODataMetadataLevel.FullMetadata)
		{
			val.Target = uri;
		}
		return val;
	}

	internal static void EmitTitle(IEdmModel model, IEdmOperation operation, ODataOperation odataOperation)
	{
		OperationTitleAnnotation operationTitleAnnotation = model.GetOperationTitleAnnotation(operation);
		if (operationTitleAnnotation != null)
		{
			odataOperation.Title = operationTitleAnnotation.Title;
		}
		else
		{
			odataOperation.Title = ((IEdmNamedElement)operation).Name;
		}
	}

	internal static string CreateMetadataFragment(IEdmOperation operation)
	{
		string name = ((IEdmNamedElement)operation).Name;
		return ((IEdmSchemaElement)operation).Namespace + "." + name;
	}

	private static IEdmStructuredType GetODataPathType(ODataSerializerContext serializerContext)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		if (serializerContext.EdmProperty != null)
		{
			if (EdmTypeSemantics.IsCollection(serializerContext.EdmProperty.Type))
			{
				return ExtensionMethods.ToStructuredType(ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(serializerContext.EdmProperty.Type)));
			}
			return ExtensionMethods.StructuredDefinition(EdmTypeSemantics.AsStructured(serializerContext.EdmProperty.Type));
		}
		if (serializerContext.ExpandedResource != null)
		{
			return null;
		}
		if (serializerContext.Path != null)
		{
			IEdmType val = serializerContext.Path.EdmType;
			if ((int)val.TypeKind == 4)
			{
				val = ((IEdmCollectionType)((val is IEdmCollectionType) ? val : null)).ElementType.Definition;
			}
			return (IEdmStructuredType)(object)((val is IEdmStructuredType) ? val : null);
		}
		return null;
	}

	internal static void AddTypeNameAnnotationAsNeeded(ODataResource resource, IEdmStructuredType odataPathType, ODataMetadataLevel metadataLevel)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		string text = null;
		if (!ShouldSuppressTypeNameSerialization(resource, odataPathType, metadataLevel))
		{
			text = resource.TypeName;
		}
		((ODataAnnotatable)resource).TypeAnnotation = new ODataTypeAnnotation(text);
	}

	internal static void AddTypeNameAnnotationAsNeededForComplex(ODataResource resource, ODataMetadataLevel metadataLevel)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		if (ShouldAddTypeNameAnnotationForComplex(metadataLevel))
		{
			string text = ((!ShouldSuppressTypeNameSerializationForComplex(metadataLevel)) ? resource.TypeName : null);
			((ODataAnnotatable)resource).TypeAnnotation = new ODataTypeAnnotation(text);
		}
	}

	internal static bool ShouldAddTypeNameAnnotationForComplex(ODataMetadataLevel metadataLevel)
	{
		return metadataLevel switch
		{
			ODataMetadataLevel.MinimalMetadata => false, 
			_ => true, 
		};
	}

	internal static bool ShouldSuppressTypeNameSerializationForComplex(ODataMetadataLevel metadataLevel)
	{
		return metadataLevel switch
		{
			ODataMetadataLevel.NoMetadata => true, 
			_ => false, 
		};
	}

	internal static bool ShouldOmitOperation(IEdmOperation operation, OperationLinkBuilder builder, ODataMetadataLevel metadataLevel)
	{
		switch (metadataLevel)
		{
		case ODataMetadataLevel.MinimalMetadata:
		case ODataMetadataLevel.NoMetadata:
			if (operation.IsBound)
			{
				return builder.FollowsConventions;
			}
			return false;
		default:
			return false;
		}
	}

	internal static bool ShouldSuppressTypeNameSerialization(ODataResource resource, IEdmStructuredType edmType, ODataMetadataLevel metadataLevel)
	{
		switch (metadataLevel)
		{
		case ODataMetadataLevel.NoMetadata:
			return true;
		case ODataMetadataLevel.FullMetadata:
			return false;
		default:
		{
			string b = null;
			if (edmType != null)
			{
				b = ExtensionMethods.FullTypeName((IEdmType)(object)edmType);
			}
			string typeName = resource.TypeName;
			return string.Equals(typeName, b, StringComparison.Ordinal);
		}
		}
	}

	private IEdmStructuredTypeReference GetResourceType(object graph, ODataSerializerContext writeContext)
	{
		IEdmTypeReference edmType = writeContext.GetEdmType(graph, graph.GetType());
		if (!EdmTypeSemantics.IsStructured(edmType))
		{
			throw new SerializationException(Error.Format(SRResources.CannotWriteType, GetType().Name, ExtensionMethods.FullName(edmType)));
		}
		return EdmTypeSemantics.AsStructured(edmType);
	}
}
