using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightResourceSerializer : ODataJsonLightPropertySerializer
{
	private Uri MetadataDocumentBaseUri => base.JsonLightOutputContext.MessageWriterSettings.MetadataDocumentUri;

	internal ODataJsonLightResourceSerializer(ODataJsonLightOutputContext jsonLightOutputContext)
		: base(jsonLightOutputContext, initContextUriBuilder: true)
	{
	}

	internal void WriteResourceSetStartMetadataProperties(ODataResourceSet resourceSet, string propertyName, string expectedResourceTypeName, bool isUndeclared)
	{
		string resourceSetTypeNameForForWriting = base.JsonLightOutputContext.TypeNameOracle.GetResourceSetTypeNameForForWriting(expectedResourceTypeName, resourceSet, isUndeclared);
		if (resourceSetTypeNameForForWriting != null)
		{
			if (propertyName == null)
			{
				base.ODataAnnotationWriter.WriteODataTypeInstanceAnnotation(resourceSetTypeNameForForWriting);
			}
			else
			{
				base.ODataAnnotationWriter.WriteODataTypePropertyAnnotation(propertyName, resourceSetTypeNameForForWriting);
			}
		}
	}

	internal void WriteResourceStartMetadataProperties(IODataJsonLightWriterResourceState resourceState)
	{
		ODataResource resource = resourceState.Resource;
		string text = null;
		text = (base.WritingResponse ? resourceState.GetOrCreateTypeContext(base.WritingResponse).ExpectedResourceTypeName : ((resourceState.ResourceTypeFromMetadata != null) ? ExtensionMethods.FullTypeName((IEdmType)(object)resourceState.ResourceTypeFromMetadata) : ((resourceState.SerializationInfo == null) ? null : resourceState.SerializationInfo.ExpectedTypeName)));
		string resourceTypeNameForWriting = base.JsonLightOutputContext.TypeNameOracle.GetResourceTypeNameForWriting(text, resource, resourceState.IsUndeclared);
		if (resourceTypeNameForWriting != null)
		{
			base.ODataAnnotationWriter.WriteODataTypeInstanceAnnotation(resourceTypeNameForWriting);
		}
		if (resource.MetadataBuilder.TryGetIdForSerialization(out var id))
		{
			base.ODataAnnotationWriter.WriteInstanceAnnotationName("odata.id");
			if (id != null && !resource.HasNonComputedId)
			{
				id = MetadataDocumentBaseUri.MakeRelativeUri(id);
			}
			base.JsonWriter.WriteValue((id == null) ? null : UriToString(id));
		}
		string eTag = resource.ETag;
		if (eTag != null)
		{
			base.ODataAnnotationWriter.WriteInstanceAnnotationName("odata.etag");
			base.JsonWriter.WriteValue(eTag);
		}
	}

	internal void WriteResourceMetadataProperties(IODataJsonLightWriterResourceState resourceState)
	{
		ODataResource resource = resourceState.Resource;
		Uri editLink = resource.EditLink;
		if (editLink != null && !resourceState.EditLinkWritten)
		{
			base.ODataAnnotationWriter.WriteInstanceAnnotationName("odata.editLink");
			base.JsonWriter.WriteValue(UriToString(resource.HasNonComputedEditLink ? editLink : MetadataDocumentBaseUri.MakeRelativeUri(editLink)));
			resourceState.EditLinkWritten = true;
		}
		Uri readLink = resource.ReadLink;
		if (readLink != null && readLink != editLink && !resourceState.ReadLinkWritten)
		{
			base.ODataAnnotationWriter.WriteInstanceAnnotationName("odata.readLink");
			base.JsonWriter.WriteValue(UriToString(resource.HasNonComputedReadLink ? readLink : MetadataDocumentBaseUri.MakeRelativeUri(readLink)));
			resourceState.ReadLinkWritten = true;
		}
		ODataStreamReferenceValue mediaResource = resource.MediaResource;
		if (mediaResource != null)
		{
			Uri editLink2 = mediaResource.EditLink;
			if (editLink2 != null && !resourceState.MediaEditLinkWritten)
			{
				base.ODataAnnotationWriter.WriteInstanceAnnotationName("odata.mediaEditLink");
				base.JsonWriter.WriteValue(UriToString(mediaResource.HasNonComputedEditLink ? editLink2 : MetadataDocumentBaseUri.MakeRelativeUri(editLink2)));
				resourceState.MediaEditLinkWritten = true;
			}
			Uri readLink2 = mediaResource.ReadLink;
			if (readLink2 != null && readLink2 != editLink2 && !resourceState.MediaReadLinkWritten)
			{
				base.ODataAnnotationWriter.WriteInstanceAnnotationName("odata.mediaReadLink");
				base.JsonWriter.WriteValue(UriToString(mediaResource.HasNonComputedReadLink ? readLink2 : MetadataDocumentBaseUri.MakeRelativeUri(readLink2)));
				resourceState.MediaReadLinkWritten = true;
			}
			string contentType = mediaResource.ContentType;
			if (contentType != null && !resourceState.MediaContentTypeWritten)
			{
				base.ODataAnnotationWriter.WriteInstanceAnnotationName("odata.mediaContentType");
				base.JsonWriter.WriteValue(contentType);
				resourceState.MediaContentTypeWritten = true;
			}
			string eTag = mediaResource.ETag;
			if (eTag != null && !resourceState.MediaETagWritten)
			{
				base.ODataAnnotationWriter.WriteInstanceAnnotationName("odata.mediaEtag");
				base.JsonWriter.WriteValue(eTag);
				resourceState.MediaETagWritten = true;
			}
		}
	}

	internal void WriteResourceEndMetadataProperties(IODataJsonLightWriterResourceState resourceState, IDuplicatePropertyNameChecker duplicatePropertyNameChecker)
	{
		ODataResource resource = resourceState.Resource;
		for (ODataJsonLightReaderNestedResourceInfo nextUnprocessedNavigationLink = resource.MetadataBuilder.GetNextUnprocessedNavigationLink(); nextUnprocessedNavigationLink != null; nextUnprocessedNavigationLink = resource.MetadataBuilder.GetNextUnprocessedNavigationLink())
		{
			nextUnprocessedNavigationLink.NestedResourceInfo.MetadataBuilder = resource.MetadataBuilder;
			WriteNavigationLinkMetadata(nextUnprocessedNavigationLink.NestedResourceInfo, duplicatePropertyNameChecker);
		}
		IEnumerable<ODataAction> actions = resource.Actions;
		if (actions != null && actions.Any())
		{
			WriteOperations(actions.Cast<ODataOperation>(), isAction: true);
		}
		IEnumerable<ODataFunction> functions = resource.Functions;
		if (functions != null && functions.Any())
		{
			WriteOperations(functions.Cast<ODataOperation>(), isAction: false);
		}
	}

	internal void WriteNavigationLinkMetadata(ODataNestedResourceInfo nestedResourceInfo, IDuplicatePropertyNameChecker duplicatePropertyNameChecker)
	{
		Uri url = nestedResourceInfo.Url;
		string name = nestedResourceInfo.Name;
		Uri associationLinkUrl = nestedResourceInfo.AssociationLinkUrl;
		if (associationLinkUrl != null)
		{
			duplicatePropertyNameChecker.ValidatePropertyOpenForAssociationLink(name);
			WriteAssociationLink(nestedResourceInfo.Name, associationLinkUrl);
		}
		if (url != null)
		{
			base.ODataAnnotationWriter.WritePropertyAnnotationName(name, "odata.navigationLink");
			base.JsonWriter.WriteValue(UriToString(url));
		}
	}

	internal void WriteNestedResourceInfoContextUrl(ODataNestedResourceInfo nestedResourceInfo, ODataContextUrlInfo contextUrlInfo)
	{
		WriteContextUriProperty(ODataPayloadKind.Resource, () => contextUrlInfo, null, nestedResourceInfo.Name);
	}

	internal void WriteOperations(IEnumerable<ODataOperation> operations, bool isAction)
	{
		IEnumerable<IGrouping<string, ODataOperation>> enumerable = operations.GroupBy(delegate(ODataOperation o)
		{
			ValidationUtils.ValidateOperationNotNull(o, isAction);
			WriterValidationUtils.ValidateCanWriteOperation(o, base.JsonLightOutputContext.WritingResponse);
			ODataJsonLightValidationUtils.ValidateOperation(MetadataDocumentBaseUri, o);
			return GetOperationMetadataString(o);
		});
		foreach (IGrouping<string, ODataOperation> item in enumerable)
		{
			WriteOperationMetadataGroup(item);
		}
	}

	internal ODataContextUrlInfo WriteDeltaContextUri(ODataResourceTypeContext typeContext, ODataDeltaKind kind, ODataContextUrlInfo parentContextUrlInfo = null)
	{
		ODataUri odataUri = base.JsonLightOutputContext.MessageWriterSettings.ODataUri;
		return WriteContextUriProperty(ODataPayloadKind.Delta, () => ODataContextUrlInfo.Create(typeContext, kind, odataUri), parentContextUrlInfo);
	}

	internal ODataContextUrlInfo WriteResourceContextUri(ODataResourceTypeContext typeContext, ODataContextUrlInfo parentContextUrlInfo = null)
	{
		ODataUri odataUri = base.JsonLightOutputContext.MessageWriterSettings.ODataUri;
		return WriteContextUriProperty(ODataPayloadKind.Resource, () => ODataContextUrlInfo.Create(typeContext, isSingle: true, odataUri), parentContextUrlInfo);
	}

	internal ODataContextUrlInfo WriteResourceSetContextUri(ODataResourceTypeContext typeContext)
	{
		ODataUri odataUri = base.JsonLightOutputContext.MessageWriterSettings.ODataUri;
		return WriteContextUriProperty(ODataPayloadKind.ResourceSet, () => ODataContextUrlInfo.Create(typeContext, isSingle: false, odataUri));
	}

	private void WriteAssociationLink(string propertyName, Uri associationLinkUrl)
	{
		base.ODataAnnotationWriter.WritePropertyAnnotationName(propertyName, "odata.associationLink");
		base.JsonWriter.WriteValue(UriToString(associationLinkUrl));
	}

	private string GetOperationMetadataString(ODataOperation operation)
	{
		string propertyName = UriUtils.UriToString(operation.Metadata);
		if (MetadataDocumentBaseUri == null)
		{
			return operation.Metadata.Fragment;
		}
		return '#' + ODataJsonLightUtils.GetUriFragmentFromMetadataReferencePropertyName(MetadataDocumentBaseUri, propertyName);
	}

	private string GetOperationTargetUriString(ODataOperation operation)
	{
		if (!(operation.Target == null))
		{
			return UriToString(operation.Target);
		}
		return null;
	}

	private void ValidateOperationMetadataGroup(IGrouping<string, ODataOperation> operations)
	{
		if (operations.Count() > 1 && operations.Any((ODataOperation o) => o.Target == null))
		{
			throw new ODataException(Strings.ODataJsonLightResourceSerializer_ActionsAndFunctionsGroupMustSpecifyTarget(operations.Key));
		}
		foreach (IGrouping<string, ODataOperation> item in operations.GroupBy(GetOperationTargetUriString))
		{
			if (item.Count() > 1)
			{
				throw new ODataException(Strings.ODataJsonLightResourceSerializer_ActionsAndFunctionsGroupMustNotHaveDuplicateTarget(operations.Key, item.Key));
			}
		}
	}

	private void WriteOperationMetadataGroup(IGrouping<string, ODataOperation> operations)
	{
		ValidateOperationMetadataGroup(operations);
		base.JsonLightOutputContext.JsonWriter.WriteName(operations.Key);
		bool flag = operations.Count() > 1;
		if (flag)
		{
			base.JsonLightOutputContext.JsonWriter.StartArrayScope();
		}
		foreach (ODataOperation operation in operations)
		{
			WriteOperation(operation);
		}
		if (flag)
		{
			base.JsonLightOutputContext.JsonWriter.EndArrayScope();
		}
	}

	private void WriteOperation(ODataOperation operation)
	{
		base.JsonLightOutputContext.JsonWriter.StartObjectScope();
		if (operation.Title != null)
		{
			base.JsonLightOutputContext.JsonWriter.WriteName("title");
			base.JsonLightOutputContext.JsonWriter.WriteValue(operation.Title);
		}
		if (operation.Target != null)
		{
			string operationTargetUriString = GetOperationTargetUriString(operation);
			base.JsonLightOutputContext.JsonWriter.WriteName("target");
			base.JsonLightOutputContext.JsonWriter.WriteValue(operationTargetUriString);
		}
		base.JsonLightOutputContext.JsonWriter.EndObjectScope();
	}
}
