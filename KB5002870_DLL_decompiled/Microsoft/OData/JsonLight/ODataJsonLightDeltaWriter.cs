using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.OData.Edm;
using Microsoft.OData.Evaluation;
using Microsoft.OData.Json;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightDeltaWriter : ODataDeltaWriter, IODataOutputInStreamErrorListener
{
	private enum WriterState
	{
		Start,
		DeltaResource,
		DeltaDeletedEntry,
		DeltaResourceSet,
		DeltaLink,
		DeltaDeletedLink,
		NestedResource,
		Completed,
		Error
	}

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

	private class Scope
	{
		private readonly WriterState state;

		private readonly ODataItem item;

		private readonly SelectedPropertiesNode selectedProperties;

		private readonly ODataUri odataUri;

		public IEdmStructuredType ResourceType { get; set; }

		public WriterState State => state;

		public ODataItem Item => item;

		public IEdmNavigationSource NavigationSource { get; private set; }

		public SelectedPropertiesNode SelectedProperties => selectedProperties;

		public ODataUri ODataUri => odataUri;

		public Scope(WriterState state, ODataItem item, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
		{
			this.state = state;
			this.item = item;
			ResourceType = resourceType;
			NavigationSource = navigationSource;
			this.selectedProperties = selectedProperties;
			this.odataUri = odataUri;
		}
	}

	private abstract class DeltaResourceScope : Scope
	{
		private readonly IDuplicatePropertyNameChecker duplicatePropertyNameChecker;

		private readonly ODataResourceSerializationInfo serializationInfo;

		private ODataResourceTypeContext typeContext;

		private InstanceAnnotationWriteTracker instanceAnnotationWriteTracker;

		public IEdmStructuredType ResourceTypeFromMetadata { get; set; }

		public ODataResourceSerializationInfo SerializationInfo => serializationInfo;

		public IDuplicatePropertyNameChecker DuplicatePropertyNameChecker => duplicatePropertyNameChecker;

		public InstanceAnnotationWriteTracker InstanceAnnotationWriteTracker
		{
			get
			{
				if (instanceAnnotationWriteTracker == null)
				{
					instanceAnnotationWriteTracker = new InstanceAnnotationWriteTracker();
				}
				return instanceAnnotationWriteTracker;
			}
		}

		protected DeltaResourceScope(WriterState state, ODataItem resource, ODataResourceSerializationInfo serializationInfo, IEdmNavigationSource navigationSource, IEdmEntityType entityType, ODataMessageWriterSettings writerSettings, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
			: base(state, resource, navigationSource, (IEdmStructuredType)(object)entityType, selectedProperties, odataUri)
		{
			duplicatePropertyNameChecker = writerSettings.Validator.CreateDuplicatePropertyNameChecker();
			this.serializationInfo = serializationInfo;
		}

		public ODataResourceTypeContext GetOrCreateTypeContext(bool writingResponse = true)
		{
			if (typeContext == null)
			{
				typeContext = ODataResourceTypeContext.Create(serializationInfo, base.NavigationSource, EdmTypeWriterResolver.Instance.GetElementType(base.NavigationSource), ResourceTypeFromMetadata ?? base.ResourceType, writingResponse);
			}
			return typeContext;
		}
	}

	private abstract class DeltaResourceSetScope : Scope
	{
		private readonly ODataDeltaResourceSetSerializationInfo serializationInfo;

		private InstanceAnnotationWriteTracker instanceAnnotationWriteTracker;

		private ODataResourceTypeContext typeContext;

		public InstanceAnnotationWriteTracker InstanceAnnotationWriteTracker
		{
			get
			{
				if (instanceAnnotationWriteTracker == null)
				{
					instanceAnnotationWriteTracker = new InstanceAnnotationWriteTracker();
				}
				return instanceAnnotationWriteTracker;
			}
		}

		public ODataContextUrlInfo ContextUriInfo { get; set; }

		protected DeltaResourceSetScope(ODataItem item, IEdmNavigationSource navigationSource, IEdmEntityType resourceType, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
			: base(WriterState.DeltaResourceSet, item, navigationSource, (IEdmStructuredType)(object)resourceType, selectedProperties, odataUri)
		{
			ODataDeltaResourceSet oDataDeltaResourceSet = item as ODataDeltaResourceSet;
			serializationInfo = oDataDeltaResourceSet.SerializationInfo;
		}

		public ODataResourceTypeContext GetOrCreateTypeContext(bool writingResponse = true)
		{
			if (typeContext == null)
			{
				typeContext = ODataResourceTypeContext.Create(DeltaConverter.ToResourceSerializationInfo(serializationInfo), base.NavigationSource, EdmTypeWriterResolver.Instance.GetElementType(base.NavigationSource), base.ResourceType, writingResponse);
			}
			return typeContext;
		}
	}

	private abstract class DeltaLinkScope : Scope
	{
		private readonly ODataResourceSerializationInfo serializationInfo;

		private readonly EdmEntityType fakeEntityType = new EdmEntityType("MyNS", "Fake");

		private ODataResourceTypeContext typeContext;

		protected DeltaLinkScope(WriterState state, ODataItem link, ODataDeltaSerializationInfo serializationInfo, IEdmNavigationSource navigationSource, IEdmEntityType entityType, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
			: base(state, link, navigationSource, (IEdmStructuredType)(object)entityType, selectedProperties, odataUri)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Expected O, but got Unknown
			this.serializationInfo = DeltaConverter.ToResourceSerializationInfo(serializationInfo);
		}

		public ODataResourceTypeContext GetOrCreateTypeContext(bool writingResponse = true)
		{
			if (typeContext == null)
			{
				typeContext = ODataResourceTypeContext.Create(serializationInfo, base.NavigationSource, EdmTypeWriterResolver.Instance.GetElementType(base.NavigationSource), (IEdmStructuredType)(object)fakeEntityType, writingResponse);
			}
			return typeContext;
		}
	}

	private abstract class NestedResourceInfoScope : Scope
	{
		protected NestedResourceInfoScope(ODataItem nestedResourceInfo, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
			: base(WriterState.NestedResource, nestedResourceInfo, navigationSource, resourceType, selectedProperties, odataUri)
		{
		}
	}

	private sealed class JsonLightDeltaResourceScope : DeltaResourceScope, IODataJsonLightWriterResourceState
	{
		private int alreadyWrittenMetadataProperties;

		public ODataResource Resource => (ODataResource)base.Item;

		public bool IsUndeclared => false;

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

		public JsonLightDeltaResourceScope(WriterState state, ODataItem resource, ODataResourceSerializationInfo serializationInfo, IEdmNavigationSource navigationSource, IEdmEntityType entityType, ODataMessageWriterSettings writerSettings, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
			: base(state, resource, serializationInfo, navigationSource, entityType, writerSettings, selectedProperties, odataUri)
		{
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
		private JsonLightExpandedNavigationPropertyWriter jsonLightExpandedNavigationPropertyWriter;

		public JsonLightExpandedNavigationPropertyWriter JsonLightExpandedNavigationPropertyWriter => jsonLightExpandedNavigationPropertyWriter;

		public JsonLightNestedResourceInfoScope(ODataItem nestedResourceInfo, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, SelectedPropertiesNode selectedProperties, ODataUri odataUri, ODataResource parentDeltaResource, ODataJsonLightOutputContext jsonLightOutputContext)
			: base(nestedResourceInfo, navigationSource, resourceType, selectedProperties, odataUri)
		{
			jsonLightExpandedNavigationPropertyWriter = new JsonLightExpandedNavigationPropertyWriter(navigationSource, resourceType, parentDeltaResource, jsonLightOutputContext);
		}
	}

	private sealed class JsonLightDeltaResourceSetScope : DeltaResourceSetScope
	{
		public bool NextPageLinkWritten { get; set; }

		public bool DeltaLinkWritten { get; set; }

		public JsonLightDeltaResourceSetScope(ODataItem resourceSet, IEdmNavigationSource navigationSource, IEdmEntityType resourceType, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
			: base(resourceSet, navigationSource, resourceType, selectedProperties, odataUri)
		{
		}
	}

	private sealed class JsonLightDeltaLinkScope : DeltaLinkScope
	{
		public JsonLightDeltaLinkScope(WriterState state, ODataItem link, ODataDeltaSerializationInfo serializationInfo, IEdmNavigationSource navigationSource, IEdmEntityType entityType, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
			: base(state, link, serializationInfo, navigationSource, entityType, selectedProperties, odataUri)
		{
		}
	}

	private sealed class ScopeStack
	{
		private readonly Stack<Scope> scopes = new Stack<Scope>();

		public int Count => scopes.Count;

		public void Push(Scope scope)
		{
			scopes.Push(scope);
		}

		public Scope Pop()
		{
			return scopes.Pop();
		}

		public Scope Peek()
		{
			return scopes.Peek();
		}
	}

	private static class DeltaConverter
	{
		public static ODataResourceSerializationInfo ToResourceSerializationInfo(ODataDeltaSerializationInfo serializationInfo)
		{
			if (serializationInfo == null)
			{
				return null;
			}
			ODataResourceSerializationInfo oDataResourceSerializationInfo = new ODataResourceSerializationInfo();
			oDataResourceSerializationInfo.NavigationSourceName = serializationInfo.NavigationSourceName;
			oDataResourceSerializationInfo.NavigationSourceKind = (EdmNavigationSourceKind)1;
			oDataResourceSerializationInfo.NavigationSourceEntityTypeName = "null";
			oDataResourceSerializationInfo.ExpectedTypeName = "null";
			return oDataResourceSerializationInfo;
		}

		public static ODataResourceSerializationInfo ToResourceSerializationInfo(ODataDeltaResourceSetSerializationInfo serializationInfo)
		{
			if (serializationInfo == null)
			{
				return null;
			}
			ODataResourceSerializationInfo oDataResourceSerializationInfo = new ODataResourceSerializationInfo();
			oDataResourceSerializationInfo.NavigationSourceName = serializationInfo.EntitySetName;
			oDataResourceSerializationInfo.NavigationSourceKind = (EdmNavigationSourceKind)1;
			oDataResourceSerializationInfo.NavigationSourceEntityTypeName = serializationInfo.EntityTypeName;
			oDataResourceSerializationInfo.ExpectedTypeName = serializationInfo.ExpectedTypeName;
			return oDataResourceSerializationInfo;
		}

		public static ODataDeltaSerializationInfo ToDeltaSerializationInfo(ODataDeltaResourceSetSerializationInfo serializationInfo)
		{
			if (serializationInfo == null)
			{
				return null;
			}
			ODataDeltaSerializationInfo oDataDeltaSerializationInfo = new ODataDeltaSerializationInfo();
			oDataDeltaSerializationInfo.NavigationSourceName = serializationInfo.EntitySetName;
			return oDataDeltaSerializationInfo;
		}

		public static ODataResourceSet ToODataResourceSet(ODataDeltaResourceSet deltaResourceSet)
		{
			ODataResourceSet oDataResourceSet = Clone(deltaResourceSet);
			oDataResourceSet.SetSerializationInfo(ToResourceSerializationInfo(deltaResourceSet.SerializationInfo));
			return oDataResourceSet;
		}

		private static ODataResourceSet Clone(ODataResourceSetBase resourceSetBase)
		{
			ODataResourceSet oDataResourceSet = new ODataResourceSet();
			oDataResourceSet.Count = resourceSetBase.Count;
			oDataResourceSet.DeltaLink = resourceSetBase.DeltaLink;
			oDataResourceSet.Id = resourceSetBase.Id;
			oDataResourceSet.InstanceAnnotations = resourceSetBase.InstanceAnnotations;
			oDataResourceSet.NextPageLink = resourceSetBase.NextPageLink;
			return oDataResourceSet;
		}
	}

	private sealed class JsonLightExpandedNavigationPropertyWriter
	{
		private readonly ODataWriter resourceWriter;

		private readonly ODataResource parentDeltaResource;

		private int currentResourceDepth;

		public JsonLightExpandedNavigationPropertyWriter(IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, ODataResource parentDeltaResource, ODataJsonLightOutputContext jsonLightOutputContext)
		{
			this.parentDeltaResource = parentDeltaResource;
			resourceWriter = new ODataJsonLightWriter(jsonLightOutputContext, navigationSource, resourceType, writingResourceSet: false, writingParameter: false, writingDelta: true);
		}

		public void WriteStart(ODataResource resource)
		{
			IncreaseResourceDepth();
			resourceWriter.WriteStart(resource);
		}

		public void WriteStart(ODataResourceSet resourceSet)
		{
			IncreaseResourceDepth();
			resourceWriter.WriteStart(resourceSet);
		}

		public void WriteStart(ODataNestedResourceInfo nestedResourceInfo)
		{
			IncreaseResourceDepth();
			resourceWriter.WriteStart(nestedResourceInfo);
		}

		public bool WriteEnd()
		{
			resourceWriter.WriteEnd();
			return DecreaseResourceDepth();
		}

		private void IncreaseResourceDepth()
		{
			if (currentResourceDepth == 0)
			{
				resourceWriter.WriteStart(parentDeltaResource);
			}
			currentResourceDepth++;
		}

		private bool DecreaseResourceDepth()
		{
			currentResourceDepth--;
			if (currentResourceDepth == 0)
			{
				resourceWriter.WriteEnd();
				return true;
			}
			return false;
		}
	}

	private readonly ODataJsonLightOutputContext jsonLightOutputContext;

	private readonly ODataJsonLightResourceSerializer jsonLightResourceSerializer;

	private readonly ScopeStack scopes = new ScopeStack();

	private readonly JsonLightODataAnnotationWriter odataAnnotationWriter;

	private readonly IJsonWriter jsonWriter;

	public IEdmNavigationSource NavigationSource { get; set; }

	public IEdmEntityType EntityType { get; set; }

	private Scope CurrentScope => scopes.Peek();

	private WriterState State => CurrentScope.State;

	private JsonLightDeltaResourceSetScope CurrentDeltaResourceSetScope => CurrentScope as JsonLightDeltaResourceSetScope;

	private JsonLightDeltaResourceScope CurrentDeltaResourceScope => CurrentScope as JsonLightDeltaResourceScope;

	private JsonLightDeltaLinkScope CurrentDeltaLinkScope => CurrentScope as JsonLightDeltaLinkScope;

	private JsonLightNestedResourceInfoScope CurrentExpandedNavigationPropertyScope => CurrentScope as JsonLightNestedResourceInfoScope;

	private bool IsTopLevel => scopes.Count == 2;

	private IEdmStructuredType DeltaResourceType => CurrentScope.ResourceType;

	private IDuplicatePropertyNameChecker DuplicatePropertyNameChecker
	{
		get
		{
			switch (State)
			{
			case WriterState.DeltaResource:
			case WriterState.DeltaDeletedEntry:
				return CurrentDeltaResourceScope.DuplicatePropertyNameChecker;
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataWriterCore_PropertyAndAnnotationCollector));
			}
		}
	}

	public ODataJsonLightDeltaWriter(ODataJsonLightOutputContext jsonLightOutputContext, IEdmNavigationSource navigationSource, IEdmEntityType entityType)
	{
		this.jsonLightOutputContext = jsonLightOutputContext;
		jsonLightResourceSerializer = new ODataJsonLightResourceSerializer(this.jsonLightOutputContext);
		NavigationSource = navigationSource;
		EntityType = entityType;
		if (navigationSource != null && entityType == null)
		{
			entityType = this.jsonLightOutputContext.EdmTypeResolver.GetElementType(navigationSource);
		}
		ODataUri odataUri = this.jsonLightOutputContext.MessageWriterSettings.ODataUri.Clone();
		scopes.Push(new Scope(WriterState.Start, null, navigationSource, (IEdmStructuredType)(object)entityType, this.jsonLightOutputContext.MessageWriterSettings.SelectedProperties, odataUri));
		jsonWriter = jsonLightOutputContext.JsonWriter;
		odataAnnotationWriter = new JsonLightODataAnnotationWriter(jsonWriter, this.jsonLightOutputContext.ODataSimplifiedOptions.EnableWritingODataAnnotationWithoutPrefix);
	}

	public override void WriteStart(ODataDeltaResourceSet deltaResourceSet)
	{
		VerifyCanWriteStartDeltaResourceSet(synchronousCall: true, deltaResourceSet);
		WriteStartDeltaResourceSetImplementation(deltaResourceSet);
	}

	public override Task WriteStartAsync(ODataDeltaResourceSet deltaResourceSet)
	{
		VerifyCanWriteStartDeltaResourceSet(synchronousCall: false, deltaResourceSet);
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			WriteStartDeltaResourceSetImplementation(deltaResourceSet);
		});
	}

	public override void WriteEnd()
	{
		VerifyCanWriteEnd(synchronousCall: true);
		WriteEndImplementation();
		if (CurrentScope.State == WriterState.Completed)
		{
			Flush();
		}
	}

	public override Task WriteEndAsync()
	{
		VerifyCanWriteEnd(synchronousCall: false);
		return TaskUtils.GetTaskForSynchronousOperation(WriteEndImplementation).FollowOnSuccessWithTask((Task task) => (CurrentScope.State == WriterState.Completed) ? FlushAsync() : TaskUtils.CompletedTask);
	}

	public override void WriteStart(ODataNestedResourceInfo nestedResourceInfo)
	{
		VerifyCanWriteNestedResourceInfo(synchronousCall: true, nestedResourceInfo);
		WriteStartNestedResourceInfoImplementation(nestedResourceInfo);
	}

	public override Task WriteStartAsync(ODataNestedResourceInfo nestedResourceInfo)
	{
		VerifyCanWriteNestedResourceInfo(synchronousCall: false, nestedResourceInfo);
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			WriteStartNestedResourceInfoImplementation(nestedResourceInfo);
		});
	}

	public override void WriteStart(ODataResourceSet expandedResourceSet)
	{
		VerifyCanWriteExpandedResourceSet(synchronousCall: true, expandedResourceSet);
		WriteStartExpandedResourceSetImplementation(expandedResourceSet);
	}

	public override Task WriteStartAsync(ODataResourceSet expandedResourceSet)
	{
		VerifyCanWriteExpandedResourceSet(synchronousCall: false, expandedResourceSet);
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			WriteStartExpandedResourceSetImplementation(expandedResourceSet);
		});
	}

	public override void WriteStart(ODataResource deltaResource)
	{
		VerifyCanWriteResource(synchronousCall: true, deltaResource);
		WriteStartDeltaResourceImplementation(deltaResource);
	}

	public override Task WriteStartAsync(ODataResource deltaResource)
	{
		VerifyCanWriteResource(synchronousCall: false, deltaResource);
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			WriteStartDeltaResourceImplementation(deltaResource);
		});
	}

	public override void WriteDeltaDeletedEntry(ODataDeltaDeletedEntry deltaDeletedEntry)
	{
		VerifyCanWriteResource(synchronousCall: true, deltaDeletedEntry);
		WriteStartDeltaResourceImplementation(deltaDeletedEntry);
		WriteEnd();
	}

	public override Task WriteDeltaDeletedEntryAsync(ODataDeltaDeletedEntry deltaDeletedEntry)
	{
		VerifyCanWriteResource(synchronousCall: false, deltaDeletedEntry);
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			WriteStartDeltaResourceImplementation(deltaDeletedEntry);
			WriteEnd();
		});
	}

	public override void WriteDeltaLink(ODataDeltaLink deltaLink)
	{
		VerifyCanWriteLink(synchronousCall: true, deltaLink);
		WriteStartDeltaLinkImplementation(deltaLink);
		WriteEnd();
	}

	public override Task WriteDeltaLinkAsync(ODataDeltaLink deltaLink)
	{
		VerifyCanWriteLink(synchronousCall: false, deltaLink);
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			WriteStartDeltaLinkImplementation(deltaLink);
			WriteEnd();
		});
	}

	public override void WriteDeltaDeletedLink(ODataDeltaDeletedLink deltaDeletedLink)
	{
		VerifyCanWriteLink(synchronousCall: true, deltaDeletedLink);
		WriteStartDeltaLinkImplementation(deltaDeletedLink);
		WriteEnd();
	}

	public override Task WriteDeltaDeletedLinkAsync(ODataDeltaDeletedLink deltaDeletedLink)
	{
		VerifyCanWriteLink(synchronousCall: false, deltaDeletedLink);
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			WriteStartDeltaLinkImplementation(deltaDeletedLink);
			WriteEnd();
		});
	}

	public override void Flush()
	{
		jsonLightOutputContext.Flush();
	}

	public override Task FlushAsync()
	{
		return jsonLightOutputContext.FlushAsync();
	}

	void IODataOutputInStreamErrorListener.OnInStreamError()
	{
		VerifyNotDisposed();
		if (State == WriterState.Completed)
		{
			throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromCompleted(State.ToString(), WriterState.Error.ToString()));
		}
		StartPayloadInStartState();
		EnterScope(WriterState.Error, CurrentScope.Item);
	}

	private void VerifyNotDisposed()
	{
		jsonLightOutputContext.VerifyNotDisposed();
	}

	private void VerifyCallAllowed(bool synchronousCall)
	{
		if (synchronousCall)
		{
			if (!jsonLightOutputContext.Synchronous)
			{
				throw new ODataException(Strings.ODataWriterCore_SyncCallOnAsyncWriter);
			}
		}
		else if (jsonLightOutputContext.Synchronous)
		{
			throw new ODataException(Strings.ODataWriterCore_AsyncCallOnSyncWriter);
		}
	}

	private void VerifyCanWriteStartDeltaResourceSet(bool synchronousCall, ODataDeltaResourceSet deltaResourceSet)
	{
		ExceptionUtils.CheckArgumentNotNull(deltaResourceSet, "deltaResourceSet");
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
		StartPayloadInStartState();
	}

	private void VerifyCanWriteNestedResourceInfo(bool synchronousCall, ODataNestedResourceInfo nestedResourceInfo)
	{
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
		ExceptionUtils.CheckArgumentNotNull(nestedResourceInfo, "nestedResourceInfo");
	}

	private void VerifyCanWriteExpandedResourceSet(bool synchronousCall, ODataResourceSet expandedResourceSet)
	{
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
		ExceptionUtils.CheckArgumentNotNull(expandedResourceSet, "expandedResourceSet");
	}

	private void VerifyCanWriteResource(bool synchronousCall, ODataItem resource)
	{
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
		ExceptionUtils.CheckArgumentNotNull(resource, "resource");
	}

	private void VerifyCanWriteLink(bool synchronousCall, ODataDeltaLink deltaLink)
	{
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
		ExceptionUtils.CheckArgumentNotNull(deltaLink, "delta link");
	}

	private void VerifyCanWriteLink(bool synchronousCall, ODataDeltaDeletedLink deltaDeletedLink)
	{
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
		ExceptionUtils.CheckArgumentNotNull(deltaDeletedLink, "delta deleted link");
	}

	private void VerifyCanWriteEnd(bool synchronousCall)
	{
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
	}

	private void ValidateTransition(WriterState newState)
	{
		if (!IsErrorState(State) && IsErrorState(newState))
		{
			return;
		}
		if (State != WriterState.DeltaResource && newState == WriterState.NestedResource)
		{
			throw new ODataException(Strings.ODataJsonLightDeltaWriter_InvalidTransitionToNestedResource(State.ToString(), newState.ToString()));
		}
		switch (State)
		{
		case WriterState.Start:
			if (newState != WriterState.DeltaResourceSet)
			{
				throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromStart(State.ToString(), newState.ToString()));
			}
			break;
		case WriterState.DeltaResource:
		case WriterState.DeltaDeletedEntry:
		case WriterState.DeltaLink:
		case WriterState.DeltaDeletedLink:
			if (CurrentScope.Item == null)
			{
				throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromNullResource(State.ToString(), newState.ToString()));
			}
			break;
		case WriterState.DeltaResourceSet:
			if (newState != WriterState.DeltaResource && newState != WriterState.DeltaDeletedEntry && newState != WriterState.DeltaLink && newState != WriterState.DeltaDeletedLink)
			{
				throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromResourceSet(State.ToString(), newState.ToString()));
			}
			break;
		case WriterState.NestedResource:
			throw new ODataException(Strings.ODataJsonLightDeltaWriter_InvalidTransitionFromNestedResource(State.ToString(), newState.ToString()));
		case WriterState.Completed:
			throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromCompleted(State.ToString(), newState.ToString()));
		case WriterState.Error:
			if (newState != WriterState.Error)
			{
				throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromError(State.ToString(), newState.ToString()));
			}
			break;
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataWriterCore_ValidateTransition_UnreachableCodePath));
		}
	}

	private void ValidateEntryMediaResource(ODataResource resource, IEdmEntityType entityType)
	{
		if (!(jsonLightOutputContext.MetadataLevel is JsonNoMetadataLevel))
		{
			jsonLightOutputContext.WriterValidator.ValidateMetadataResource(resource, entityType);
		}
	}

	private void WriteStartDeltaResourceSetImplementation(ODataDeltaResourceSet resourceSet)
	{
		EnterScope(WriterState.DeltaResourceSet, resourceSet);
		InterceptException(delegate
		{
			StartDeltaResourceSet(resourceSet);
		});
	}

	private void WriteStartNestedResourceInfoImplementation(ODataNestedResourceInfo nestedResourceInfo)
	{
		if (!IsNestedResourceState(State))
		{
			EnterScope(WriterState.NestedResource, nestedResourceInfo);
		}
		InterceptException(delegate
		{
			CurrentExpandedNavigationPropertyScope.JsonLightExpandedNavigationPropertyWriter.WriteStart(nestedResourceInfo);
		});
	}

	private void WriteStartExpandedResourceSetImplementation(ODataResourceSet expandedResourceSet)
	{
		if (!IsNestedResourceState(State))
		{
			throw new ODataException(Strings.ODataJsonLightDeltaWriter_WriteStartExpandedResourceSetCalledInInvalidState(State.ToString()));
		}
		InterceptException(delegate
		{
			CurrentExpandedNavigationPropertyScope.JsonLightExpandedNavigationPropertyWriter.WriteStart(expandedResourceSet);
		});
	}

	private void WriteStartDeltaResourceImplementation(ODataResource resource)
	{
		if (IsNestedResourceState(State))
		{
			InterceptException(delegate
			{
				CurrentExpandedNavigationPropertyScope.JsonLightExpandedNavigationPropertyWriter.WriteStart(resource);
			});
			return;
		}
		StartPayloadInStartState();
		EnterScope(WriterState.DeltaResource, resource);
		InterceptException(delegate
		{
			PreStartDeltaResource(resource);
			StartDeltaResource(resource);
		});
	}

	private void WriteStartDeltaResourceImplementation(ODataDeltaDeletedEntry resource)
	{
		StartPayloadInStartState();
		EnterScope(WriterState.DeltaDeletedEntry, resource);
		InterceptException(delegate
		{
			StartDeltaDeletedEntry(resource);
		});
	}

	private void ResolveEntityType(ODataResource resource)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		DeltaResourceScope currentDeltaResourceScope = CurrentDeltaResourceScope;
		IEdmEntityType val = null;
		if (resource.SerializationInfo != null && jsonLightOutputContext.Model != null && (object)jsonLightOutputContext.Model != EdmCoreModel.Instance && (int)resource.SerializationInfo.NavigationSourceKind == 1)
		{
			IEdmEntitySet val2 = ExtensionMethods.FindDeclaredEntitySet(jsonLightOutputContext.Model, resource.SerializationInfo.NavigationSourceName);
			if (val2 != null)
			{
				val = ExtensionMethods.EntityType((IEdmNavigationSource)(object)val2);
			}
		}
		IEdmEntityType val3 = null;
		if (!string.IsNullOrEmpty(resource.TypeName) && jsonLightOutputContext.Model != null && (object)jsonLightOutputContext.Model != EdmCoreModel.Instance)
		{
			IEdmType obj = TypeNameOracle.ResolveAndValidateTypeName(jsonLightOutputContext.Model, resource.TypeName, (EdmTypeKind)2, true, jsonLightOutputContext.WriterValidator);
			val3 = (IEdmEntityType)(object)((obj is IEdmEntityType) ? obj : null);
		}
		IEdmEntityType val4 = (IEdmEntityType)(object)(currentDeltaResourceScope.ResourceTypeFromMetadata = (IEdmStructuredType)/*isinst with value type is only supported in some contexts*/);
		if (val3 != null)
		{
			currentDeltaResourceScope.ResourceType = (IEdmStructuredType)(object)val3;
		}
		else if (val != null)
		{
			currentDeltaResourceScope.ResourceType = (IEdmStructuredType)(object)val;
		}
		else if (val4 != null)
		{
			currentDeltaResourceScope.ResourceType = (IEdmStructuredType)(object)val4;
		}
		else
		{
			currentDeltaResourceScope.ResourceType = null;
		}
	}

	private void PreStartDeltaResource(ODataResource resource)
	{
		ResolveEntityType(resource);
		PrepareResourceForWriteStart(resource);
		IEdmStructuredType resourceType = CurrentDeltaResourceScope.ResourceType;
		ValidateEntryMediaResource(resource, (IEdmEntityType)(object)((resourceType is IEdmEntityType) ? resourceType : null));
	}

	private void PrepareResourceForWriteStart(ODataResource resource)
	{
		DeltaResourceScope currentDeltaResourceScope = CurrentDeltaResourceScope;
		ODataResourceMetadataBuilder builder = jsonLightOutputContext.MetadataLevel.CreateResourceMetadataBuilder(resource, currentDeltaResourceScope.GetOrCreateTypeContext(), currentDeltaResourceScope.SerializationInfo, currentDeltaResourceScope.ResourceType, currentDeltaResourceScope.SelectedProperties, isResponse: true, jsonLightOutputContext.ODataSimplifiedOptions.EnableWritingKeyAsSegment, jsonLightOutputContext.MessageWriterSettings.ODataUri);
		jsonLightOutputContext.MetadataLevel.InjectMetadataBuilder(resource, builder);
	}

	private void WriteStartDeltaLinkImplementation(ODataDeltaLink deltaLink)
	{
		EnterScope(WriterState.DeltaLink, deltaLink);
		StartDeltaLink(deltaLink);
	}

	private void WriteStartDeltaLinkImplementation(ODataDeltaDeletedLink deltaDeletedLink)
	{
		EnterScope(WriterState.DeltaDeletedLink, deltaDeletedLink);
		StartDeltaLink(deltaDeletedLink);
	}

	private void WriteEndImplementation()
	{
		if (State == WriterState.NestedResource)
		{
			if (CurrentExpandedNavigationPropertyScope.JsonLightExpandedNavigationPropertyWriter.WriteEnd())
			{
				LeaveScope();
			}
			return;
		}
		InterceptException(delegate
		{
			Scope currentScope = CurrentScope;
			switch (currentScope.State)
			{
			case WriterState.DeltaResource:
				_ = (ODataResource)currentScope.Item;
				EndDeltaResource();
				break;
			case WriterState.DeltaDeletedEntry:
				_ = (ODataDeltaDeletedEntry)currentScope.Item;
				EndDeltaResource();
				break;
			case WriterState.DeltaResourceSet:
			{
				ODataDeltaResourceSet oDataDeltaResourceSet = (ODataDeltaResourceSet)currentScope.Item;
				WriterValidationUtils.ValidateResourceSetAtEnd(DeltaConverter.ToODataResourceSet(oDataDeltaResourceSet), writingRequest: false);
				EndDeltaResourceSet(oDataDeltaResourceSet);
				break;
			}
			case WriterState.DeltaLink:
			case WriterState.DeltaDeletedLink:
				EndDeltaLink();
				break;
			case WriterState.Start:
			case WriterState.Completed:
			case WriterState.Error:
				throw new ODataException(Strings.ODataWriterCore_WriteEndCalledInInvalidState(currentScope.State.ToString()));
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataWriterCore_WriteEnd_UnreachableCodePath));
			}
			LeaveScope();
		});
	}

	private void WriteDeltaResourceSetCount(ODataDeltaResourceSet resourceSet)
	{
		long? count = resourceSet.Count;
		if (count.HasValue)
		{
			odataAnnotationWriter.WriteInstanceAnnotationName("odata.count");
			jsonWriter.WriteValue(count.Value);
		}
	}

	private void WriteDeltaResourceSetNextLink(ODataDeltaResourceSet resourceSet)
	{
		Uri nextPageLink = resourceSet.NextPageLink;
		if (nextPageLink != null && !CurrentDeltaResourceSetScope.NextPageLinkWritten)
		{
			odataAnnotationWriter.WriteInstanceAnnotationName("odata.nextLink");
			jsonWriter.WriteValue(jsonLightResourceSerializer.UriToString(nextPageLink));
			CurrentDeltaResourceSetScope.NextPageLinkWritten = true;
		}
	}

	private void WriteDeltaResourceSetDeltaLink(ODataDeltaResourceSet resourceSet)
	{
		Uri deltaLink = resourceSet.DeltaLink;
		if (deltaLink != null && !CurrentDeltaResourceSetScope.DeltaLinkWritten)
		{
			odataAnnotationWriter.WriteInstanceAnnotationName("odata.deltaLink");
			jsonWriter.WriteValue(jsonLightResourceSerializer.UriToString(deltaLink));
			CurrentDeltaResourceSetScope.DeltaLinkWritten = true;
		}
	}

	private void WriteDeltaResourceSetContextUri()
	{
		CurrentDeltaResourceSetScope.ContextUriInfo = jsonLightResourceSerializer.WriteDeltaContextUri(CurrentDeltaResourceSetScope.GetOrCreateTypeContext(), ODataDeltaKind.ResourceSet);
	}

	private void WriteDeltaResourceSetInstanceAnnotations(ODataDeltaResourceSet resourceSet)
	{
		jsonLightResourceSerializer.InstanceAnnotationWriter.WriteInstanceAnnotations(resourceSet.InstanceAnnotations, CurrentDeltaResourceSetScope.InstanceAnnotationWriteTracker);
	}

	private void WriteDeltaResourceSetValueStart()
	{
		jsonWriter.WriteValuePropertyName();
		jsonWriter.StartArrayScope();
	}

	private void WriteDeltaResourceId(ODataDeltaDeletedEntry resource)
	{
		jsonWriter.WriteName("id");
		jsonWriter.WriteValue(resource.Id);
	}

	private void WriteDeltaResourceReason(ODataDeltaDeletedEntry resource)
	{
		if (resource.Reason.HasValue)
		{
			jsonWriter.WriteName("reason");
			switch (resource.Reason.Value)
			{
			case DeltaDeletedEntryReason.Deleted:
				jsonWriter.WriteValue("deleted");
				break;
			case DeltaDeletedEntryReason.Changed:
				jsonWriter.WriteValue("changed");
				break;
			}
		}
	}

	private void WriteDeltaResourceContextUri(ODataDeltaKind kind)
	{
		jsonLightResourceSerializer.WriteDeltaContextUri(CurrentDeltaResourceScope.GetOrCreateTypeContext(), kind, GetParentDeltaResourceSetScope().ContextUriInfo);
	}

	private void WriteDeltaResourceStartMetadata()
	{
		jsonLightResourceSerializer.WriteResourceStartMetadataProperties(CurrentDeltaResourceScope);
		jsonLightResourceSerializer.WriteResourceMetadataProperties(CurrentDeltaResourceScope);
	}

	private void WriteDeltaResourceEndMetadata()
	{
		jsonLightResourceSerializer.WriteResourceEndMetadataProperties(CurrentDeltaResourceScope, CurrentDeltaResourceScope.DuplicatePropertyNameChecker);
	}

	private void WriteDeltaResourceInstanceAnnotations(ODataResource resource)
	{
		jsonLightResourceSerializer.InstanceAnnotationWriter.WriteInstanceAnnotations(resource.InstanceAnnotations, CurrentDeltaResourceScope.InstanceAnnotationWriteTracker);
	}

	private void WriteDeltaResourceProperties(ODataResource resource)
	{
		jsonLightResourceSerializer.WriteProperties(DeltaResourceType, resource.Properties, isComplexValue: false, DuplicatePropertyNameChecker);
	}

	private void WriteDeltaLinkContextUri(ODataDeltaKind kind)
	{
		jsonLightResourceSerializer.WriteDeltaContextUri(CurrentDeltaLinkScope.GetOrCreateTypeContext(), kind);
	}

	private void WriteDeltaLinkSource(ODataDeltaLinkBase link)
	{
		jsonWriter.WriteName("source");
		jsonWriter.WriteValue(UriUtils.UriToString(link.Source));
	}

	private void WriteDeltaLinkRelationship(ODataDeltaLinkBase link)
	{
		jsonWriter.WriteName("relationship");
		jsonWriter.WriteValue(link.Relationship);
	}

	private void WriteDeltaLinkTarget(ODataDeltaLinkBase link)
	{
		jsonWriter.WriteName("target");
		jsonWriter.WriteValue(UriUtils.UriToString(link.Target));
	}

	private void StartDeltaResourceSet(ODataDeltaResourceSet resourceSet)
	{
		jsonWriter.StartObjectScope();
		WriteDeltaResourceSetContextUri();
		WriteDeltaResourceSetCount(resourceSet);
		WriteDeltaResourceSetNextLink(resourceSet);
		WriteDeltaResourceSetDeltaLink(resourceSet);
		WriteDeltaResourceSetInstanceAnnotations(resourceSet);
		WriteDeltaResourceSetValueStart();
	}

	private void StartDeltaResource(ODataResource resource)
	{
		jsonWriter.StartObjectScope();
		WriteDeltaResourceContextUri(ODataDeltaKind.Resource);
		WriteDeltaResourceStartMetadata();
		WriteDeltaResourceInstanceAnnotations(resource);
		WriteDeltaResourceProperties(resource);
	}

	private void StartDeltaDeletedEntry(ODataDeltaDeletedEntry resource)
	{
		jsonWriter.StartObjectScope();
		WriteDeltaResourceContextUri(ODataDeltaKind.DeletedEntry);
		WriteDeltaResourceId(resource);
		WriteDeltaResourceReason(resource);
	}

	private void StartDeltaLink(ODataDeltaLinkBase link)
	{
		jsonWriter.StartObjectScope();
		if (link is ODataDeltaLink)
		{
			WriteDeltaLinkContextUri(ODataDeltaKind.Link);
		}
		else
		{
			WriteDeltaLinkContextUri(ODataDeltaKind.DeletedLink);
		}
		WriteDeltaLinkSource(link);
		WriteDeltaLinkRelationship(link);
		WriteDeltaLinkTarget(link);
	}

	private void EndDeltaResourceSet(ODataDeltaResourceSet resourceSet)
	{
		jsonWriter.EndArrayScope();
		jsonLightResourceSerializer.InstanceAnnotationWriter.WriteInstanceAnnotations(resourceSet.InstanceAnnotations, CurrentDeltaResourceSetScope.InstanceAnnotationWriteTracker);
		WriteDeltaResourceSetNextLink(resourceSet);
		WriteDeltaResourceSetDeltaLink(resourceSet);
		jsonWriter.EndObjectScope();
	}

	private void EndDeltaResource()
	{
		if (CurrentScope.State == WriterState.DeltaResource)
		{
			WriteDeltaResourceEndMetadata();
		}
		jsonWriter.EndObjectScope();
	}

	private void EndDeltaLink()
	{
		jsonWriter.EndObjectScope();
	}

	private void EnterScope(WriterState newState, ODataItem item)
	{
		InterceptException(delegate
		{
			ValidateTransition(newState);
		});
		Scope currentScope = CurrentScope;
		IEdmNavigationSource navigationSource = null;
		IEdmEntityType resourceType = null;
		SelectedPropertiesNode selectedProperties = currentScope.SelectedProperties;
		ODataUri odataUri = currentScope.ODataUri.Clone();
		if (newState == WriterState.DeltaResource || newState == WriterState.DeltaDeletedEntry || newState == WriterState.DeltaLink || newState == WriterState.DeltaDeletedLink || newState == WriterState.DeltaResourceSet || newState == WriterState.NestedResource)
		{
			navigationSource = currentScope.NavigationSource;
			IEdmStructuredType resourceType2 = currentScope.ResourceType;
			resourceType = (IEdmEntityType)(object)((resourceType2 is IEdmEntityType) ? resourceType2 : null);
		}
		PushScope(newState, item, navigationSource, (IEdmStructuredType)(object)resourceType, selectedProperties, odataUri);
	}

	private void LeaveScope()
	{
		scopes.Pop();
		if (scopes.Count == 1)
		{
			Scope scope = scopes.Pop();
			PushScope(WriterState.Completed, null, scope.NavigationSource, scope.ResourceType, scope.SelectedProperties, scope.ODataUri);
			InterceptException(EndPayload);
		}
	}

	private void PushScope(WriterState state, ODataItem item, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
	{
		IEdmEntityType val = (IEdmEntityType)(object)((resourceType is IEdmEntityType) ? resourceType : null);
		Scope scope;
		switch (state)
		{
		case WriterState.DeltaResource:
			scope = CreateDeltaResourceScope(WriterState.DeltaResource, item, navigationSource, val, selectedProperties, odataUri);
			break;
		case WriterState.DeltaDeletedEntry:
			scope = CreateDeltaResourceScope(WriterState.DeltaDeletedEntry, item, navigationSource, val, selectedProperties, odataUri);
			break;
		case WriterState.DeltaResourceSet:
			scope = CreateDeltaResourceSetScope(item, navigationSource, val, selectedProperties, odataUri);
			break;
		case WriterState.DeltaLink:
			scope = CreateDeltaLinkScope(WriterState.DeltaLink, item, navigationSource, val, selectedProperties, odataUri);
			break;
		case WriterState.DeltaDeletedLink:
			scope = CreateDeltaLinkScope(WriterState.DeltaDeletedLink, item, navigationSource, val, selectedProperties, odataUri);
			break;
		case WriterState.NestedResource:
			scope = CreateNestedResourceScope(item, navigationSource, resourceType, selectedProperties, odataUri);
			break;
		case WriterState.Start:
		case WriterState.Completed:
		case WriterState.Error:
			scope = new Scope(state, item, navigationSource, resourceType, selectedProperties, odataUri);
			break;
		default:
		{
			string message = Strings.General_InternalError(InternalErrorCodes.ODataWriterCore_Scope_Create_UnreachableCodePath);
			throw new ODataException(message);
		}
		}
		scopes.Push(scope);
	}

	private DeltaResourceSetScope GetParentDeltaResourceSetScope()
	{
		ScopeStack scopeStack = new ScopeStack();
		Scope scope = null;
		if (scopes.Count > 0)
		{
			scopeStack.Push(scopes.Pop());
		}
		while (scopes.Count > 0)
		{
			Scope scope2 = scopes.Pop();
			scopeStack.Push(scope2);
			if (scope2 is DeltaResourceSetScope)
			{
				scope = scope2;
				break;
			}
		}
		while (scopeStack.Count > 0)
		{
			Scope scope3 = scopeStack.Pop();
			scopes.Push(scope3);
		}
		return scope as DeltaResourceSetScope;
	}

	private DeltaResourceSetScope CreateDeltaResourceSetScope(ODataItem resourceSet, IEdmNavigationSource navigationSource, IEdmEntityType resourceType, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
	{
		return new JsonLightDeltaResourceSetScope(resourceSet, navigationSource, resourceType, selectedProperties, odataUri);
	}

	private DeltaResourceScope CreateDeltaResourceScope(WriterState state, ODataItem resource, IEdmNavigationSource navigationSource, IEdmEntityType resourceType, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
	{
		return new JsonLightDeltaResourceScope(state, resource, GetResourceSerializationInfo(resource), navigationSource, resourceType, jsonLightOutputContext.MessageWriterSettings, selectedProperties, odataUri);
	}

	private DeltaLinkScope CreateDeltaLinkScope(WriterState state, ODataItem link, IEdmNavigationSource navigationSource, IEdmEntityType entityType, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
	{
		return new JsonLightDeltaLinkScope(state, link, GetLinkSerializationInfo(link), navigationSource, entityType, selectedProperties, odataUri);
	}

	private NestedResourceInfoScope CreateNestedResourceScope(ODataItem nestedResourceInfo, IEdmNavigationSource navigationSource, IEdmStructuredType entityType, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
	{
		return new JsonLightNestedResourceInfoScope(nestedResourceInfo, navigationSource, entityType, selectedProperties, odataUri, CurrentDeltaResourceScope.Resource, jsonLightOutputContext);
	}

	private void StartPayloadInStartState()
	{
		if (State == WriterState.Start)
		{
			InterceptException(StartPayload);
		}
	}

	private void StartPayload()
	{
		jsonLightResourceSerializer.WritePayloadStart();
	}

	private void EndPayload()
	{
		jsonLightResourceSerializer.WritePayloadEnd();
	}

	private void InterceptException(Action action)
	{
		try
		{
			action();
		}
		catch
		{
			if (!IsErrorState(State))
			{
				EnterScope(WriterState.Error, CurrentScope.Item);
			}
			throw;
		}
	}

	private ODataDeltaSerializationInfo GetParentResourceSetSerializationInfo()
	{
		if (CurrentScope is DeltaResourceSetScope deltaResourceSetScope)
		{
			ODataDeltaResourceSet oDataDeltaResourceSet = (ODataDeltaResourceSet)deltaResourceSetScope.Item;
			return DeltaConverter.ToDeltaSerializationInfo(oDataDeltaResourceSet.SerializationInfo);
		}
		return null;
	}

	private ODataResourceSerializationInfo GetResourceSerializationInfo(ODataItem item)
	{
		ODataResourceSerializationInfo oDataResourceSerializationInfo = null;
		if (item is ODataResource oDataResource)
		{
			oDataResourceSerializationInfo = oDataResource.SerializationInfo;
		}
		if (item is ODataDeltaDeletedEntry oDataDeltaDeletedEntry)
		{
			oDataResourceSerializationInfo = DeltaConverter.ToResourceSerializationInfo(oDataDeltaDeletedEntry.SerializationInfo);
		}
		if (oDataResourceSerializationInfo == null)
		{
			oDataResourceSerializationInfo = DeltaConverter.ToResourceSerializationInfo(GetParentResourceSetSerializationInfo());
		}
		return oDataResourceSerializationInfo;
	}

	private ODataDeltaSerializationInfo GetLinkSerializationInfo(ODataItem item)
	{
		ODataDeltaSerializationInfo oDataDeltaSerializationInfo = null;
		if (item is ODataDeltaLink oDataDeltaLink)
		{
			oDataDeltaSerializationInfo = oDataDeltaLink.SerializationInfo;
		}
		if (item is ODataDeltaDeletedLink oDataDeltaDeletedLink)
		{
			oDataDeltaSerializationInfo = oDataDeltaDeletedLink.SerializationInfo;
		}
		return oDataDeltaSerializationInfo ?? GetParentResourceSetSerializationInfo();
	}

	private static bool IsErrorState(WriterState state)
	{
		return state == WriterState.Error;
	}

	private static bool IsNestedResourceState(WriterState state)
	{
		return state == WriterState.NestedResource;
	}
}
