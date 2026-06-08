using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Web.Http;
using System.Web.OData.Builder;
using System.Web.OData.Extensions;
using System.Web.OData.Properties;
using System.Web.OData.Query;
using Microsoft.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Formatter.Serialization;

public class ODataResourceSetSerializer : ODataEdmTypeSerializer
{
	private const string ResourceSet = "ResourceSet";

	public ODataResourceSetSerializer(ODataSerializerProvider serializerProvider)
		: base((ODataPayloadKind)0, serializerProvider)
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
		IEdmNavigationSource navigationSource = writeContext.NavigationSource;
		IEdmEntitySetBase val = (IEdmEntitySetBase)(object)((navigationSource is IEdmEntitySetBase) ? navigationSource : null);
		IEdmTypeReference edmType = writeContext.GetEdmType(graph, type);
		IEdmStructuredTypeReference resourceType = GetResourceType(edmType);
		ODataWriter writer = messageWriter.CreateODataResourceSetWriter(val, ExtensionMethods.StructuredDefinition(resourceType));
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
		if (expectedType == null)
		{
			throw Error.ArgumentNull("expectedType");
		}
		if (graph == null)
		{
			throw new SerializationException(Error.Format(SRResources.CannotSerializerNull, "ResourceSet"));
		}
		if (!(graph is IEnumerable enumerable))
		{
			throw new SerializationException(Error.Format(SRResources.CannotWriteType, GetType().Name, graph.GetType().FullName));
		}
		WriteResourceSet(enumerable, expectedType, writer, writeContext);
	}

	private void WriteResourceSet(IEnumerable enumerable, IEdmTypeReference resourceSetType, ODataWriter writer, ODataSerializerContext writeContext)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		IEdmStructuredTypeReference resourceType = GetResourceType(resourceSetType);
		ODataResourceSet val = CreateResourceSet(enumerable, EdmTypeSemantics.AsCollection(resourceSetType), writeContext);
		if (val == null)
		{
			throw new SerializationException(Error.Format(SRResources.CannotSerializerNull, "ResourceSet"));
		}
		IEdmNavigationSource navigationSource = writeContext.NavigationSource;
		IEdmEntitySetBase val2 = (IEdmEntitySetBase)(object)((navigationSource is IEdmEntitySetBase) ? navigationSource : null);
		if (val2 == null)
		{
			ODataResourceSerializationInfo val3 = new ODataResourceSerializationInfo();
			val3.IsFromCollection = true;
			val3.NavigationSourceEntityTypeName = ExtensionMethods.FullName((IEdmTypeReference)(object)resourceType);
			val3.NavigationSourceKind = (EdmNavigationSourceKind)4;
			val3.NavigationSourceName = null;
			ODataObjectModelExtensions.SetSerializationInfo(val, val3);
		}
		ODataEdmTypeSerializer edmTypeSerializer = base.SerializerProvider.GetEdmTypeSerializer((IEdmTypeReference)(object)resourceType);
		if (edmTypeSerializer == null)
		{
			throw new SerializationException(Error.Format(SRResources.TypeCannotBeSerialized, ExtensionMethods.FullName((IEdmTypeReference)(object)resourceType), typeof(ODataMediaTypeFormatter).Name));
		}
		Uri nextPageLink = ((ODataResourceSetBase)val).NextPageLink;
		((ODataResourceSetBase)val).NextPageLink = null;
		writer.WriteStart(val);
		foreach (object item in enumerable)
		{
			if (item == null || item is NullEdmComplexObject)
			{
				if (EdmTypeSemantics.IsEntity((IEdmTypeReference)(object)resourceType))
				{
					throw new SerializationException(SRResources.NullElementInCollection);
				}
				writer.WriteStart((ODataResource)null);
				writer.WriteEnd();
			}
			else
			{
				edmTypeSerializer.WriteObjectInline(item, (IEdmTypeReference)(object)resourceType, writer, writeContext);
			}
		}
		if (nextPageLink != null)
		{
			((ODataResourceSetBase)val).NextPageLink = nextPageLink;
		}
		writer.WriteEnd();
	}

	public virtual ODataResourceSet CreateResourceSet(IEnumerable resourceSetInstance, IEdmCollectionTypeReference resourceSetType, ODataSerializerContext writeContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		ODataResourceSet val = new ODataResourceSet();
		val.TypeName = ExtensionMethods.FullName((IEdmTypeReference)(object)resourceSetType);
		ODataResourceSet val2 = val;
		IEdmStructuredTypeReference val3 = EdmTypeSemantics.AsStructured((IEdmTypeReference)(object)GetResourceType((IEdmTypeReference)(object)resourceSetType));
		if (writeContext.NavigationSource != null && EdmTypeSemantics.IsEntity((IEdmTypeReference)(object)val3))
		{
			ResourceSetContext resourceSetContext = new ResourceSetContext();
			resourceSetContext.Request = writeContext.Request;
			resourceSetContext.RequestContext = writeContext.RequestContext;
			IEdmNavigationSource navigationSource = writeContext.NavigationSource;
			resourceSetContext.EntitySetBase = (IEdmEntitySetBase)(object)((navigationSource is IEdmEntitySetBase) ? navigationSource : null);
			resourceSetContext.Url = writeContext.Url;
			resourceSetContext.ResourceSetInstance = resourceSetInstance;
			ResourceSetContext resourceSetContext2 = resourceSetContext;
			IEdmEntityType entityType = ExtensionMethods.EntityDefinition(EdmTypeSemantics.AsEntity((IEdmTypeReference)(object)val3));
			IEnumerable<IEdmOperation> availableOperationsBoundToCollection = writeContext.Model.GetAvailableOperationsBoundToCollection(entityType);
			IEnumerable<ODataOperation> enumerable = CreateODataOperations(availableOperationsBoundToCollection, resourceSetContext2, writeContext);
			foreach (ODataOperation item in enumerable)
			{
				ODataAction val4 = (ODataAction)(object)((item is ODataAction) ? item : null);
				if (val4 != null)
				{
					val2.AddAction(val4);
				}
				else
				{
					val2.AddFunction((ODataFunction)item);
				}
			}
		}
		if (writeContext.ExpandedResource == null)
		{
			if (resourceSetInstance is PageResult pageResult)
			{
				((ODataResourceSetBase)val2).Count = pageResult.Count;
				((ODataResourceSetBase)val2).NextPageLink = pageResult.NextPageLink;
			}
			else if (writeContext.Request != null)
			{
				((ODataResourceSetBase)val2).NextPageLink = writeContext.Request.ODataProperties().NextLink;
				long? totalCount = writeContext.Request.ODataProperties().TotalCount;
				if (totalCount.HasValue)
				{
					((ODataResourceSetBase)val2).Count = totalCount.Value;
				}
			}
		}
		else
		{
			if (resourceSetInstance is ITruncatedCollection { IsTruncated: not false } truncatedCollection)
			{
				((ODataResourceSetBase)val2).NextPageLink = GetNestedNextPageLink(writeContext, truncatedCollection.PageSize);
			}
			if (resourceSetInstance is ICountOptionCollection { TotalCount: not null } countOptionCollection)
			{
				((ODataResourceSetBase)val2).Count = countOptionCollection.TotalCount;
			}
		}
		return val2;
	}

	public virtual ODataOperation CreateODataOperation(IEdmOperation operation, ResourceSetContext resourceSetContext, ODataSerializerContext writeContext)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		if (operation == null)
		{
			throw Error.ArgumentNull("operation");
		}
		if (resourceSetContext == null)
		{
			throw Error.ArgumentNull("resourceSetContext");
		}
		if (writeContext == null)
		{
			throw Error.ArgumentNull("writeContext");
		}
		ODataMetadataLevel metadataLevel = writeContext.MetadataLevel;
		IEdmModel model = writeContext.Model;
		if (metadataLevel != ODataMetadataLevel.FullMetadata)
		{
			return null;
		}
		OperationLinkBuilder operationLinkBuilder = model.GetOperationLinkBuilder(operation);
		if (operationLinkBuilder == null)
		{
			return null;
		}
		Uri uri = operationLinkBuilder.BuildLink(resourceSetContext);
		if (uri == null)
		{
			return null;
		}
		Uri baseUri = new Uri(writeContext.Url.CreateODataLink((ODataPathSegment)MetadataSegment.Instance));
		Uri metadata = new Uri(baseUri, "#" + ExtensionMethods.FullName((IEdmSchemaElement)(object)operation));
		IEdmAction val = (IEdmAction)(object)((operation is IEdmAction) ? operation : null);
		ODataOperation val2 = (ODataOperation)((val == null) ? ((object)new ODataFunction()) : ((object)new ODataAction()));
		val2.Metadata = metadata;
		ODataResourceSerializer.EmitTitle(model, operation, val2);
		if (metadataLevel == ODataMetadataLevel.FullMetadata || !operationLinkBuilder.FollowsConventions)
		{
			val2.Target = uri;
		}
		return val2;
	}

	private IEnumerable<ODataOperation> CreateODataOperations(IEnumerable<IEdmOperation> operations, ResourceSetContext resourceSetContext, ODataSerializerContext writeContext)
	{
		foreach (IEdmOperation operation in operations)
		{
			ODataOperation oDataOperation = CreateODataOperation(operation, resourceSetContext, writeContext);
			if (oDataOperation != null)
			{
				yield return oDataOperation;
			}
		}
	}

	private static Uri GetNestedNextPageLink(ODataSerializerContext writeContext, int pageSize)
	{
		IEdmNavigationSource navigationSource = writeContext.ExpandedResource.NavigationSource;
		NavigationSourceLinkBuilderAnnotation navigationSourceLinkBuilder = writeContext.Model.GetNavigationSourceLinkBuilder(navigationSource);
		Uri uri = navigationSourceLinkBuilder.BuildNavigationLink(writeContext.ExpandedResource, writeContext.NavigationProperty);
		if (uri != null)
		{
			return HttpRequestMessageExtensions.GetNextPageLink(uri, pageSize);
		}
		return null;
	}

	private static IEdmStructuredTypeReference GetResourceType(IEdmTypeReference resourceSetType)
	{
		if (EdmTypeSemantics.IsCollection(resourceSetType))
		{
			IEdmTypeReference val = ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(resourceSetType));
			if (EdmTypeSemantics.IsEntity(val) || EdmTypeSemantics.IsComplex(val))
			{
				return EdmTypeSemantics.AsStructured(val);
			}
		}
		string message = Error.Format(SRResources.CannotWriteType, typeof(ODataResourceSetSerializer).Name, ExtensionMethods.FullName(resourceSetType));
		throw new SerializationException(message);
	}
}
