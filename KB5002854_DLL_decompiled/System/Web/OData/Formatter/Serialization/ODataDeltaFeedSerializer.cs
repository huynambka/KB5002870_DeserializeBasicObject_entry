using System.Collections;
using System.Runtime.Serialization;
using System.Web.Http;
using System.Web.OData.Builder;
using System.Web.OData.Extensions;
using System.Web.OData.Properties;
using System.Web.OData.Query;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter.Serialization;

public class ODataDeltaFeedSerializer : ODataEdmTypeSerializer
{
	private const string DeltaFeed = "deltafeed";

	public ODataDeltaFeedSerializer(ODataSerializerProvider serializerProvider)
		: base((ODataPayloadKind)14, serializerProvider)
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
		if (graph == null)
		{
			throw new SerializationException(Error.Format(SRResources.CannotSerializerNull, "deltafeed"));
		}
		IEdmNavigationSource navigationSource = writeContext.NavigationSource;
		IEdmEntitySetBase val = (IEdmEntitySetBase)(object)((navigationSource is IEdmEntitySetBase) ? navigationSource : null);
		if (val == null)
		{
			throw new SerializationException(SRResources.EntitySetMissingDuringSerialization);
		}
		IEdmTypeReference edmType = writeContext.GetEdmType(graph, type);
		IEdmEntityTypeReference entityType = GetEntityType(edmType);
		ODataDeltaWriter writer = messageWriter.CreateODataDeltaWriter(val, ExtensionMethods.EntityDefinition(entityType));
		WriteDeltaFeedInline(graph, edmType, writer, writeContext);
	}

	public virtual void WriteDeltaFeedInline(object graph, IEdmTypeReference expectedType, ODataDeltaWriter writer, ODataSerializerContext writeContext)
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
			throw new SerializationException(Error.Format(SRResources.CannotSerializerNull, "deltafeed"));
		}
		if (!(graph is IEnumerable enumerable))
		{
			throw new SerializationException(Error.Format(SRResources.CannotWriteType, GetType().Name, graph.GetType().FullName));
		}
		WriteFeed(enumerable, expectedType, writer, writeContext);
	}

	private void WriteFeed(IEnumerable enumerable, IEdmTypeReference feedType, ODataDeltaWriter writer, ODataSerializerContext writeContext)
	{
		ODataDeltaResourceSet val = CreateODataDeltaFeed(enumerable, EdmTypeSemantics.AsCollection(feedType), writeContext);
		if (val == null)
		{
			throw new SerializationException(Error.Format(SRResources.CannotSerializerNull, "deltafeed"));
		}
		Uri nextPageLink = ((ODataResourceSetBase)val).NextPageLink;
		((ODataResourceSetBase)val).NextPageLink = null;
		writer.WriteStart(val);
		foreach (object item in enumerable)
		{
			if (item == null)
			{
				throw new SerializationException(SRResources.NullElementInCollection);
			}
			if (!(item is IEdmChangedObject edmChangedObject))
			{
				throw new SerializationException(Error.Format(SRResources.CannotWriteType, GetType().Name, enumerable.GetType().FullName));
			}
			switch (edmChangedObject.DeltaKind)
			{
			case EdmDeltaEntityKind.DeletedEntry:
				WriteDeltaDeletedEntry(item, writer, writeContext);
				break;
			case EdmDeltaEntityKind.DeletedLinkEntry:
				WriteDeltaDeletedLink(item, writer, writeContext);
				break;
			case EdmDeltaEntityKind.LinkEntry:
				WriteDeltaLink(item, writer, writeContext);
				break;
			case EdmDeltaEntityKind.Entry:
			{
				IEdmEntityTypeReference entityType = GetEntityType(feedType);
				if (!(base.SerializerProvider.GetEdmTypeSerializer((IEdmTypeReference)(object)entityType) is ODataResourceSerializer oDataResourceSerializer))
				{
					throw new SerializationException(Error.Format(SRResources.TypeCannotBeSerialized, ExtensionMethods.FullName((IEdmTypeReference)(object)entityType), typeof(ODataMediaTypeFormatter).Name));
				}
				oDataResourceSerializer.WriteDeltaObjectInline(item, (IEdmTypeReference)(object)entityType, writer, writeContext);
				break;
			}
			}
		}
		if (nextPageLink != null)
		{
			((ODataResourceSetBase)val).NextPageLink = nextPageLink;
		}
		writer.WriteEnd();
	}

	public virtual ODataDeltaResourceSet CreateODataDeltaFeed(IEnumerable feedInstance, IEdmCollectionTypeReference feedType, ODataSerializerContext writeContext)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ODataDeltaResourceSet val = new ODataDeltaResourceSet();
		if (writeContext.ExpandedResource == null)
		{
			if (feedInstance is PageResult pageResult)
			{
				((ODataResourceSetBase)val).Count = pageResult.Count;
				((ODataResourceSetBase)val).NextPageLink = pageResult.NextPageLink;
			}
			else if (writeContext.Request != null)
			{
				((ODataResourceSetBase)val).NextPageLink = writeContext.Request.ODataProperties().NextLink;
				long? totalCount = writeContext.Request.ODataProperties().TotalCount;
				if (totalCount.HasValue)
				{
					((ODataResourceSetBase)val).Count = totalCount.Value;
				}
			}
		}
		else if (feedInstance is ITruncatedCollection { IsTruncated: not false } truncatedCollection)
		{
			((ODataResourceSetBase)val).NextPageLink = GetNestedNextPageLink(writeContext, truncatedCollection.PageSize);
		}
		return val;
	}

	public virtual void WriteDeltaDeletedEntry(object graph, ODataDeltaWriter writer, ODataSerializerContext writeContext)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		if (!(graph is EdmDeltaDeletedEntityObject edmDeltaDeletedEntityObject))
		{
			throw new SerializationException(Error.Format(SRResources.CannotWriteType, GetType().Name, graph.GetType().FullName));
		}
		ODataDeltaDeletedEntry val = new ODataDeltaDeletedEntry(edmDeltaDeletedEntityObject.Id, edmDeltaDeletedEntityObject.Reason);
		if (val != null)
		{
			writer.WriteDeltaDeletedEntry(val);
		}
	}

	public virtual void WriteDeltaDeletedLink(object graph, ODataDeltaWriter writer, ODataSerializerContext writeContext)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		if (!(graph is EdmDeltaDeletedLink edmDeltaDeletedLink))
		{
			throw new SerializationException(Error.Format(SRResources.CannotWriteType, GetType().Name, graph.GetType().FullName));
		}
		ODataDeltaDeletedLink val = new ODataDeltaDeletedLink(edmDeltaDeletedLink.Source, edmDeltaDeletedLink.Target, edmDeltaDeletedLink.Relationship);
		if (val != null)
		{
			writer.WriteDeltaDeletedLink(val);
		}
	}

	public virtual void WriteDeltaLink(object graph, ODataDeltaWriter writer, ODataSerializerContext writeContext)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		if (!(graph is EdmDeltaLink edmDeltaLink))
		{
			throw new SerializationException(Error.Format(SRResources.CannotWriteType, GetType().Name, graph.GetType().FullName));
		}
		ODataDeltaLink val = new ODataDeltaLink(edmDeltaLink.Source, edmDeltaLink.Target, edmDeltaLink.Relationship);
		if (val != null)
		{
			writer.WriteDeltaLink(val);
		}
	}

	private static IEdmEntityTypeReference GetEntityType(IEdmTypeReference feedType)
	{
		if (EdmTypeSemantics.IsCollection(feedType))
		{
			IEdmTypeReference val = ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(feedType));
			if (EdmTypeSemantics.IsEntity(val))
			{
				return EdmTypeSemantics.AsEntity(val);
			}
		}
		string message = Error.Format(SRResources.CannotWriteType, typeof(ODataResourceSetSerializer).Name, ExtensionMethods.FullName(feedType));
		throw new SerializationException(message);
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
}
