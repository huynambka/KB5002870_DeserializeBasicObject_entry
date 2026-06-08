using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.OData.Edm;
using Microsoft.OData.Evaluation;
using Microsoft.OData.Json;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightDeltaReader : ODataDeltaReader
{
	private class Scope
	{
		private readonly ODataDeltaReaderState state;

		private readonly ODataItem item;

		private readonly ODataUri odataUri;

		public ODataDeltaReaderState State => state;

		public ODataItem Item => item;

		public ODataUri ODataUri => odataUri;

		public IEdmNavigationSource NavigationSource { get; private set; }

		public IEdmEntityType EntityType { get; set; }

		public Scope(ODataDeltaReaderState state, ODataItem item, IEdmNavigationSource navigationSource, IEdmEntityType expectedEntityType, ODataUri odataUri)
		{
			this.state = state;
			this.item = item;
			EntityType = expectedEntityType;
			NavigationSource = navigationSource;
			this.odataUri = odataUri;
		}
	}

	private sealed class JsonLightDeltaResourceSetScope : Scope
	{
		public SelectedPropertiesNode SelectedProperties { get; private set; }

		public JsonLightDeltaResourceSetScope(ODataDeltaResourceSet resourceSet, IEdmNavigationSource navigationSource, IEdmEntityType expectedEntityType, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
			: base(ODataDeltaReaderState.DeltaResourceSetStart, resourceSet, navigationSource, expectedEntityType, odataUri)
		{
			SelectedProperties = selectedProperties;
		}
	}

	private sealed class JsonLightDeltaLinkScope : Scope
	{
		public JsonLightDeltaLinkScope(ODataDeltaReaderState state, ODataDeltaLinkBase link, IEdmNavigationSource navigationSource, IEdmEntityType expectedEntityType, ODataUri odataUri)
			: base(state, link, navigationSource, expectedEntityType, odataUri)
		{
		}
	}

	private sealed class JsonLightDeltaResourceScope : Scope, IODataJsonLightReaderResourceState
	{
		private List<string> navigationPropertiesRead;

		public ODataResourceMetadataBuilder MetadataBuilder { get; set; }

		public bool AnyPropertyFound { get; set; }

		public ODataJsonLightReaderNestedResourceInfo FirstNestedResourceInfo { get; set; }

		public PropertyAndAnnotationCollector PropertyAndAnnotationCollector { get; private set; }

		public SelectedPropertiesNode SelectedProperties { get; private set; }

		public List<string> NavigationPropertiesRead => navigationPropertiesRead ?? (navigationPropertiesRead = new List<string>());

		public bool ProcessingMissingProjectedNestedResourceInfos { get; set; }

		ODataResource IODataJsonLightReaderResourceState.Resource => base.Item as ODataResource;

		IEdmStructuredType IODataJsonLightReaderResourceState.ResourceType => (IEdmStructuredType)(object)base.EntityType;

		public IEdmStructuredType ResourceTypeFromMetadata { get; set; }

		public JsonLightDeltaResourceScope(ODataDeltaReaderState readerState, ODataItem resource, IEdmNavigationSource navigationSource, IEdmEntityType expectedEntityType, PropertyAndAnnotationCollector propertyAndAnnotationCollector, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
			: base(readerState, resource, navigationSource, expectedEntityType, odataUri)
		{
			PropertyAndAnnotationCollector = propertyAndAnnotationCollector;
			SelectedProperties = selectedProperties;
		}
	}

	private sealed class JsonLightNestedResourceInfoScope : Scope
	{
		private readonly ODataReader nestedResourceInfoReader;

		public ODataReaderState SubState => nestedResourceInfoReader.State;

		public new ODataItem Item
		{
			get
			{
				if (base.State != ODataDeltaReaderState.NestedResource || (SubState != ODataReaderState.Start && SubState != ODataReaderState.Completed))
				{
					return nestedResourceInfoReader.Item;
				}
				return base.Item;
			}
		}

		public ODataReader NestedResourceInfoReader => nestedResourceInfoReader;

		public JsonLightNestedResourceInfoScope(ODataJsonLightReaderNestedResourceInfo nestedResourceInfo, IEdmNavigationSource parentNavigationSource, IEdmStructuredType expectedResourceType, ODataUri odataUri, ODataJsonLightInputContext jsonLightInputContext)
			: base(ODataDeltaReaderState.NestedResource, nestedResourceInfo.NestedResourceInfo, parentNavigationSource, null, odataUri)
		{
			bool readingResourceSet = nestedResourceInfo.NestedResourceSet != null;
			IEdmNavigationSource navigationSource = null;
			if (nestedResourceInfo.NavigationProperty != null)
			{
				navigationSource = parentNavigationSource.FindNavigationTarget(nestedResourceInfo.NavigationProperty);
			}
			nestedResourceInfoReader = new ODataJsonLightReader(jsonLightInputContext, navigationSource, expectedResourceType, readingResourceSet, readingParameter: false, readingDelta: true);
		}
	}

	private sealed class JsonLightTopLevelScope : Scope
	{
		public PropertyAndAnnotationCollector PropertyAndAnnotationCollector { get; set; }

		public JsonLightTopLevelScope(IEdmNavigationSource navigationSource, IEdmEntityType expectedEntityType)
			: base(ODataDeltaReaderState.Start, null, navigationSource, expectedEntityType, null)
		{
		}
	}

	private readonly ODataJsonLightInputContext jsonLightInputContext;

	private readonly ODataJsonLightResourceDeserializer jsonLightResourceDeserializer;

	private readonly JsonLightTopLevelScope topLevelScope;

	private readonly Stack<Scope> scopes = new Stack<Scope>();

	public override ODataDeltaReaderState State
	{
		get
		{
			jsonLightInputContext.VerifyNotDisposed();
			return CurrentScope.State;
		}
	}

	public override ODataReaderState SubState
	{
		get
		{
			jsonLightInputContext.VerifyNotDisposed();
			if (State != ODataDeltaReaderState.NestedResource)
			{
				return ODataReaderState.Start;
			}
			return CurrentJsonLightNestedResourceInfoScope.SubState;
		}
	}

	public override ODataItem Item
	{
		get
		{
			jsonLightInputContext.VerifyNotDisposed();
			if (State != ODataDeltaReaderState.NestedResource)
			{
				return CurrentScope.Item;
			}
			return CurrentJsonLightNestedResourceInfoScope.Item;
		}
	}

	private bool IsTopLevel => scopes.Count <= 2;

	private Scope CurrentScope => scopes.Peek();

	private IEdmEntityType CurrentEntityType
	{
		get
		{
			return scopes.Peek().EntityType;
		}
		set
		{
			scopes.Peek().EntityType = value;
		}
	}

	private IEdmNavigationSource CurrentNavigationSource => scopes.Peek().NavigationSource;

	private IODataJsonLightReaderResourceState CurrentDeltaResourceState => (IODataJsonLightReaderResourceState)CurrentScope;

	private JsonLightNestedResourceInfoScope CurrentJsonLightNestedResourceInfoScope => (JsonLightNestedResourceInfoScope)CurrentScope;

	private JsonLightDeltaResourceSetScope CurrentJsonLightDeltaResourceSetScope => (JsonLightDeltaResourceSetScope)CurrentScope;

	private ODataResource CurrentDeltaResource => (ODataResource)Item;

	private ODataDeltaDeletedEntry CurrentDeltaDeletedEntry => (ODataDeltaDeletedEntry)Item;

	private ODataDeltaLink CurrentDeltaLink => (ODataDeltaLink)Item;

	private ODataDeltaDeletedLink CurrentDeltaDeletedLink => (ODataDeltaDeletedLink)Item;

	private ODataDeltaResourceSet CurrentDeltaResourceSet => (ODataDeltaResourceSet)Item;

	public ODataJsonLightDeltaReader(ODataJsonLightInputContext jsonLightInputContext, IEdmNavigationSource navigationSource, IEdmEntityType expectedEntityType)
	{
		this.jsonLightInputContext = jsonLightInputContext;
		jsonLightResourceDeserializer = new ODataJsonLightResourceDeserializer(jsonLightInputContext);
		topLevelScope = new JsonLightTopLevelScope(navigationSource, expectedEntityType);
		EnterScope(topLevelScope);
	}

	public override bool Read()
	{
		VerifyCanRead(synchronousCall: true);
		return InterceptException(ReadSynchronously);
	}

	public override Task<bool> ReadAsync()
	{
		VerifyCanRead(synchronousCall: false);
		return ReadAsynchronously().FollowOnFaultWith(delegate
		{
			EnterScope(CreateExceptionScope());
		});
	}

	private void EnterScope(Scope scope)
	{
		scopes.Push(scope);
	}

	private void ReplaceScope(Scope scope)
	{
		scopes.Pop();
		EnterScope(scope);
	}

	private void ReplaceScope(ODataDeltaReaderState state)
	{
		ReplaceScope(new Scope(state, Item, CurrentNavigationSource, CurrentEntityType, CurrentScope.ODataUri));
	}

	private void PopScope(ODataDeltaReaderState state)
	{
		scopes.Pop();
	}

	private void VerifyCanRead(bool synchronousCall)
	{
		jsonLightInputContext.VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
		if (State == ODataDeltaReaderState.Exception || State == ODataDeltaReaderState.Completed)
		{
			throw new ODataException(Strings.ODataReaderCore_ReadOrReadAsyncCalledInInvalidState(State));
		}
	}

	private void VerifyCallAllowed(bool synchronousCall)
	{
		if (synchronousCall)
		{
			if (!jsonLightInputContext.Synchronous)
			{
				throw new ODataException(Strings.ODataReaderCore_SyncCallOnAsyncReader);
			}
		}
		else if (jsonLightInputContext.Synchronous)
		{
			throw new ODataException(Strings.ODataReaderCore_AsyncCallOnSyncReader);
		}
	}

	[SuppressMessage("DataWeb.Usage", "AC0014", Justification = "Throws every time")]
	private T InterceptException<T>(Func<T> action)
	{
		try
		{
			return action();
		}
		catch (Exception e)
		{
			if (ExceptionUtils.IsCatchableExceptionType(e))
			{
				EnterScope(CreateExceptionScope());
			}
			throw;
		}
	}

	private Uri ReadUriValue()
	{
		return new Uri(ReadStringValue(), UriKind.RelativeOrAbsolute);
	}

	private string ReadStringValue()
	{
		return jsonLightResourceDeserializer.JsonReader.ReadStringValue();
	}

	private bool ReadSynchronously()
	{
		return ReadImplementation();
	}

	private bool ReadImplementation()
	{
		switch (State)
		{
		case ODataDeltaReaderState.Start:
			return ReadAtStartImplementation();
		case ODataDeltaReaderState.DeltaResourceSetStart:
			return ReadAtDeltaResourceSetStartImplementation();
		case ODataDeltaReaderState.DeltaResourceStart:
			return ReadAtDeltaResourceStartImplementation();
		case ODataDeltaReaderState.DeltaResourceEnd:
			return ReadAtDeltaResourceEndImplementation();
		case ODataDeltaReaderState.DeltaDeletedEntry:
		case ODataDeltaReaderState.DeltaLink:
		case ODataDeltaReaderState.DeltaDeletedLink:
			scopes.Pop();
			return ReadAtDeltaResourceSetStartImplementation();
		case ODataDeltaReaderState.DeltaResourceSetEnd:
			return ReadAtDeltaResourceSetEndImplementation();
		case ODataDeltaReaderState.NestedResource:
			return ReadAtNestedResourceInfoImplementation();
		case ODataDeltaReaderState.Exception:
		case ODataDeltaReaderState.Completed:
			throw new ODataException(Strings.ODataReaderCore_NoReadCallsAllowed(State));
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataReaderCore_ReadImplementation));
		}
	}

	private Task<bool> ReadAsynchronously()
	{
		switch (State)
		{
		case ODataDeltaReaderState.Start:
			return ReadAtStartImplementationAsync();
		case ODataDeltaReaderState.DeltaResourceStart:
			return ReadAtDeltaResourceStartImplementationAsync();
		case ODataDeltaReaderState.DeltaResourceEnd:
			return ReadAtDeltaResourceEndImplementationAsync();
		case ODataDeltaReaderState.DeltaResourceSetStart:
			return ReadAtDeltaResourceSetStartImplementationAsync();
		case ODataDeltaReaderState.DeltaDeletedEntry:
		case ODataDeltaReaderState.DeltaLink:
		case ODataDeltaReaderState.DeltaDeletedLink:
			scopes.Pop();
			return ReadAtDeltaResourceSetStartImplementationAsync();
		case ODataDeltaReaderState.DeltaResourceSetEnd:
			return ReadAtDeltaResourceSetEndImplementationAsync();
		case ODataDeltaReaderState.NestedResource:
			return ReadAtNestedResourceInfoImplementationAsync();
		case ODataDeltaReaderState.Exception:
		case ODataDeltaReaderState.Completed:
			return TaskUtils.GetFaultedTask<bool>(new ODataException(Strings.ODataReaderCore_NoReadCallsAllowed(State)));
		default:
			return TaskUtils.GetFaultedTask<bool>(new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataReaderCoreAsync_ReadAsynchronously)));
		}
	}

	private void PreReadAtStartImplementation(out PropertyAndAnnotationCollector propertyAndAnnotationCollector)
	{
		propertyAndAnnotationCollector = jsonLightInputContext.CreatePropertyAndAnnotationCollector();
	}

	private bool ReadAtStartImplementation()
	{
		PreReadAtStartImplementation(out var propertyAndAnnotationCollector);
		jsonLightResourceDeserializer.ReadPayloadStart(ODataPayloadKind.Delta, propertyAndAnnotationCollector, isReadingNestedPayload: false, allowEmptyPayload: false);
		return ReadAtStartImplementationSynchronously(propertyAndAnnotationCollector);
	}

	private bool ReadAtDeltaResourceSetStartImplementation()
	{
		return ReadAtDeltaResourceSetStartImplementationSynchronously();
	}

	private bool ReadAtDeltaResourceSetEndImplementation()
	{
		return ReadAtDeltaResourceSetEndImplementationSynchronously();
	}

	private bool ReadAtDeltaResourceStartImplementation()
	{
		return ReadAtDeltaResourceStartImplementationSynchronously();
	}

	private bool ReadAtDeltaResourceEndImplementation()
	{
		return ReadAtDeltaResourceEndImplementationSynchronously();
	}

	private bool ReadAtNestedResourceInfoImplementation()
	{
		return ReadAtNestedResourceInfoImplementationSynchronously();
	}

	private Task<bool> ReadAtStartImplementationAsync()
	{
		PreReadAtStartImplementation(out var propertyAndAnnotationCollector);
		return jsonLightResourceDeserializer.ReadPayloadStartAsync(ODataPayloadKind.ResourceSet, propertyAndAnnotationCollector, isReadingNestedPayload: false, allowEmptyPayload: false).FollowOnSuccessWith((Task t) => ReadAtStartImplementationSynchronously(propertyAndAnnotationCollector));
	}

	private Task<bool> ReadAtDeltaResourceSetStartImplementationAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadAtDeltaResourceSetStartImplementationSynchronously);
	}

	private Task<bool> ReadAtDeltaResourceSetEndImplementationAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadAtDeltaResourceSetEndImplementationSynchronously);
	}

	private Task<bool> ReadAtDeltaResourceStartImplementationAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadAtDeltaResourceStartImplementationSynchronously);
	}

	private Task<bool> ReadAtDeltaResourceEndImplementationAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadAtDeltaResourceEndImplementationSynchronously);
	}

	private Task<bool> ReadAtNestedResourceInfoImplementationAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadAtNestedResourceInfoImplementationSynchronously);
	}

	private bool ReadAtStartImplementationSynchronously(PropertyAndAnnotationCollector propertyAndAnnotationCollector)
	{
		string selectQueryOption = ((jsonLightResourceDeserializer.ContextUriParseResult == null) ? null : jsonLightResourceDeserializer.ContextUriParseResult.SelectQueryOption);
		SelectedPropertiesNode selectedProperties = SelectedPropertiesNode.Create(selectQueryOption);
		topLevelScope.PropertyAndAnnotationCollector = propertyAndAnnotationCollector;
		bool readAllResourceSetProperties = jsonLightInputContext.JsonReader is ReorderingJsonReader;
		ODataDeltaResourceSet resourceSet = new ODataDeltaResourceSet();
		jsonLightResourceDeserializer.ReadTopLevelResourceSetAnnotations(resourceSet, propertyAndAnnotationCollector, forResourceSetStart: true, readAllResourceSetProperties);
		ReadDeltaResourceSetStart(resourceSet, selectedProperties);
		return true;
	}

	private bool ReadAtDeltaResourceSetStartImplementationSynchronously()
	{
		switch (jsonLightResourceDeserializer.JsonReader.NodeType)
		{
		case JsonNodeType.StartObject:
			ReadDeltaStart(null, CurrentJsonLightDeltaResourceSetScope.SelectedProperties);
			break;
		case JsonNodeType.EndArray:
			ReadResourceSetEnd();
			break;
		default:
			throw new ODataException(Strings.ODataJsonReader_CannotReadResourcesOfResourceSet(jsonLightResourceDeserializer.JsonReader.NodeType));
		}
		return true;
	}

	private bool ReadAtDeltaResourceSetEndImplementationSynchronously()
	{
		PopScope(ODataDeltaReaderState.DeltaResourceSetEnd);
		jsonLightResourceDeserializer.JsonReader.Read();
		jsonLightResourceDeserializer.ReadPayloadEnd(isReadingNestedPayload: false);
		ReplaceScope(ODataDeltaReaderState.Completed);
		return false;
	}

	private bool ReadAtDeltaResourceStartImplementationSynchronously()
	{
		jsonLightResourceDeserializer.ReadResourceTypeName(CurrentDeltaResourceState);
		ReadDeltaResourceId();
		ApplyEntityTypeNameFromPayload(CurrentDeltaResource.TypeName);
		while (true)
		{
			ODataJsonLightReaderNestedResourceInfo oDataJsonLightReaderNestedResourceInfo = jsonLightResourceDeserializer.ReadResourceContent(CurrentDeltaResourceState);
			if (oDataJsonLightReaderNestedResourceInfo == null)
			{
				break;
			}
			if (oDataJsonLightReaderNestedResourceInfo.HasValue)
			{
				EnterScope(new JsonLightNestedResourceInfoScope(oDataJsonLightReaderNestedResourceInfo, CurrentNavigationSource, oDataJsonLightReaderNestedResourceInfo.NestedResourceType, CurrentScope.ODataUri, jsonLightInputContext));
				return true;
			}
		}
		EndDeltaResource(new JsonLightDeltaResourceScope(ODataDeltaReaderState.DeltaResourceEnd, Item, CurrentNavigationSource, CurrentEntityType, CurrentDeltaResourceState.PropertyAndAnnotationCollector, CurrentDeltaResourceState.SelectedProperties, CurrentScope.ODataUri));
		return true;
	}

	private void EndDeltaResource(Scope scope)
	{
		PopScope(ODataDeltaReaderState.DeltaResourceStart);
		EnterScope(scope);
	}

	private bool ReadAtDeltaResourceEndImplementationSynchronously()
	{
		jsonLightResourceDeserializer.JsonReader.Read();
		PopScope(ODataDeltaReaderState.DeltaResourceEnd);
		return ReadAtDeltaResourceSetStartImplementationSynchronously();
	}

	private bool ReadAtNestedResourceInfoImplementationSynchronously()
	{
		if (SubState == ODataReaderState.Completed)
		{
			PopScope(ODataDeltaReaderState.NestedResource);
			return true;
		}
		if (SubState == ODataReaderState.Exception)
		{
			EnterScope(CreateExceptionScope());
			return false;
		}
		CurrentJsonLightNestedResourceInfoScope.NestedResourceInfoReader.Read();
		return true;
	}

	private void ReadAtDeltaDeletedEntryImplementationSynchronously()
	{
		ReadDeltaDeletedEntryId();
		ReadDeltaDeletedEntryReason();
		jsonLightResourceDeserializer.JsonReader.Read();
	}

	private void ReadAtDeltaLinkImplementationSynchronously()
	{
		ReadDeltaLinkSource();
		ReadDeltaLinkRelationship();
		ReadDeltaLinkTarget();
		jsonLightResourceDeserializer.JsonReader.Read();
	}

	private void ReadAtDeltaDeletedLinkImplementationSynchronously()
	{
		ReadDeltaDeletedLinkSource();
		ReadDeltaDeletedLinkRelationship();
		ReadDeltaDeletedLinkTarget();
		jsonLightResourceDeserializer.JsonReader.Read();
	}

	private void ReadDeltaResourceSetStart(ODataDeltaResourceSet resourceSet, SelectedPropertiesNode selectedProperties)
	{
		jsonLightResourceDeserializer.ReadResourceSetContentStart();
		EnterScope(new JsonLightDeltaResourceSetScope(resourceSet, CurrentNavigationSource, CurrentEntityType, selectedProperties, CurrentScope.ODataUri));
	}

	private void ReadResourceSetEnd()
	{
		jsonLightResourceDeserializer.ReadResourceSetContentEnd();
		jsonLightResourceDeserializer.ReadNextLinkAnnotationAtResourceSetEnd(CurrentDeltaResourceSet, null, topLevelScope.PropertyAndAnnotationCollector);
		ReplaceScope(ODataDeltaReaderState.DeltaResourceSetEnd);
	}

	private void ReadDeltaStart(PropertyAndAnnotationCollector propertyAndAnnotationCollector, SelectedPropertiesNode selectedProperties)
	{
		if (jsonLightResourceDeserializer.JsonReader.NodeType == JsonNodeType.StartObject)
		{
			jsonLightResourceDeserializer.JsonReader.Read();
		}
		ODataDeltaKind oDataDeltaKind = ODataDeltaKind.Resource;
		IEdmEntityType entityTypeFromContextUri = null;
		string text = jsonLightResourceDeserializer.ReadContextUriAnnotation(ODataPayloadKind.Delta, propertyAndAnnotationCollector, failOnMissingContextUriAnnotation: false);
		if (!string.IsNullOrEmpty(text))
		{
			ODataJsonLightContextUriParseResult oDataJsonLightContextUriParseResult = ODataJsonLightContextUriParser.Parse(jsonLightInputContext.Model, text, ODataPayloadKind.Delta, null, needParseFragment: true);
			oDataDeltaKind = oDataJsonLightContextUriParseResult.DeltaKind;
			IEdmType edmType = oDataJsonLightContextUriParseResult.EdmType;
			entityTypeFromContextUri = (IEdmEntityType)(object)((edmType is IEdmEntityType) ? edmType : null);
		}
		switch (oDataDeltaKind)
		{
		case ODataDeltaKind.Resource:
			StartDeltaResource(ODataDeltaReaderState.DeltaResourceStart, propertyAndAnnotationCollector, selectedProperties, entityTypeFromContextUri);
			break;
		case ODataDeltaKind.DeletedEntry:
			StartDeltaResource(ODataDeltaReaderState.DeltaDeletedEntry, propertyAndAnnotationCollector, selectedProperties);
			ReadAtDeltaDeletedEntryImplementationSynchronously();
			break;
		case ODataDeltaKind.Link:
			StartDeltaLink(ODataDeltaReaderState.DeltaLink, propertyAndAnnotationCollector, selectedProperties);
			ReadAtDeltaLinkImplementationSynchronously();
			break;
		case ODataDeltaKind.DeletedLink:
			StartDeltaLink(ODataDeltaReaderState.DeltaDeletedLink, propertyAndAnnotationCollector, selectedProperties);
			ReadAtDeltaDeletedLinkImplementationSynchronously();
			break;
		}
	}

	private void ReadDeltaResourceId()
	{
		if (jsonLightResourceDeserializer.JsonReader.NodeType == JsonNodeType.Property && string.CompareOrdinal('@' + "odata.id", jsonLightResourceDeserializer.JsonReader.GetPropertyName()) == 0)
		{
			jsonLightResourceDeserializer.JsonReader.Read();
			CurrentDeltaResource.Id = jsonLightResourceDeserializer.ReadEntryInstanceAnnotation("odata.id", anyPropertyFound: false, typeAnnotationFound: false, CurrentDeltaResourceState.PropertyAndAnnotationCollector) as Uri;
		}
	}

	private void ReadDeltaDeletedEntryId()
	{
		if (jsonLightResourceDeserializer.JsonReader.NodeType == JsonNodeType.Property && string.CompareOrdinal("id", jsonLightResourceDeserializer.JsonReader.GetPropertyName()) == 0)
		{
			jsonLightResourceDeserializer.JsonReader.Read();
			CurrentDeltaDeletedEntry.Id = ReadStringValue();
		}
	}

	private void ReadDeltaDeletedEntryReason()
	{
		if (jsonLightResourceDeserializer.JsonReader.NodeType == JsonNodeType.Property && string.CompareOrdinal("reason", jsonLightResourceDeserializer.JsonReader.GetPropertyName()) == 0)
		{
			jsonLightResourceDeserializer.JsonReader.Read();
			string strA = ReadStringValue();
			if (string.CompareOrdinal(strA, "changed") == 0)
			{
				CurrentDeltaDeletedEntry.Reason = DeltaDeletedEntryReason.Changed;
			}
			else if (string.CompareOrdinal(strA, "deleted") == 0)
			{
				CurrentDeltaDeletedEntry.Reason = DeltaDeletedEntryReason.Deleted;
			}
			else
			{
				CurrentDeltaDeletedEntry.Reason = null;
			}
		}
	}

	private void ReadDeltaLinkSource()
	{
		if (jsonLightResourceDeserializer.JsonReader.NodeType == JsonNodeType.Property && string.CompareOrdinal("source", jsonLightResourceDeserializer.JsonReader.GetPropertyName()) == 0)
		{
			jsonLightResourceDeserializer.JsonReader.Read();
			CurrentDeltaLink.Source = ReadUriValue();
		}
	}

	private void ReadDeltaLinkRelationship()
	{
		if (jsonLightResourceDeserializer.JsonReader.NodeType == JsonNodeType.Property && string.CompareOrdinal("relationship", jsonLightResourceDeserializer.JsonReader.GetPropertyName()) == 0)
		{
			jsonLightResourceDeserializer.JsonReader.Read();
			CurrentDeltaLink.Relationship = ReadStringValue();
		}
	}

	private void ReadDeltaLinkTarget()
	{
		if (jsonLightResourceDeserializer.JsonReader.NodeType == JsonNodeType.Property && string.CompareOrdinal("target", jsonLightResourceDeserializer.JsonReader.GetPropertyName()) == 0)
		{
			jsonLightResourceDeserializer.JsonReader.Read();
			CurrentDeltaLink.Target = ReadUriValue();
		}
	}

	private void ReadDeltaDeletedLinkSource()
	{
		if (jsonLightResourceDeserializer.JsonReader.NodeType == JsonNodeType.Property && string.CompareOrdinal("source", jsonLightResourceDeserializer.JsonReader.GetPropertyName()) == 0)
		{
			jsonLightResourceDeserializer.JsonReader.Read();
			CurrentDeltaDeletedLink.Source = ReadUriValue();
		}
	}

	private void ReadDeltaDeletedLinkRelationship()
	{
		if (jsonLightResourceDeserializer.JsonReader.NodeType == JsonNodeType.Property && string.CompareOrdinal("relationship", jsonLightResourceDeserializer.JsonReader.GetPropertyName()) == 0)
		{
			jsonLightResourceDeserializer.JsonReader.Read();
			CurrentDeltaDeletedLink.Relationship = ReadStringValue();
		}
	}

	private void ReadDeltaDeletedLinkTarget()
	{
		if (jsonLightResourceDeserializer.JsonReader.NodeType == JsonNodeType.Property && string.CompareOrdinal("target", jsonLightResourceDeserializer.JsonReader.GetPropertyName()) == 0)
		{
			jsonLightResourceDeserializer.JsonReader.Read();
			CurrentDeltaDeletedLink.Target = ReadUriValue();
		}
	}

	private void StartDeltaResource(ODataDeltaReaderState state, PropertyAndAnnotationCollector propertyAndAnnotationCollector, SelectedPropertiesNode selectedProperties, IEdmEntityType entityTypeFromContextUri = null)
	{
		EnterScope(new JsonLightDeltaResourceScope(state, CreateNewDeltaResource(state), CurrentNavigationSource, entityTypeFromContextUri ?? CurrentEntityType, propertyAndAnnotationCollector ?? jsonLightInputContext.CreatePropertyAndAnnotationCollector(), selectedProperties, CurrentScope.ODataUri));
	}

	private void StartDeltaLink(ODataDeltaReaderState state, PropertyAndAnnotationCollector propertyAndAnnotationCollector, SelectedPropertiesNode selectedProperties)
	{
		EnterScope(new JsonLightDeltaLinkScope(state, CreateNewDeltaLink(state), CurrentNavigationSource, CurrentEntityType, CurrentScope.ODataUri));
	}

	private void ApplyEntityTypeNameFromPayload(string entityTypeNameFromPayload)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		EdmTypeKind targetTypeKind;
		ODataTypeAnnotation typeAnnotation;
		IEdmEntityTypeReference val = (IEdmEntityTypeReference)jsonLightInputContext.MessageReaderSettings.Validator.ResolvePayloadTypeNameAndComputeTargetType((EdmTypeKind)2, true, null, ((IEdmType)(object)CurrentEntityType).ToTypeReference(), entityTypeNameFromPayload, jsonLightInputContext.Model, () => (EdmTypeKind)2, out targetTypeKind, out typeAnnotation);
		IEdmEntityType val2 = null;
		ODataResource currentDeltaResource = CurrentDeltaResource;
		if (val != null)
		{
			val2 = ExtensionMethods.EntityDefinition(val);
			currentDeltaResource.TypeName = ExtensionMethods.FullTypeName((IEdmType)(object)val2);
			if (typeAnnotation != null)
			{
				currentDeltaResource.TypeAnnotation = typeAnnotation;
			}
		}
		else if (entityTypeNameFromPayload != null)
		{
			currentDeltaResource.TypeName = entityTypeNameFromPayload;
		}
		CurrentEntityType = val2;
	}

	private static ODataItem CreateNewDeltaResource(ODataDeltaReaderState state)
	{
		switch (state)
		{
		case ODataDeltaReaderState.DeltaResourceStart:
		{
			ODataResource oDataResource = new ODataResource();
			oDataResource.Properties = new ReadOnlyEnumerable<ODataProperty>();
			return oDataResource;
		}
		case ODataDeltaReaderState.DeltaDeletedEntry:
			return new ODataDeltaDeletedEntry(null, DeltaDeletedEntryReason.Deleted);
		default:
			return null;
		}
	}

	private static ODataDeltaLinkBase CreateNewDeltaLink(ODataDeltaReaderState state)
	{
		return state switch
		{
			ODataDeltaReaderState.DeltaLink => new ODataDeltaLink(null, null, null), 
			ODataDeltaReaderState.DeltaDeletedLink => new ODataDeltaDeletedLink(null, null, null), 
			_ => null, 
		};
	}

	private static Scope CreateExceptionScope()
	{
		return new Scope(ODataDeltaReaderState.Exception, null, null, null, null);
	}
}
