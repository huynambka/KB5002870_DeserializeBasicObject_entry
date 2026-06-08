using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.OData.Edm;
using Microsoft.OData.Evaluation;
using Microsoft.OData.Json;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightWriter : ODataWriterCore
{
	private sealed class JsonLightResourceSetScope : ResourceSetScope
	{
		private bool nextLinkWritten;

		private bool deltaLinkWritten;

		private bool isUndeclared;

		internal bool NextPageLinkWritten
		{
			get
			{
				return nextLinkWritten;
			}
			set
			{
				nextLinkWritten = value;
			}
		}

		internal bool DeltaLinkWritten
		{
			get
			{
				return deltaLinkWritten;
			}
			set
			{
				deltaLinkWritten = value;
			}
		}

		internal bool IsUndeclared => isUndeclared;

		internal JsonLightResourceSetScope(ODataResourceSet resourceSet, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, bool skipWriting, SelectedPropertiesNode selectedProperties, ODataUri odataUri, bool isUndeclared)
			: base(resourceSet, navigationSource, resourceType, skipWriting, selectedProperties, odataUri)
		{
			this.isUndeclared = isUndeclared;
		}
	}

	private sealed class JsonLightResourceScope : ResourceScope, IODataJsonLightWriterResourceState
	{
		[Flags]
		private enum JsonLightEntryMetadataProperty
		{
			EditLink = 1,
			ReadLink = 2,
			MediaEditLink = 4,
			MediaReadLink = 8,
			MediaContentType = 0x10,
			MediaETag = 0x20
		}

		private int alreadyWrittenMetadataProperties;

		private bool isUndeclared;

		public ODataResource Resource => (ODataResource)base.Item;

		public bool IsUndeclared
		{
			get
			{
				return isUndeclared;
			}
			set
			{
				isUndeclared = value;
			}
		}

		public bool EditLinkWritten
		{
			get
			{
				return IsMetadataPropertyWritten(JsonLightEntryMetadataProperty.EditLink);
			}
			set
			{
				SetWrittenMetadataProperty(JsonLightEntryMetadataProperty.EditLink);
			}
		}

		public bool ReadLinkWritten
		{
			get
			{
				return IsMetadataPropertyWritten(JsonLightEntryMetadataProperty.ReadLink);
			}
			set
			{
				SetWrittenMetadataProperty(JsonLightEntryMetadataProperty.ReadLink);
			}
		}

		public bool MediaEditLinkWritten
		{
			get
			{
				return IsMetadataPropertyWritten(JsonLightEntryMetadataProperty.MediaEditLink);
			}
			set
			{
				SetWrittenMetadataProperty(JsonLightEntryMetadataProperty.MediaEditLink);
			}
		}

		public bool MediaReadLinkWritten
		{
			get
			{
				return IsMetadataPropertyWritten(JsonLightEntryMetadataProperty.MediaReadLink);
			}
			set
			{
				SetWrittenMetadataProperty(JsonLightEntryMetadataProperty.MediaReadLink);
			}
		}

		public bool MediaContentTypeWritten
		{
			get
			{
				return IsMetadataPropertyWritten(JsonLightEntryMetadataProperty.MediaContentType);
			}
			set
			{
				SetWrittenMetadataProperty(JsonLightEntryMetadataProperty.MediaContentType);
			}
		}

		public bool MediaETagWritten
		{
			get
			{
				return IsMetadataPropertyWritten(JsonLightEntryMetadataProperty.MediaETag);
			}
			set
			{
				SetWrittenMetadataProperty(JsonLightEntryMetadataProperty.MediaETag);
			}
		}

		internal JsonLightResourceScope(ODataResource resource, ODataResourceSerializationInfo serializationInfo, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, bool skipWriting, ODataMessageWriterSettings writerSettings, SelectedPropertiesNode selectedProperties, ODataUri odataUri, bool isUndeclared)
			: base(resource, serializationInfo, navigationSource, resourceType, skipWriting, writerSettings, selectedProperties, odataUri)
		{
			this.isUndeclared = isUndeclared;
		}

		private void SetWrittenMetadataProperty(JsonLightEntryMetadataProperty jsonLightMetadataProperty)
		{
			alreadyWrittenMetadataProperties |= (int)jsonLightMetadataProperty;
		}

		private bool IsMetadataPropertyWritten(JsonLightEntryMetadataProperty jsonLightMetadataProperty)
		{
			return ((uint)alreadyWrittenMetadataProperties & (uint)jsonLightMetadataProperty) == (uint)jsonLightMetadataProperty;
		}
	}

	private sealed class JsonLightNestedResourceInfoScope : NestedResourceInfoScope
	{
		private bool entityReferenceLinkWritten;

		private bool resourceSetWritten;

		internal bool EntityReferenceLinkWritten
		{
			get
			{
				return entityReferenceLinkWritten;
			}
			set
			{
				entityReferenceLinkWritten = value;
			}
		}

		internal bool ResourceSetWritten
		{
			get
			{
				return resourceSetWritten;
			}
			set
			{
				resourceSetWritten = value;
			}
		}

		internal JsonLightNestedResourceInfoScope(WriterState writerState, ODataNestedResourceInfo navLink, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, bool skipWriting, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
			: base(writerState, navLink, navigationSource, resourceType, skipWriting, selectedProperties, odataUri)
		{
		}

		internal override NestedResourceInfoScope Clone(WriterState newWriterState)
		{
			JsonLightNestedResourceInfoScope jsonLightNestedResourceInfoScope = new JsonLightNestedResourceInfoScope(newWriterState, (ODataNestedResourceInfo)base.Item, base.NavigationSource, base.ResourceType, base.SkipWriting, base.SelectedProperties, base.ODataUri);
			jsonLightNestedResourceInfoScope.EntityReferenceLinkWritten = entityReferenceLinkWritten;
			jsonLightNestedResourceInfoScope.ResourceSetWritten = resourceSetWritten;
			return jsonLightNestedResourceInfoScope;
		}
	}

	private readonly ODataJsonLightOutputContext jsonLightOutputContext;

	private readonly ODataJsonLightResourceSerializer jsonLightResourceSerializer;

	private readonly bool writingParameter;

	private readonly IJsonWriter jsonWriter;

	private readonly JsonLightODataAnnotationWriter odataAnnotationWriter;

	private JsonLightResourceScope CurrentResourceScope => base.CurrentScope as JsonLightResourceScope;

	private JsonLightResourceSetScope CurrentResourceSetScope => base.CurrentScope as JsonLightResourceSetScope;

	internal ODataJsonLightWriter(ODataJsonLightOutputContext jsonLightOutputContext, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, bool writingResourceSet, bool writingParameter = false, bool writingDelta = false, IODataReaderWriterListener listener = null)
		: base(jsonLightOutputContext, navigationSource, resourceType, writingResourceSet, writingDelta, listener)
	{
		this.jsonLightOutputContext = jsonLightOutputContext;
		jsonLightResourceSerializer = new ODataJsonLightResourceSerializer(this.jsonLightOutputContext);
		this.writingParameter = writingParameter;
		jsonWriter = this.jsonLightOutputContext.JsonWriter;
		odataAnnotationWriter = new JsonLightODataAnnotationWriter(jsonWriter, this.jsonLightOutputContext.ODataSimplifiedOptions.EnableWritingODataAnnotationWithoutPrefix);
	}

	protected override void VerifyNotDisposed()
	{
		jsonLightOutputContext.VerifyNotDisposed();
	}

	protected override void FlushSynchronously()
	{
		jsonLightOutputContext.Flush();
	}

	protected override Task FlushAsynchronously()
	{
		return jsonLightOutputContext.FlushAsync();
	}

	protected override void StartPayload()
	{
		jsonLightResourceSerializer.WritePayloadStart();
	}

	protected override void EndPayload()
	{
		jsonLightResourceSerializer.WritePayloadEnd();
	}

	protected override void PrepareResourceForWriteStart(ResourceScope resourceScope, ODataResource resource, bool writingResponse, SelectedPropertiesNode selectedProperties)
	{
		ODataResourceTypeContext orCreateTypeContext = resourceScope.GetOrCreateTypeContext(writingResponse);
		if (jsonLightOutputContext.MetadataLevel is JsonNoMetadataLevel)
		{
			InnerPrepareResourceForWriteStart(resource, orCreateTypeContext, selectedProperties);
		}
		else if (jsonLightOutputContext.Model.IsUserModel() || resourceScope.SerializationInfo != null)
		{
			InnerPrepareResourceForWriteStart(resource, orCreateTypeContext, selectedProperties);
		}
	}

	protected override void StartResource(ODataResource resource)
	{
		ODataNestedResourceInfo parentNestedResourceInfo = base.ParentNestedResourceInfo;
		if (parentNestedResourceInfo != null)
		{
			jsonWriter.WriteName(parentNestedResourceInfo.Name);
		}
		if (resource == null)
		{
			jsonWriter.WriteValue((string)null);
			return;
		}
		jsonWriter.StartObjectScope();
		JsonLightResourceScope currentResourceScope = CurrentResourceScope;
		if (base.IsTopLevel)
		{
			ODataContextUrlInfo oDataContextUrlInfo = jsonLightResourceSerializer.WriteResourceContextUri(currentResourceScope.GetOrCreateTypeContext(jsonLightOutputContext.WritingResponse));
			if (oDataContextUrlInfo != null)
			{
				currentResourceScope.IsUndeclared = oDataContextUrlInfo.IsUndeclared.HasValue && oDataContextUrlInfo.IsUndeclared.Value;
			}
		}
		jsonLightResourceSerializer.WriteResourceStartMetadataProperties(currentResourceScope);
		jsonLightResourceSerializer.WriteResourceMetadataProperties(currentResourceScope);
		jsonLightResourceSerializer.InstanceAnnotationWriter.WriteInstanceAnnotations(resource.InstanceAnnotations, currentResourceScope.InstanceAnnotationWriteTracker);
		jsonLightOutputContext.PropertyCacheHandler.SetCurrentResourceScopeLevel(base.ScopeLevel);
		jsonLightResourceSerializer.WriteProperties(base.ResourceType, resource.Properties, isComplexValue: false, base.DuplicatePropertyNameChecker);
	}

	protected override void EndResource(ODataResource resource)
	{
		if (resource != null)
		{
			JsonLightResourceScope currentResourceScope = CurrentResourceScope;
			jsonLightResourceSerializer.WriteResourceMetadataProperties(currentResourceScope);
			jsonLightResourceSerializer.InstanceAnnotationWriter.WriteInstanceAnnotations(resource.InstanceAnnotations, currentResourceScope.InstanceAnnotationWriteTracker);
			jsonLightResourceSerializer.WriteResourceEndMetadataProperties(currentResourceScope, currentResourceScope.DuplicatePropertyNameChecker);
			jsonWriter.EndObjectScope();
		}
	}

	protected override void StartResourceSet(ODataResourceSet resourceSet)
	{
		if (base.ParentNestedResourceInfo == null && writingParameter)
		{
			jsonWriter.StartArrayScope();
		}
		else if (base.ParentNestedResourceInfo == null)
		{
			jsonWriter.StartObjectScope();
			jsonLightResourceSerializer.WriteResourceSetContextUri(CurrentResourceSetScope.GetOrCreateTypeContext(jsonLightOutputContext.WritingResponse));
			if (jsonLightOutputContext.WritingResponse)
			{
				IEnumerable<ODataAction> actions = resourceSet.Actions;
				if (actions != null && actions.Any())
				{
					jsonLightResourceSerializer.WriteOperations(actions.Cast<ODataOperation>(), isAction: true);
				}
				IEnumerable<ODataFunction> functions = resourceSet.Functions;
				if (functions != null && functions.Any())
				{
					jsonLightResourceSerializer.WriteOperations(functions.Cast<ODataOperation>(), isAction: false);
				}
				WriteResourceSetCount(resourceSet, null);
				WriteResourceSetNextLink(resourceSet, null);
				WriteResourceSetDeltaLink(resourceSet);
			}
			jsonLightResourceSerializer.InstanceAnnotationWriter.WriteInstanceAnnotations(resourceSet.InstanceAnnotations, CurrentResourceSetScope.InstanceAnnotationWriteTracker);
			jsonWriter.WriteValuePropertyName();
			jsonWriter.StartArrayScope();
		}
		else
		{
			ValidateNoDeltaLinkForExpandedResourceSet(resourceSet);
			ValidateNoCustomInstanceAnnotationsForExpandedResourceSet(resourceSet);
			string name = base.ParentNestedResourceInfo.Name;
			bool isUndeclared = (base.CurrentScope as JsonLightResourceSetScope).IsUndeclared;
			string expectedResourceTypeName = CurrentResourceSetScope.GetOrCreateTypeContext(jsonLightOutputContext.WritingResponse).ExpectedResourceTypeName;
			if (jsonLightOutputContext.WritingResponse)
			{
				WriteResourceSetCount(resourceSet, name);
				WriteResourceSetNextLink(resourceSet, name);
				jsonLightResourceSerializer.WriteResourceSetStartMetadataProperties(resourceSet, name, expectedResourceTypeName, isUndeclared);
				jsonWriter.WriteName(name);
				jsonWriter.StartArrayScope();
			}
			else
			{
				JsonLightNestedResourceInfoScope jsonLightNestedResourceInfoScope = (JsonLightNestedResourceInfoScope)base.ParentNestedResourceInfoScope;
				if (!jsonLightNestedResourceInfoScope.ResourceSetWritten)
				{
					if (jsonLightNestedResourceInfoScope.EntityReferenceLinkWritten)
					{
						jsonWriter.EndArrayScope();
					}
					jsonLightResourceSerializer.WriteResourceSetStartMetadataProperties(resourceSet, name, expectedResourceTypeName, isUndeclared);
					jsonWriter.WriteName(name);
					jsonWriter.StartArrayScope();
					jsonLightNestedResourceInfoScope.ResourceSetWritten = true;
				}
			}
		}
		jsonLightOutputContext.PropertyCacheHandler.EnterResourceSetScope(CurrentResourceSetScope.ResourceType, base.ScopeLevel);
	}

	protected override void EndResourceSet(ODataResourceSet resourceSet)
	{
		if (base.ParentNestedResourceInfo == null && writingParameter)
		{
			jsonWriter.EndArrayScope();
		}
		else if (base.ParentNestedResourceInfo == null)
		{
			jsonWriter.EndArrayScope();
			jsonLightResourceSerializer.InstanceAnnotationWriter.WriteInstanceAnnotations(resourceSet.InstanceAnnotations, CurrentResourceSetScope.InstanceAnnotationWriteTracker);
			if (jsonLightOutputContext.WritingResponse)
			{
				WriteResourceSetNextLink(resourceSet, null);
				WriteResourceSetDeltaLink(resourceSet);
			}
			jsonWriter.EndObjectScope();
		}
		else
		{
			string name = base.ParentNestedResourceInfo.Name;
			ValidateNoDeltaLinkForExpandedResourceSet(resourceSet);
			ValidateNoCustomInstanceAnnotationsForExpandedResourceSet(resourceSet);
			if (jsonLightOutputContext.WritingResponse)
			{
				jsonWriter.EndArrayScope();
				WriteResourceSetNextLink(resourceSet, name);
			}
		}
		jsonLightOutputContext.PropertyCacheHandler.LeaveResourceSetScope();
	}

	protected override void WriteDeferredNestedResourceInfo(ODataNestedResourceInfo nestedResourceInfo)
	{
		jsonLightResourceSerializer.WriteNavigationLinkMetadata(nestedResourceInfo, base.DuplicatePropertyNameChecker);
	}

	protected override void StartNestedResourceInfoWithContent(ODataNestedResourceInfo nestedResourceInfo)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		if (jsonLightOutputContext.WritingResponse)
		{
			IEdmNavigationSource navigationSource = base.CurrentScope.NavigationSource;
			IEdmContainedEntitySet val = (IEdmContainedEntitySet)(object)((navigationSource is IEdmContainedEntitySet) ? navigationSource : null);
			if (val != null)
			{
				ODataContextUrlInfo contextUrlInfo = ODataContextUrlInfo.Create(base.CurrentScope.NavigationSource, ExtensionMethods.FullTypeName((IEdmType)(object)base.CurrentScope.ResourceType), (int)ExtensionMethods.TypeKind(((IEdmProperty)val.NavigationProperty).Type) != 4, base.CurrentScope.ODataUri);
				jsonLightResourceSerializer.WriteNestedResourceInfoContextUrl(nestedResourceInfo, contextUrlInfo);
			}
			jsonLightResourceSerializer.WriteNavigationLinkMetadata(nestedResourceInfo, base.DuplicatePropertyNameChecker);
		}
		else
		{
			WriterValidator.ValidateNestedResourceInfoHasCardinality(nestedResourceInfo);
		}
	}

	protected override void EndNestedResourceInfoWithContent(ODataNestedResourceInfo nestedResourceInfo)
	{
		if (!jsonLightOutputContext.WritingResponse)
		{
			JsonLightNestedResourceInfoScope jsonLightNestedResourceInfoScope = (JsonLightNestedResourceInfoScope)base.CurrentScope;
			if (jsonLightNestedResourceInfoScope.EntityReferenceLinkWritten && !jsonLightNestedResourceInfoScope.ResourceSetWritten && nestedResourceInfo.IsCollection.Value)
			{
				jsonWriter.EndArrayScope();
			}
			if (jsonLightNestedResourceInfoScope.ResourceSetWritten)
			{
				jsonWriter.EndArrayScope();
			}
		}
	}

	protected override void WriteEntityReferenceInNavigationLinkContent(ODataNestedResourceInfo parentNestedResourceInfo, ODataEntityReferenceLink entityReferenceLink)
	{
		JsonLightNestedResourceInfoScope jsonLightNestedResourceInfoScope = (JsonLightNestedResourceInfoScope)base.CurrentScope;
		if (jsonLightNestedResourceInfoScope.ResourceSetWritten)
		{
			throw new ODataException(Strings.ODataJsonLightWriter_EntityReferenceLinkAfterResourceSetInRequest);
		}
		if (!jsonLightNestedResourceInfoScope.EntityReferenceLinkWritten)
		{
			odataAnnotationWriter.WritePropertyAnnotationName(parentNestedResourceInfo.Name, "odata.bind");
			if (parentNestedResourceInfo.IsCollection.Value)
			{
				jsonWriter.StartArrayScope();
			}
			jsonLightNestedResourceInfoScope.EntityReferenceLinkWritten = true;
		}
		jsonWriter.WriteValue(jsonLightResourceSerializer.UriToString(entityReferenceLink.Url));
	}

	protected override ResourceSetScope CreateResourceSetScope(ODataResourceSet resourceSet, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, bool skipWriting, SelectedPropertiesNode selectedProperties, ODataUri odataUri, bool isUndeclared)
	{
		return new JsonLightResourceSetScope(resourceSet, navigationSource, resourceType, skipWriting, selectedProperties, odataUri, isUndeclared);
	}

	protected override ResourceScope CreateResourceScope(ODataResource resource, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, bool skipWriting, SelectedPropertiesNode selectedProperties, ODataUri odataUri, bool isUndeclared)
	{
		return new JsonLightResourceScope(resource, GetResourceSerializationInfo(resource), navigationSource, resourceType, skipWriting, jsonLightOutputContext.MessageWriterSettings, selectedProperties, odataUri, isUndeclared);
	}

	protected override NestedResourceInfoScope CreateNestedResourceInfoScope(WriterState writerState, ODataNestedResourceInfo navLink, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, bool skipWriting, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
	{
		return new JsonLightNestedResourceInfoScope(writerState, navLink, navigationSource, resourceType, skipWriting, selectedProperties, odataUri);
	}

	private void InnerPrepareResourceForWriteStart(ODataResource resource, ODataResourceTypeContext typeContext, SelectedPropertiesNode selectedProperties)
	{
		ResourceScope resourceScope = (ResourceScope)base.CurrentScope;
		ODataResourceMetadataBuilder oDataResourceMetadataBuilder = jsonLightOutputContext.MetadataLevel.CreateResourceMetadataBuilder(resource, typeContext, resourceScope.SerializationInfo, resourceScope.ResourceType, selectedProperties, jsonLightOutputContext.WritingResponse, jsonLightOutputContext.ODataSimplifiedOptions.EnableWritingKeyAsSegment, resourceScope.ODataUri);
		if (oDataResourceMetadataBuilder != null)
		{
			oDataResourceMetadataBuilder.NameAsProperty = ((base.BelongingNestedResourceInfo != null) ? base.BelongingNestedResourceInfo.Name : null);
			oDataResourceMetadataBuilder.IsFromCollection = base.BelongingNestedResourceInfo != null && base.BelongingNestedResourceInfo.IsCollection == true;
			if (oDataResourceMetadataBuilder is ODataConventionalResourceMetadataBuilder)
			{
				oDataResourceMetadataBuilder.ParentMetadataBuilder = FindParentResourceMetadataBuilder();
			}
			jsonLightOutputContext.MetadataLevel.InjectMetadataBuilder(resource, oDataResourceMetadataBuilder);
		}
	}

	private ODataResourceMetadataBuilder FindParentResourceMetadataBuilder()
	{
		ResourceScope parentResourceScope = GetParentResourceScope();
		if (parentResourceScope != null && parentResourceScope.Item is ODataResource oDataResource)
		{
			return oDataResource.MetadataBuilder;
		}
		return null;
	}

	private void WriteResourceSetCount(ODataResourceSet resourceSet, string propertyName)
	{
		long? count = resourceSet.Count;
		if (count.HasValue)
		{
			if (propertyName == null)
			{
				odataAnnotationWriter.WriteInstanceAnnotationName("odata.count");
			}
			else
			{
				odataAnnotationWriter.WritePropertyAnnotationName(propertyName, "odata.count");
			}
			jsonWriter.WriteValue(count.Value);
		}
	}

	private void WriteResourceSetNextLink(ODataResourceSet resourceSet, string propertyName)
	{
		Uri nextPageLink = resourceSet.NextPageLink;
		if (nextPageLink != null && !CurrentResourceSetScope.NextPageLinkWritten)
		{
			if (propertyName == null)
			{
				odataAnnotationWriter.WriteInstanceAnnotationName("odata.nextLink");
			}
			else
			{
				odataAnnotationWriter.WritePropertyAnnotationName(propertyName, "odata.nextLink");
			}
			jsonWriter.WriteValue(jsonLightResourceSerializer.UriToString(nextPageLink));
			CurrentResourceSetScope.NextPageLinkWritten = true;
		}
	}

	private void WriteResourceSetDeltaLink(ODataResourceSet resourceSet)
	{
		Uri deltaLink = resourceSet.DeltaLink;
		if (deltaLink != null && !CurrentResourceSetScope.DeltaLinkWritten)
		{
			odataAnnotationWriter.WriteInstanceAnnotationName("odata.deltaLink");
			jsonWriter.WriteValue(jsonLightResourceSerializer.UriToString(deltaLink));
			CurrentResourceSetScope.DeltaLinkWritten = true;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "An instance field is used in a debug assert.")]
	private void ValidateNoCustomInstanceAnnotationsForExpandedResourceSet(ODataResourceSet resourceSet)
	{
		if (resourceSet.InstanceAnnotations.Count > 0)
		{
			throw new ODataException(Strings.ODataJsonLightWriter_InstanceAnnotationNotSupportedOnExpandedResourceSet);
		}
	}
}
