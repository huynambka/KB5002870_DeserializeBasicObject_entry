using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.OData.Edm;
using Microsoft.OData.Evaluation;
using Microsoft.OData.Json;
using Microsoft.OData.Metadata;
using Microsoft.OData.UriParser;

namespace Microsoft.OData.JsonLight;

internal sealed class ODataJsonLightReader : ODataReaderCoreAsync
{
	private sealed class JsonLightTopLevelScope : Scope
	{
		public PropertyAndAnnotationCollector PropertyAndAnnotationCollector { get; set; }

		internal JsonLightTopLevelScope(IEdmNavigationSource navigationSource, IEdmStructuredType expectedResourceType, ODataUri odataUri)
			: base(ODataReaderState.Start, null, navigationSource, expectedResourceType, odataUri)
		{
		}
	}

	private sealed class JsonLightResourceScope : Scope, IODataJsonLightReaderResourceState
	{
		private List<string> navigationPropertiesRead;

		public ODataResourceMetadataBuilder MetadataBuilder { get; set; }

		public bool AnyPropertyFound { get; set; }

		public ODataJsonLightReaderNestedResourceInfo FirstNestedResourceInfo { get; set; }

		public PropertyAndAnnotationCollector PropertyAndAnnotationCollector { get; private set; }

		public SelectedPropertiesNode SelectedProperties { get; private set; }

		public List<string> NavigationPropertiesRead => navigationPropertiesRead ?? (navigationPropertiesRead = new List<string>());

		public bool ProcessingMissingProjectedNestedResourceInfos { get; set; }

		ODataResource IODataJsonLightReaderResourceState.Resource => (ODataResource)base.Item;

		IEdmStructuredType IODataJsonLightReaderResourceState.ResourceType => base.ResourceType;

		public IEdmStructuredType ResourceTypeFromMetadata { get; set; }

		IEdmNavigationSource IODataJsonLightReaderResourceState.NavigationSource => base.NavigationSource;

		internal JsonLightResourceScope(ODataReaderState readerState, ODataResource resource, IEdmNavigationSource navigationSource, IEdmStructuredType expectedResourceType, PropertyAndAnnotationCollector propertyAndAnnotationCollector, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
			: base(readerState, resource, navigationSource, expectedResourceType, odataUri)
		{
			PropertyAndAnnotationCollector = propertyAndAnnotationCollector;
			SelectedProperties = selectedProperties;
		}
	}

	private sealed class JsonLightResourceSetScope : Scope
	{
		public SelectedPropertiesNode SelectedProperties { get; private set; }

		internal JsonLightResourceSetScope(ODataResourceSet resourceSet, IEdmNavigationSource navigationSource, IEdmStructuredType expectedResourceType, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
			: base(ODataReaderState.ResourceSetStart, resourceSet, navigationSource, expectedResourceType, odataUri)
		{
			SelectedProperties = selectedProperties;
		}
	}

	private sealed class JsonLightNestedResourceInfoScope : Scope
	{
		public ODataJsonLightReaderNestedResourceInfo ReaderNestedResourceInfo { get; private set; }

		internal JsonLightNestedResourceInfoScope(ODataJsonLightReaderNestedResourceInfo nestedResourceInfo, IEdmNavigationSource navigationSource, IEdmStructuredType expectedStructuredType, ODataUri odataUri)
			: base(ODataReaderState.NestedResourceInfoStart, nestedResourceInfo.NestedResourceInfo, navigationSource, expectedStructuredType, odataUri)
		{
			ReaderNestedResourceInfo = nestedResourceInfo;
		}
	}

	private readonly ODataJsonLightInputContext jsonLightInputContext;

	private readonly ODataJsonLightResourceDeserializer jsonLightResourceDeserializer;

	private readonly JsonLightTopLevelScope topLevelScope;

	private readonly bool readingParameter;

	private IODataJsonLightReaderResourceState CurrentResourceState => (IODataJsonLightReaderResourceState)base.CurrentScope;

	private JsonLightResourceSetScope CurrentJsonLightResourceSetScope => (JsonLightResourceSetScope)base.CurrentScope;

	private JsonLightNestedResourceInfoScope CurrentJsonLightNestedResourceInfoScope => (JsonLightNestedResourceInfoScope)base.CurrentScope;

	private ODataNestedResourceInfo ParentNestedInfo
	{
		get
		{
			Scope scope = SeekScope<JsonLightNestedResourceInfoScope>(3);
			if (scope == null)
			{
				return null;
			}
			return (ODataNestedResourceInfo)scope.Item;
		}
	}

	internal ODataJsonLightReader(ODataJsonLightInputContext jsonLightInputContext, IEdmNavigationSource navigationSource, IEdmStructuredType expectedResourceType, bool readingResourceSet, bool readingParameter = false, bool readingDelta = false, IODataReaderWriterListener listener = null)
		: base(jsonLightInputContext, readingResourceSet, readingDelta, listener)
	{
		this.jsonLightInputContext = jsonLightInputContext;
		jsonLightResourceDeserializer = new ODataJsonLightResourceDeserializer(jsonLightInputContext);
		this.readingParameter = readingParameter;
		topLevelScope = new JsonLightTopLevelScope(navigationSource, expectedResourceType, new ODataUri());
		EnterScope(topLevelScope);
	}

	protected override bool ReadAtStartImplementation()
	{
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = jsonLightInputContext.CreatePropertyAndAnnotationCollector();
		ODataPayloadKind payloadKind = ((!base.ReadingResourceSet) ? ODataPayloadKind.Resource : ODataPayloadKind.ResourceSet);
		jsonLightResourceDeserializer.ReadPayloadStart(payloadKind, propertyAndAnnotationCollector, base.IsReadingNestedPayload || readingParameter, allowEmptyPayload: false);
		ResolveScopeInfoFromContextUrl();
		return ReadAtStartImplementationSynchronously(propertyAndAnnotationCollector);
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadAtStartImplementationAsync()
	{
		PropertyAndAnnotationCollector propertyAndAnnotationCollector = jsonLightInputContext.CreatePropertyAndAnnotationCollector();
		ODataPayloadKind payloadKind = ((!base.ReadingResourceSet) ? ODataPayloadKind.Resource : ODataPayloadKind.ResourceSet);
		return jsonLightResourceDeserializer.ReadPayloadStartAsync(payloadKind, propertyAndAnnotationCollector, base.IsReadingNestedPayload, allowEmptyPayload: false).FollowOnSuccessWith(delegate
		{
			ResolveScopeInfoFromContextUrl();
		}).FollowOnSuccessWith((Task t) => ReadAtStartImplementationSynchronously(propertyAndAnnotationCollector));
	}

	protected override bool ReadAtResourceSetStartImplementation()
	{
		return ReadAtResourceSetStartImplementationSynchronously();
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadAtResourceSetStartImplementationAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadAtResourceSetStartImplementationSynchronously);
	}

	protected override bool ReadAtResourceSetEndImplementation()
	{
		return ReadAtResourceSetEndImplementationSynchronously();
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadAtResourceSetEndImplementationAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadAtResourceSetEndImplementationSynchronously);
	}

	protected override bool ReadAtResourceStartImplementation()
	{
		return ReadAtResourceStartImplementationSynchronously();
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadAtResourceStartImplementationAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadAtResourceStartImplementationSynchronously);
	}

	protected override bool ReadAtResourceEndImplementation()
	{
		return ReadAtResourceEndImplementationSynchronously();
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadAtResourceEndImplementationAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadAtResourceEndImplementationSynchronously);
	}

	protected override bool ReadAtNestedResourceInfoStartImplementation()
	{
		return ReadAtNestedResourceInfoStartImplementationSynchronously();
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadAtNestedResourceInfoStartImplementationAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadAtNestedResourceInfoStartImplementationSynchronously);
	}

	protected override bool ReadAtNestedResourceInfoEndImplementation()
	{
		return ReadAtNestedResourceInfoEndImplementationSynchronously();
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadAtNestedResourceInfoEndImplementationAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadAtNestedResourceInfoEndImplementationSynchronously);
	}

	protected override bool ReadAtEntityReferenceLink()
	{
		return ReadAtEntityReferenceLinkSynchronously();
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected override Task<bool> ReadAtEntityReferenceLinkAsync()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadAtEntityReferenceLinkSynchronously);
	}

	private bool ReadAtStartImplementationSynchronously(PropertyAndAnnotationCollector propertyAndAnnotationCollector)
	{
		if (jsonLightInputContext.ReadingResponse && !base.IsReadingNestedPayload)
		{
			ReaderValidationUtils.ValidateResourceSetOrResourceContextUri(jsonLightResourceDeserializer.ContextUriParseResult, base.CurrentScope, updateScope: true);
		}
		string selectQueryOption = ((jsonLightResourceDeserializer.ContextUriParseResult == null) ? null : jsonLightResourceDeserializer.ContextUriParseResult.SelectQueryOption);
		SelectedPropertiesNode selectedProperties = SelectedPropertiesNode.Create(selectQueryOption);
		if (base.ReadingResourceSet)
		{
			ODataResourceSet resourceSet = new ODataResourceSet();
			topLevelScope.PropertyAndAnnotationCollector = propertyAndAnnotationCollector;
			bool readAllResourceSetProperties = jsonLightInputContext.JsonReader is ReorderingJsonReader;
			if (!base.IsReadingNestedPayload)
			{
				if (!readingParameter)
				{
					jsonLightResourceDeserializer.ReadTopLevelResourceSetAnnotations(resourceSet, propertyAndAnnotationCollector, forResourceSetStart: true, readAllResourceSetProperties);
				}
				else
				{
					jsonLightResourceDeserializer.JsonReader.Read();
				}
			}
			ReadResourceSetStart(resourceSet, selectedProperties);
			return true;
		}
		ReadResourceStart(propertyAndAnnotationCollector, selectedProperties);
		return true;
	}

	private bool ReadAtResourceSetStartImplementationSynchronously()
	{
		switch (jsonLightResourceDeserializer.JsonReader.NodeType)
		{
		case JsonNodeType.StartObject:
		case JsonNodeType.PrimitiveValue:
			ReadResourceStart(null, CurrentJsonLightResourceSetScope.SelectedProperties);
			break;
		case JsonNodeType.EndArray:
			ReadResourceSetEnd();
			break;
		default:
			throw new ODataException(Strings.ODataJsonReader_CannotReadResourcesOfResourceSet(jsonLightResourceDeserializer.JsonReader.NodeType));
		}
		return true;
	}

	private bool ReadAtResourceSetEndImplementationSynchronously()
	{
		bool isTopLevel = base.IsTopLevel;
		PopScope(ODataReaderState.ResourceSetEnd);
		if ((base.IsReadingNestedPayload || readingParameter) && isTopLevel)
		{
			ReplaceScope(ODataReaderState.Completed);
			return false;
		}
		if (isTopLevel)
		{
			jsonLightResourceDeserializer.JsonReader.Read();
			jsonLightResourceDeserializer.ReadPayloadEnd(base.IsReadingNestedPayload);
			ReplaceScope(ODataReaderState.Completed);
			return false;
		}
		ReadExpandedNestedResourceInfoEnd(isCollection: true);
		return true;
	}

	private bool ReadAtResourceStartImplementationSynchronously()
	{
		if (base.CurrentResource != null && !base.IsReadingNestedPayload)
		{
			CurrentResourceState.ResourceTypeFromMetadata = base.ParentScope.ResourceType;
			ODataResourceMetadataBuilder resourceMetadataBuilderForReader = jsonLightResourceDeserializer.MetadataContext.GetResourceMetadataBuilderForReader(CurrentResourceState, jsonLightInputContext.ODataSimplifiedOptions.EnableReadingKeyAsSegment);
			if (resourceMetadataBuilderForReader != base.CurrentResource.MetadataBuilder)
			{
				ODataNestedResourceInfo parentNestedInfo = ParentNestedInfo;
				if (resourceMetadataBuilderForReader is ODataConventionalResourceMetadataBuilder oDataConventionalResourceMetadataBuilder)
				{
					if (parentNestedInfo != null)
					{
						oDataConventionalResourceMetadataBuilder.NameAsProperty = parentNestedInfo.Name;
						oDataConventionalResourceMetadataBuilder.IsFromCollection = parentNestedInfo.IsCollection == true;
						oDataConventionalResourceMetadataBuilder.ODataUri = ResolveODataUriFromContextUrl(parentNestedInfo) ?? base.CurrentScope.ODataUri;
					}
					oDataConventionalResourceMetadataBuilder.StartResource();
				}
				base.CurrentResource.MetadataBuilder = resourceMetadataBuilderForReader;
				if (parentNestedInfo != null && parentNestedInfo.MetadataBuilder != null)
				{
					base.CurrentResource.MetadataBuilder.ParentMetadataBuilder = parentNestedInfo.MetadataBuilder;
				}
			}
		}
		if (base.CurrentResource == null)
		{
			EndEntry();
		}
		else if (CurrentResourceState.FirstNestedResourceInfo != null)
		{
			StartNestedResourceInfo(CurrentResourceState.FirstNestedResourceInfo);
		}
		else
		{
			EndEntry();
		}
		return true;
	}

	private ODataUri ResolveODataUriFromContextUrl(ODataNestedResourceInfo nestedInfo)
	{
		if (nestedInfo != null && nestedInfo.ContextUrl != null)
		{
			ODataPayloadKind payloadKind = ((nestedInfo.IsCollection != true) ? ODataPayloadKind.Resource : ODataPayloadKind.ResourceSet);
			ODataPath path = ODataJsonLightContextUriParser.Parse(jsonLightResourceDeserializer.Model, UriUtils.UriToString(nestedInfo.ContextUrl), payloadKind, jsonLightResourceDeserializer.MessageReaderSettings.ClientCustomTypeResolver, jsonLightResourceDeserializer.JsonLightInputContext.ReadingResponse).Path;
			ODataUri oDataUri = new ODataUri();
			oDataUri.Path = path;
			return oDataUri;
		}
		return null;
	}

	private bool ReadAtResourceEndImplementationSynchronously()
	{
		bool isTopLevel = base.IsTopLevel;
		bool isExpandedLinkContent = base.IsExpandedLinkContent;
		PopScope(ODataReaderState.ResourceEnd);
		jsonLightResourceDeserializer.JsonReader.Read();
		JsonNodeType nodeType = jsonLightResourceDeserializer.JsonReader.NodeType;
		bool result = true;
		if (isTopLevel)
		{
			jsonLightResourceDeserializer.ReadPayloadEnd(base.IsReadingNestedPayload);
			ReplaceScope(ODataReaderState.Completed);
			result = false;
		}
		else if (isExpandedLinkContent)
		{
			ReadExpandedNestedResourceInfoEnd(isCollection: false);
		}
		else
		{
			switch (nodeType)
			{
			case JsonNodeType.StartObject:
				ReadResourceStart(null, CurrentJsonLightResourceSetScope.SelectedProperties);
				break;
			case JsonNodeType.EndArray:
				ReadResourceSetEnd();
				break;
			case JsonNodeType.PrimitiveValue:
				EnterScope(new JsonLightResourceScope(ODataReaderState.ResourceStart, null, base.CurrentNavigationSource, base.CurrentResourceType, null, null, base.CurrentScope.ODataUri));
				break;
			default:
				throw new ODataException(Strings.ODataJsonReader_CannotReadResourcesOfResourceSet(jsonLightResourceDeserializer.JsonReader.NodeType));
			}
		}
		return result;
	}

	private bool ReadAtNestedResourceInfoStartImplementationSynchronously()
	{
		ODataNestedResourceInfo currentNestedResourceInfo = base.CurrentNestedResourceInfo;
		IODataJsonLightReaderResourceState iODataJsonLightReaderResourceState = (IODataJsonLightReaderResourceState)base.ParentScope;
		if (jsonLightInputContext.ReadingResponse)
		{
			if (iODataJsonLightReaderResourceState.ProcessingMissingProjectedNestedResourceInfos)
			{
				ReplaceScope(ODataReaderState.NestedResourceInfoEnd);
			}
			else if (!jsonLightResourceDeserializer.JsonReader.IsOnValueNode())
			{
				ReaderUtils.CheckForDuplicateNestedResourceInfoNameAndSetAssociationLink(iODataJsonLightReaderResourceState.PropertyAndAnnotationCollector, currentNestedResourceInfo);
				iODataJsonLightReaderResourceState.NavigationPropertiesRead.Add(currentNestedResourceInfo.Name);
				ReplaceScope(ODataReaderState.NestedResourceInfoEnd);
			}
			else if (!currentNestedResourceInfo.IsCollection.Value)
			{
				ReaderUtils.CheckForDuplicateNestedResourceInfoNameAndSetAssociationLink(iODataJsonLightReaderResourceState.PropertyAndAnnotationCollector, currentNestedResourceInfo);
				ReadExpandedNestedResourceInfoStart(currentNestedResourceInfo);
			}
			else
			{
				ReaderUtils.CheckForDuplicateNestedResourceInfoNameAndSetAssociationLink(iODataJsonLightReaderResourceState.PropertyAndAnnotationCollector, currentNestedResourceInfo);
				ODataJsonLightReaderNestedResourceInfo readerNestedResourceInfo = CurrentJsonLightNestedResourceInfoScope.ReaderNestedResourceInfo;
				JsonLightResourceScope jsonLightResourceScope = (JsonLightResourceScope)base.ParentScope;
				SelectedPropertiesNode selectedProperties = jsonLightResourceScope.SelectedProperties;
				ReadResourceSetStart(readerNestedResourceInfo.NestedResourceSet, selectedProperties.GetSelectedPropertiesForNavigationProperty(jsonLightResourceScope.ResourceType, currentNestedResourceInfo.Name));
			}
		}
		else
		{
			ReaderUtils.CheckForDuplicateNestedResourceInfoNameAndSetAssociationLink(iODataJsonLightReaderResourceState.PropertyAndAnnotationCollector, currentNestedResourceInfo);
			ReadNextNestedResourceInfoContentItemInRequest();
		}
		return true;
	}

	private bool ReadAtNestedResourceInfoEndImplementationSynchronously()
	{
		PopScope(ODataReaderState.NestedResourceInfoEnd);
		ODataJsonLightReaderNestedResourceInfo oDataJsonLightReaderNestedResourceInfo = null;
		IODataJsonLightReaderResourceState currentResourceState = CurrentResourceState;
		oDataJsonLightReaderNestedResourceInfo = ((!jsonLightInputContext.ReadingResponse || !currentResourceState.ProcessingMissingProjectedNestedResourceInfos) ? jsonLightResourceDeserializer.ReadResourceContent(currentResourceState) : currentResourceState.Resource.MetadataBuilder.GetNextUnprocessedNavigationLink());
		if (oDataJsonLightReaderNestedResourceInfo == null)
		{
			EndEntry();
		}
		else
		{
			StartNestedResourceInfo(oDataJsonLightReaderNestedResourceInfo);
		}
		return true;
	}

	private bool ReadAtEntityReferenceLinkSynchronously()
	{
		PopScope(ODataReaderState.EntityReferenceLink);
		ReadNextNestedResourceInfoContentItemInRequest();
		return true;
	}

	private void ReadResourceSetStart(ODataResourceSet resourceSet, SelectedPropertiesNode selectedProperties)
	{
		jsonLightResourceDeserializer.ReadResourceSetContentStart();
		EnterScope(new JsonLightResourceSetScope(resourceSet, base.CurrentNavigationSource, base.CurrentResourceType, selectedProperties, base.CurrentScope.ODataUri));
	}

	private void ReadResourceSetEnd()
	{
		jsonLightResourceDeserializer.ReadResourceSetContentEnd();
		ODataJsonLightReaderNestedResourceInfo expandedNestedResourceInfo = null;
		JsonLightNestedResourceInfoScope jsonLightNestedResourceInfoScope = (JsonLightNestedResourceInfoScope)base.ExpandedLinkContentParentScope;
		if (jsonLightNestedResourceInfoScope != null)
		{
			expandedNestedResourceInfo = jsonLightNestedResourceInfoScope.ReaderNestedResourceInfo;
		}
		if (!base.IsReadingNestedPayload)
		{
			jsonLightResourceDeserializer.ReadNextLinkAnnotationAtResourceSetEnd(base.CurrentResourceSet, expandedNestedResourceInfo, topLevelScope.PropertyAndAnnotationCollector);
		}
		ReplaceScope(ODataReaderState.ResourceSetEnd);
	}

	private void ReadExpandedNestedResourceInfoStart(ODataNestedResourceInfo nestedResourceInfo)
	{
		if (jsonLightResourceDeserializer.JsonReader.NodeType == JsonNodeType.PrimitiveValue)
		{
			IEdmStructuralProperty structuralProperty = CurrentJsonLightNestedResourceInfoScope.ReaderNestedResourceInfo.StructuralProperty;
			if (structuralProperty != null && !((IEdmProperty)structuralProperty).Type.IsNullable && (jsonLightResourceDeserializer.ReadingResponse || jsonLightResourceDeserializer.Model.NullValueReadBehaviorKind((IEdmProperty)(object)structuralProperty) == ODataNullValueBehaviorKind.Default))
			{
				throw new ODataException(Strings.ReaderValidationUtils_NullNamedValueForNonNullableType(nestedResourceInfo.Name, ExtensionMethods.FullName(((IEdmProperty)structuralProperty).Type)));
			}
			EnterScope(new JsonLightResourceScope(ODataReaderState.ResourceStart, null, base.CurrentNavigationSource, base.CurrentResourceType, null, null, base.CurrentScope.ODataUri));
		}
		else
		{
			JsonLightResourceScope jsonLightResourceScope = (JsonLightResourceScope)base.ParentScope;
			SelectedPropertiesNode selectedProperties = jsonLightResourceScope.SelectedProperties;
			ReadResourceStart(null, selectedProperties.GetSelectedPropertiesForNavigationProperty(jsonLightResourceScope.ResourceType, nestedResourceInfo.Name));
		}
	}

	private void ReadResourceStart(PropertyAndAnnotationCollector propertyAndAnnotationCollector, SelectedPropertiesNode selectedProperties)
	{
		if (jsonLightResourceDeserializer.JsonReader.NodeType == JsonNodeType.PrimitiveValue)
		{
			if (jsonLightResourceDeserializer.JsonReader.Value != null)
			{
				throw new ODataException(Strings.ODataJsonLightReader_UnexpectedPrimitiveValueForODataResource);
			}
			EnterScope(new JsonLightResourceScope(ODataReaderState.ResourceStart, null, base.CurrentNavigationSource, base.CurrentResourceType, null, null, base.CurrentScope.ODataUri));
			return;
		}
		if (jsonLightResourceDeserializer.JsonReader.NodeType == JsonNodeType.StartObject)
		{
			jsonLightResourceDeserializer.JsonReader.Read();
		}
		if (base.ReadingResourceSet || base.IsExpandedLinkContent)
		{
			string text = jsonLightResourceDeserializer.ReadContextUriAnnotation(ODataPayloadKind.Resource, propertyAndAnnotationCollector, failOnMissingContextUriAnnotation: false);
			if (text != null)
			{
				text = UriUtils.UriToString(jsonLightResourceDeserializer.ProcessUriFromPayload(text));
				ODataJsonLightContextUriParseResult oDataJsonLightContextUriParseResult = ODataJsonLightContextUriParser.Parse(jsonLightResourceDeserializer.Model, text, ODataPayloadKind.Resource, jsonLightResourceDeserializer.MessageReaderSettings.ClientCustomTypeResolver, jsonLightInputContext.ReadingResponse);
				if (jsonLightInputContext.ReadingResponse && oDataJsonLightContextUriParseResult != null)
				{
					ReaderValidationUtils.ValidateResourceSetOrResourceContextUri(oDataJsonLightContextUriParseResult, base.CurrentScope, updateScope: false);
				}
			}
		}
		StartResource(propertyAndAnnotationCollector, selectedProperties);
		jsonLightResourceDeserializer.ReadResourceTypeName(CurrentResourceState);
		ApplyResourceTypeNameFromPayload(base.CurrentResource.TypeName);
		if (base.CurrentResourceSetValidator != null)
		{
			base.CurrentResourceSetValidator.ValidateResource(base.CurrentResourceType);
		}
		CurrentResourceState.FirstNestedResourceInfo = jsonLightResourceDeserializer.ReadResourceContent(CurrentResourceState);
	}

	private void ReadExpandedNestedResourceInfoEnd(bool isCollection)
	{
		base.CurrentNestedResourceInfo.IsCollection = isCollection;
		IODataJsonLightReaderResourceState iODataJsonLightReaderResourceState = (IODataJsonLightReaderResourceState)base.ParentScope;
		iODataJsonLightReaderResourceState.NavigationPropertiesRead.Add(base.CurrentNestedResourceInfo.Name);
		ReplaceScope(ODataReaderState.NestedResourceInfoEnd);
	}

	private void ReadNextNestedResourceInfoContentItemInRequest()
	{
		ODataJsonLightReaderNestedResourceInfo readerNestedResourceInfo = CurrentJsonLightNestedResourceInfoScope.ReaderNestedResourceInfo;
		if (readerNestedResourceInfo.HasEntityReferenceLink)
		{
			EnterScope(new Scope(ODataReaderState.EntityReferenceLink, readerNestedResourceInfo.ReportEntityReferenceLink(), null, null, base.CurrentScope.ODataUri));
		}
		else if (readerNestedResourceInfo.HasValue)
		{
			if (readerNestedResourceInfo.NestedResourceInfo.IsCollection == true)
			{
				SelectedPropertiesNode entireSubtree = SelectedPropertiesNode.EntireSubtree;
				ReadResourceSetStart(readerNestedResourceInfo.NestedResourceSet ?? new ODataResourceSet(), entireSubtree);
			}
			else
			{
				ReadExpandedNestedResourceInfoStart(readerNestedResourceInfo.NestedResourceInfo);
			}
		}
		else
		{
			ReplaceScope(ODataReaderState.NestedResourceInfoEnd);
		}
	}

	private void StartResource(PropertyAndAnnotationCollector propertyAndAnnotationCollector, SelectedPropertiesNode selectedProperties)
	{
		EnterScope(new JsonLightResourceScope(ODataReaderState.ResourceStart, ReaderUtils.CreateNewResource(), base.CurrentNavigationSource, base.CurrentResourceType, propertyAndAnnotationCollector ?? jsonLightInputContext.CreatePropertyAndAnnotationCollector(), selectedProperties, base.CurrentScope.ODataUri));
	}

	private void StartNestedResourceInfo(ODataJsonLightReaderNestedResourceInfo readerNestedResourceInfo)
	{
		ODataNestedResourceInfo nestedResourceInfo = readerNestedResourceInfo.NestedResourceInfo;
		IEdmProperty nestedProperty = readerNestedResourceInfo.NestedProperty;
		IEdmStructuredType val = readerNestedResourceInfo.NestedResourceType;
		if (val == null && nestedProperty != null)
		{
			IEdmTypeReference type = nestedProperty.Type;
			val = (EdmTypeSemantics.IsCollection(type) ? ExtensionMethods.StructuredDefinition(EdmTypeSemantics.AsStructured(ExtensionMethods.ElementType(EdmTypeSemantics.AsCollection(type)))) : ExtensionMethods.StructuredDefinition(EdmTypeSemantics.AsStructured(type)));
		}
		if (jsonLightInputContext.ReadingResponse && !base.IsReadingNestedPayload && (val == null || ((IEdmType)(object)val).IsStructuredOrStructuredCollectionType()))
		{
			CurrentResourceState.ResourceTypeFromMetadata = base.ParentScope.ResourceType;
			ODataResourceMetadataBuilder resourceMetadataBuilderForReader = jsonLightResourceDeserializer.MetadataContext.GetResourceMetadataBuilderForReader(CurrentResourceState, jsonLightInputContext.ODataSimplifiedOptions.EnableReadingKeyAsSegment);
			nestedResourceInfo.MetadataBuilder = resourceMetadataBuilderForReader;
		}
		IEdmNavigationProperty navigationProperty = readerNestedResourceInfo.NavigationProperty;
		JsonLightResourceScope jsonLightResourceScope = base.CurrentScope as JsonLightResourceScope;
		ODataUri oDataUri = base.CurrentScope.ODataUri.Clone();
		ODataPath odataPath = oDataUri.Path ?? new ODataPath();
		if (jsonLightResourceScope != null && jsonLightResourceScope.ResourceTypeFromMetadata != jsonLightResourceScope.ResourceType)
		{
			odataPath.Add(new TypeSegment((IEdmType)(object)jsonLightResourceScope.ResourceType, null));
		}
		IEdmPathExpression bindingPath;
		IEdmNavigationSource val2 = ((navigationProperty != null) ? ((base.CurrentNavigationSource == null) ? null : base.CurrentNavigationSource.FindNavigationTarget(navigationProperty, BindingPathHelper.MatchBindingPath, odataPath.ToList(), out bindingPath)) : base.CurrentNavigationSource);
		if (navigationProperty != null)
		{
			if (val2 is IEdmContainedEntitySet)
			{
				if (TryAppendEntitySetKeySegment(ref odataPath))
				{
					odataPath = odataPath.AppendNavigationPropertySegment(navigationProperty, val2);
				}
			}
			else if (val2 != null && !(val2 is IEdmUnknownEntitySet))
			{
				IEdmEntitySet val3 = (IEdmEntitySet)(object)((val2 is IEdmEntitySet) ? val2 : null);
				odataPath = ((val3 != null) ? new ODataPath(new EntitySetSegment(val3)) : new ODataPath(new SingletonSegment((IEdmSingleton)(object)((val2 is IEdmSingleton) ? val2 : null))));
			}
			else
			{
				odataPath = new ODataPath();
			}
		}
		else if (nestedProperty != null)
		{
			odataPath = odataPath.AppendPropertySegment((IEdmStructuralProperty)(object)((nestedProperty is IEdmStructuralProperty) ? nestedProperty : null));
		}
		oDataUri.Path = odataPath;
		EnterScope(new JsonLightNestedResourceInfoScope(readerNestedResourceInfo, val2, val, oDataUri));
	}

	private bool TryAppendEntitySetKeySegment(ref ODataPath odataPath)
	{
		try
		{
			if (EdmExtensionMethods.HasKey(base.CurrentScope.NavigationSource, base.CurrentScope.ResourceType))
			{
				IEdmStructuredType resourceType = base.CurrentScope.ResourceType;
				IEdmEntityType val = (IEdmEntityType)(object)((resourceType is IEdmEntityType) ? resourceType : null);
				ODataResource resource = base.CurrentScope.Item as ODataResource;
				KeyValuePair<string, object>[] keyProperties = ODataResourceMetadataContext.GetKeyProperties(resource, null, val);
				odataPath = odataPath.AppendKeySegment(keyProperties, val, base.CurrentScope.NavigationSource);
			}
		}
		catch (ODataException)
		{
			odataPath = null;
			return false;
		}
		return true;
	}

	private void ReplaceScope(ODataReaderState state)
	{
		ReplaceScope(new Scope(state, Item, base.CurrentNavigationSource, base.CurrentResourceType, base.CurrentScope.ODataUri));
	}

	private void EndEntry()
	{
		IODataJsonLightReaderResourceState currentResourceState = CurrentResourceState;
		if (base.CurrentResource != null && !base.IsReadingNestedPayload)
		{
			foreach (string item in CurrentResourceState.NavigationPropertiesRead)
			{
				base.CurrentResource.MetadataBuilder.MarkNestedResourceInfoProcessed(item);
			}
			if (base.CurrentResource.MetadataBuilder is ODataConventionalEntityMetadataBuilder oDataConventionalEntityMetadataBuilder)
			{
				oDataConventionalEntityMetadataBuilder.EndResource();
			}
		}
		jsonLightResourceDeserializer.ValidateMediaEntity(currentResourceState);
		if (jsonLightInputContext.ReadingResponse && base.CurrentResource != null)
		{
			ODataJsonLightReaderNestedResourceInfo nextUnprocessedNavigationLink = base.CurrentResource.MetadataBuilder.GetNextUnprocessedNavigationLink();
			if (nextUnprocessedNavigationLink != null)
			{
				CurrentResourceState.ProcessingMissingProjectedNestedResourceInfos = true;
				StartNestedResourceInfo(nextUnprocessedNavigationLink);
				return;
			}
		}
		EndEntry(new JsonLightResourceScope(ODataReaderState.ResourceEnd, (ODataResource)Item, base.CurrentNavigationSource, base.CurrentResourceType, CurrentResourceState.PropertyAndAnnotationCollector, CurrentResourceState.SelectedProperties, base.CurrentScope.ODataUri));
	}

	private void ResolveScopeInfoFromContextUrl()
	{
		if (jsonLightResourceDeserializer.ContextUriParseResult != null)
		{
			base.CurrentScope.ODataUri.Path = jsonLightResourceDeserializer.ContextUriParseResult.Path;
			if (base.CurrentScope.NavigationSource == null)
			{
				base.CurrentScope.NavigationSource = jsonLightResourceDeserializer.ContextUriParseResult.NavigationSource;
			}
		}
	}
}
