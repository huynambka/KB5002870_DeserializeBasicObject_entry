using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.OData.Edm;
using Microsoft.OData.Evaluation;
using Microsoft.OData.Metadata;
using Microsoft.OData.UriParser;

namespace Microsoft.OData;

internal abstract class ODataWriterCore : ODataWriter, IODataOutputInStreamErrorListener
{
	internal enum WriterState
	{
		Start,
		Resource,
		ResourceSet,
		NestedResourceInfo,
		NestedResourceInfoWithContent,
		Completed,
		Error
	}

	internal sealed class ScopeStack
	{
		private readonly Stack<Scope> scopes = new Stack<Scope>();

		internal int Count => scopes.Count;

		internal Scope Parent
		{
			get
			{
				Scope item = scopes.Pop();
				Scope result = scopes.Peek();
				scopes.Push(item);
				return result;
			}
		}

		internal Scope ParentOfParent
		{
			get
			{
				Scope item = scopes.Pop();
				Scope item2 = scopes.Pop();
				Scope result = scopes.Peek();
				scopes.Push(item2);
				scopes.Push(item);
				return result;
			}
		}

		internal Scope ParentOrNull
		{
			get
			{
				if (Count != 0)
				{
					return Parent;
				}
				return null;
			}
		}

		internal Stack<Scope> Scopes => scopes;

		internal ScopeStack()
		{
		}

		internal void Push(Scope scope)
		{
			scopes.Push(scope);
		}

		internal Scope Pop()
		{
			return scopes.Pop();
		}

		internal Scope Peek()
		{
			return scopes.Peek();
		}
	}

	internal class Scope
	{
		private readonly WriterState state;

		private readonly ODataItem item;

		private readonly bool skipWriting;

		private readonly SelectedPropertiesNode selectedProperties;

		private IEdmNavigationSource navigationSource;

		private IEdmStructuredType resourceType;

		private ODataUri odataUri;

		public IEdmStructuredType ResourceType
		{
			get
			{
				return resourceType;
			}
			set
			{
				resourceType = value;
			}
		}

		internal WriterState State => state;

		internal ODataItem Item => item;

		internal IEdmNavigationSource NavigationSource
		{
			get
			{
				return navigationSource;
			}
			set
			{
				navigationSource = value;
			}
		}

		internal SelectedPropertiesNode SelectedProperties => selectedProperties;

		internal ODataUri ODataUri => odataUri;

		internal bool SkipWriting => skipWriting;

		internal Scope(WriterState state, ODataItem item, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, bool skipWriting, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
		{
			this.state = state;
			this.item = item;
			this.resourceType = resourceType;
			this.navigationSource = navigationSource;
			this.skipWriting = skipWriting;
			this.selectedProperties = selectedProperties;
			this.odataUri = odataUri;
		}
	}

	internal abstract class ResourceSetScope : Scope
	{
		private readonly ODataResourceSerializationInfo serializationInfo;

		private int resourceCount;

		private InstanceAnnotationWriteTracker instanceAnnotationWriteTracker;

		private ODataResourceTypeContext typeContext;

		internal int ResourceCount
		{
			get
			{
				return resourceCount;
			}
			set
			{
				resourceCount = value;
			}
		}

		internal InstanceAnnotationWriteTracker InstanceAnnotationWriteTracker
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

		internal ResourceSetScope(ODataResourceSet resourceSet, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, bool skipWriting, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
			: base(WriterState.ResourceSet, resourceSet, navigationSource, resourceType, skipWriting, selectedProperties, odataUri)
		{
			serializationInfo = resourceSet.SerializationInfo;
		}

		internal ODataResourceTypeContext GetOrCreateTypeContext(bool writingResponse)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			if (typeContext == null)
			{
				bool throwIfMissingTypeInfo = writingResponse && (base.ResourceType == null || (int)((IEdmType)base.ResourceType).TypeKind == 2);
				typeContext = ODataResourceTypeContext.Create(serializationInfo, base.NavigationSource, EdmTypeWriterResolver.Instance.GetElementType(base.NavigationSource), base.ResourceType, throwIfMissingTypeInfo);
			}
			return typeContext;
		}
	}

	internal class ResourceScope : Scope
	{
		private readonly IDuplicatePropertyNameChecker duplicatePropertyNameChecker;

		private readonly ODataResourceSerializationInfo serializationInfo;

		private IEdmStructuredType resourceTypeFromMetadata;

		private ODataResourceTypeContext typeContext;

		private InstanceAnnotationWriteTracker instanceAnnotationWriteTracker;

		public IEdmStructuredType ResourceTypeFromMetadata
		{
			get
			{
				return resourceTypeFromMetadata;
			}
			internal set
			{
				resourceTypeFromMetadata = value;
			}
		}

		public ODataResourceSerializationInfo SerializationInfo => serializationInfo;

		internal IDuplicatePropertyNameChecker DuplicatePropertyNameChecker => duplicatePropertyNameChecker;

		internal InstanceAnnotationWriteTracker InstanceAnnotationWriteTracker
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

		internal ResourceScope(ODataResource resource, ODataResourceSerializationInfo serializationInfo, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, bool skipWriting, ODataMessageWriterSettings writerSettings, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
			: base(WriterState.Resource, resource, navigationSource, resourceType, skipWriting, selectedProperties, odataUri)
		{
			if (resource != null)
			{
				duplicatePropertyNameChecker = writerSettings.Validator.CreateDuplicatePropertyNameChecker();
			}
			this.serializationInfo = serializationInfo;
		}

		public ODataResourceTypeContext GetOrCreateTypeContext(bool writingResponse)
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Invalid comparison between Unknown and I4
			if (typeContext == null)
			{
				IEdmStructuredType val = ResourceTypeFromMetadata ?? base.ResourceType;
				bool throwIfMissingTypeInfo = writingResponse && (val == null || (int)((IEdmType)val).TypeKind == 2);
				typeContext = ODataResourceTypeContext.Create(serializationInfo, base.NavigationSource, EdmTypeWriterResolver.Instance.GetElementType(base.NavigationSource), val, throwIfMissingTypeInfo);
			}
			return typeContext;
		}
	}

	internal class NestedResourceInfoScope : Scope
	{
		internal NestedResourceInfoScope(WriterState writerState, ODataNestedResourceInfo navLink, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, bool skipWriting, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
			: base(writerState, navLink, navigationSource, resourceType, skipWriting, selectedProperties, odataUri)
		{
		}

		internal virtual NestedResourceInfoScope Clone(WriterState newWriterState)
		{
			return new NestedResourceInfoScope(newWriterState, (ODataNestedResourceInfo)base.Item, base.NavigationSource, base.ResourceType, base.SkipWriting, base.SelectedProperties, base.ODataUri);
		}
	}

	protected readonly IWriterValidator WriterValidator;

	private readonly ODataOutputContext outputContext;

	private readonly bool writingResourceSet;

	private readonly bool writingDelta;

	private readonly IODataReaderWriterListener listener;

	private readonly ScopeStack scopeStack = new ScopeStack();

	private readonly ResourceSetWithoutExpectedTypeValidator resourceSetValidator;

	private int currentResourceDepth;

	protected Scope CurrentScope => scopeStack.Peek();

	protected WriterState State => CurrentScope.State;

	protected bool SkipWriting => CurrentScope.SkipWriting;

	protected bool IsTopLevel => scopeStack.Count == 2;

	protected int ScopeLevel => scopeStack.Count;

	protected ODataNestedResourceInfo ParentNestedResourceInfo
	{
		get
		{
			Scope parentOrNull = scopeStack.ParentOrNull;
			if (parentOrNull != null)
			{
				return parentOrNull.Item as ODataNestedResourceInfo;
			}
			return null;
		}
	}

	protected ODataNestedResourceInfo BelongingNestedResourceInfo
	{
		get
		{
			Scope parentOrNull = scopeStack.ParentOrNull;
			if (parentOrNull is NestedResourceInfoScope)
			{
				return parentOrNull.Item as ODataNestedResourceInfo;
			}
			if (parentOrNull is ResourceSetScope)
			{
				parentOrNull = scopeStack.ParentOfParent;
				if (parentOrNull != null)
				{
					return parentOrNull.Item as ODataNestedResourceInfo;
				}
				return null;
			}
			return null;
		}
	}

	protected IEdmStructuredType ParentResourceType
	{
		get
		{
			Scope parent = scopeStack.Parent;
			return parent.ResourceType;
		}
	}

	protected IEdmNavigationSource ParentResourceNavigationSource
	{
		get
		{
			Scope parent = scopeStack.Parent;
			return parent.NavigationSource;
		}
	}

	protected Scope ParentScope => scopeStack.Scopes.Skip(1).First();

	protected int ResourceSetScopeResourceCount => ((ResourceSetScope)CurrentScope).ResourceCount;

	protected IDuplicatePropertyNameChecker DuplicatePropertyNameChecker
	{
		get
		{
			ResourceScope resourceScope;
			switch (State)
			{
			case WriterState.Resource:
				resourceScope = (ResourceScope)CurrentScope;
				break;
			case WriterState.NestedResourceInfo:
			case WriterState.NestedResourceInfoWithContent:
				resourceScope = (ResourceScope)scopeStack.Parent;
				break;
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataWriterCore_PropertyAndAnnotationCollector));
			}
			return resourceScope.DuplicatePropertyNameChecker;
		}
	}

	protected IEdmStructuredType ResourceType => CurrentScope.ResourceType;

	protected NestedResourceInfoScope ParentNestedResourceInfoScope
	{
		get
		{
			Scope scope = scopeStack.Parent;
			if (scope.State == WriterState.Start)
			{
				return null;
			}
			if (scope.State == WriterState.ResourceSet)
			{
				scope = scopeStack.ParentOfParent;
				if (scope.State == WriterState.Start)
				{
					return null;
				}
			}
			if (scope.State == WriterState.NestedResourceInfoWithContent)
			{
				return (NestedResourceInfoScope)scope;
			}
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataWriterCore_ParentNestedResourceInfoScope));
		}
	}

	private ResourceSetWithoutExpectedTypeValidator CurrentResourceSetValidator
	{
		get
		{
			if (scopeStack.Count != 3)
			{
				return null;
			}
			return resourceSetValidator;
		}
	}

	protected ODataWriterCore(ODataOutputContext outputContext, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, bool writingResourceSet, bool writingDelta = false, IODataReaderWriterListener listener = null)
	{
		this.outputContext = outputContext;
		this.writingResourceSet = writingResourceSet;
		this.writingDelta = writingDelta;
		WriterValidator = outputContext.WriterValidator;
		if (this.writingResourceSet && this.outputContext.Model.IsUserModel())
		{
			resourceSetValidator = new ResourceSetWithoutExpectedTypeValidator();
		}
		if (navigationSource != null && resourceType == null)
		{
			resourceType = (IEdmStructuredType)(object)this.outputContext.EdmTypeResolver.GetElementType(navigationSource);
		}
		ODataUri oDataUri = outputContext.MessageWriterSettings.ODataUri.Clone();
		if (!writingResourceSet && oDataUri != null && oDataUri.Path != null)
		{
			oDataUri.Path = oDataUri.Path.TrimEndingKeySegment();
		}
		this.listener = listener;
		scopeStack.Push(new Scope(WriterState.Start, null, navigationSource, resourceType, skipWriting: false, outputContext.MessageWriterSettings.SelectedProperties, oDataUri));
	}

	public sealed override void Flush()
	{
		VerifyCanFlush(synchronousCall: true);
		try
		{
			FlushSynchronously();
		}
		catch
		{
			EnterScope(WriterState.Error, null);
			throw;
		}
	}

	public sealed override Task FlushAsync()
	{
		VerifyCanFlush(synchronousCall: false);
		return FlushAsynchronously().FollowOnFaultWith(delegate
		{
			EnterScope(WriterState.Error, null);
		});
	}

	public sealed override void WriteStart(ODataResourceSet resourceSet)
	{
		VerifyCanWriteStartResourceSet(synchronousCall: true, resourceSet);
		WriteStartResourceSetImplementation(resourceSet);
	}

	public sealed override Task WriteStartAsync(ODataResourceSet resourceSet)
	{
		VerifyCanWriteStartResourceSet(synchronousCall: false, resourceSet);
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			WriteStartResourceSetImplementation(resourceSet);
		});
	}

	public sealed override void WriteStart(ODataResource resource)
	{
		VerifyCanWriteStartResource(synchronousCall: true, resource);
		WriteStartResourceImplementation(resource);
	}

	public sealed override Task WriteStartAsync(ODataResource resource)
	{
		VerifyCanWriteStartResource(synchronousCall: false, resource);
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			WriteStartResourceImplementation(resource);
		});
	}

	public sealed override void WriteStart(ODataNestedResourceInfo nestedResourceInfo)
	{
		VerifyCanWriteStartNestedResourceInfo(synchronousCall: true, nestedResourceInfo);
		WriteStartNestedResourceInfoImplementation(nestedResourceInfo);
	}

	public sealed override Task WriteStartAsync(ODataNestedResourceInfo nestedResourceInfo)
	{
		VerifyCanWriteStartNestedResourceInfo(synchronousCall: false, nestedResourceInfo);
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			WriteStartNestedResourceInfoImplementation(nestedResourceInfo);
		});
	}

	public sealed override void WriteEnd()
	{
		VerifyCanWriteEnd(synchronousCall: true);
		WriteEndImplementation();
		if (CurrentScope.State == WriterState.Completed)
		{
			Flush();
		}
	}

	public sealed override Task WriteEndAsync()
	{
		VerifyCanWriteEnd(synchronousCall: false);
		return TaskUtils.GetTaskForSynchronousOperation(WriteEndImplementation).FollowOnSuccessWithTask((Task task) => (CurrentScope.State == WriterState.Completed) ? FlushAsync() : TaskUtils.CompletedTask);
	}

	public sealed override void WriteEntityReferenceLink(ODataEntityReferenceLink entityReferenceLink)
	{
		VerifyCanWriteEntityReferenceLink(entityReferenceLink, synchronousCall: true);
		WriteEntityReferenceLinkImplementation(entityReferenceLink);
	}

	public sealed override Task WriteEntityReferenceLinkAsync(ODataEntityReferenceLink entityReferenceLink)
	{
		VerifyCanWriteEntityReferenceLink(entityReferenceLink, synchronousCall: false);
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			WriteEntityReferenceLinkImplementation(entityReferenceLink);
		});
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

	protected ResourceScope GetParentResourceScope()
	{
		ScopeStack scopeStack = new ScopeStack();
		Scope scope = null;
		if (this.scopeStack.Count > 0)
		{
			scopeStack.Push(this.scopeStack.Pop());
		}
		while (this.scopeStack.Count > 0)
		{
			Scope scope2 = this.scopeStack.Pop();
			scopeStack.Push(scope2);
			if (scope2 is ResourceScope)
			{
				scope = scope2;
				break;
			}
		}
		while (scopeStack.Count > 0)
		{
			Scope scope3 = scopeStack.Pop();
			this.scopeStack.Push(scope3);
		}
		return scope as ResourceScope;
	}

	protected static bool IsErrorState(WriterState state)
	{
		return state == WriterState.Error;
	}

	protected abstract void VerifyNotDisposed();

	protected abstract void FlushSynchronously();

	protected abstract Task FlushAsynchronously();

	protected abstract void StartPayload();

	protected abstract void StartResource(ODataResource resource);

	protected abstract void EndResource(ODataResource resource);

	protected abstract void StartResourceSet(ODataResourceSet resourceSet);

	protected abstract void EndPayload();

	protected abstract void EndResourceSet(ODataResourceSet resourceSet);

	protected abstract void WriteDeferredNestedResourceInfo(ODataNestedResourceInfo nestedResourceInfo);

	protected abstract void StartNestedResourceInfoWithContent(ODataNestedResourceInfo nestedResourceInfo);

	protected abstract void EndNestedResourceInfoWithContent(ODataNestedResourceInfo nestedResourceInfo);

	protected abstract void WriteEntityReferenceInNavigationLinkContent(ODataNestedResourceInfo parentNestedResourceInfo, ODataEntityReferenceLink entityReferenceLink);

	protected abstract ResourceSetScope CreateResourceSetScope(ODataResourceSet resourceSet, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, bool skipWriting, SelectedPropertiesNode selectedProperties, ODataUri odataUri, bool isUndeclared);

	protected abstract ResourceScope CreateResourceScope(ODataResource resource, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, bool skipWriting, SelectedPropertiesNode selectedProperties, ODataUri odataUri, bool isUndeclared);

	protected ODataResourceSerializationInfo GetResourceSerializationInfo(ODataResource resource)
	{
		ODataResourceSerializationInfo oDataResourceSerializationInfo = resource?.SerializationInfo;
		if (oDataResourceSerializationInfo != null)
		{
			return oDataResourceSerializationInfo;
		}
		if (CurrentScope is ResourceSetScope resourceSetScope)
		{
			ODataResourceSet oDataResourceSet = (ODataResourceSet)resourceSetScope.Item;
			return oDataResourceSet.SerializationInfo;
		}
		return null;
	}

	protected virtual NestedResourceInfoScope CreateNestedResourceInfoScope(WriterState writerState, ODataNestedResourceInfo navLink, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, bool skipWriting, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
	{
		return new NestedResourceInfoScope(writerState, navLink, navigationSource, resourceType, skipWriting, selectedProperties, odataUri);
	}

	protected virtual void PrepareResourceForWriteStart(ResourceScope resourceScope, ODataResource resource, bool writingResponse, SelectedPropertiesNode selectedProperties)
	{
	}

	protected IEdmStructuredType GetResourceType(ODataResource resource)
	{
		return TypeNameOracle.ResolveAndValidateTypeFromTypeName(outputContext.Model, CurrentScope.ResourceType, resource.TypeName, WriterValidator);
	}

	protected IEdmStructuredType GetResourceSetType(ODataResourceSet resourceSet)
	{
		return TypeNameOracle.ResolveAndValidateTypeFromTypeName(outputContext.Model, CurrentScope.ResourceType, EdmLibraryExtensions.GetCollectionItemTypeName(resourceSet.TypeName), WriterValidator);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "An instance field is used in a debug assert.")]
	protected void ValidateNoDeltaLinkForExpandedResourceSet(ODataResourceSet resourceSet)
	{
		if (resourceSet.DeltaLink != null)
		{
			throw new ODataException(Strings.ODataWriterCore_DeltaLinkNotSupportedOnExpandedResourceSet);
		}
	}

	private void VerifyCanWriteStartResourceSet(bool synchronousCall, ODataResourceSet resourceSet)
	{
		ExceptionUtils.CheckArgumentNotNull(resourceSet, "resourceSet");
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
		StartPayloadInStartState();
	}

	private void WriteStartResourceSetImplementation(ODataResourceSet resourceSet)
	{
		CheckForNestedResourceInfoWithContent(ODataPayloadKind.ResourceSet, resourceSet);
		EnterScope(WriterState.ResourceSet, resourceSet);
		if (SkipWriting)
		{
			return;
		}
		InterceptException(delegate
		{
			if (resourceSet.Count.HasValue && !outputContext.WritingResponse)
			{
				ThrowODataException(Strings.ODataWriterCore_QueryCountInRequest, resourceSet);
			}
			StartResourceSet(resourceSet);
		});
	}

	private void VerifyCanWriteStartResource(bool synchronousCall, ODataResource resource)
	{
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
	}

	private void WriteStartResourceImplementation(ODataResource resource)
	{
		StartPayloadInStartState();
		CheckForNestedResourceInfoWithContent(ODataPayloadKind.Resource, resource);
		EnterScope(WriterState.Resource, resource);
		if (SkipWriting)
		{
			return;
		}
		IncreaseResourceDepth();
		InterceptException(delegate
		{
			if (resource != null)
			{
				ResourceScope resourceScope = (ResourceScope)CurrentScope;
				IEdmStructuredType resourceType = GetResourceType(resource);
				NestedResourceInfoScope parentNestedResourceInfoScope = ParentNestedResourceInfoScope;
				if (parentNestedResourceInfoScope != null)
				{
					WriterValidator.ValidateResourceInNestedResourceInfo(resourceType, parentNestedResourceInfoScope.ResourceType);
					resourceScope.ResourceTypeFromMetadata = parentNestedResourceInfoScope.ResourceType;
				}
				else
				{
					resourceScope.ResourceTypeFromMetadata = ParentScope.ResourceType;
					if (CurrentResourceSetValidator != null)
					{
						CurrentResourceSetValidator.ValidateResource(resourceType);
					}
				}
				resourceScope.ResourceType = resourceType;
				PrepareResourceForWriteStart(resourceScope, resource, outputContext.WritingResponse, resourceScope.SelectedProperties);
			}
			StartResource(resource);
		});
	}

	private void VerifyCanWriteStartNestedResourceInfo(bool synchronousCall, ODataNestedResourceInfo nestedResourceInfo)
	{
		ExceptionUtils.CheckArgumentNotNull(nestedResourceInfo, "nestedResourceInfo");
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
	}

	private void WriteStartNestedResourceInfoImplementation(ODataNestedResourceInfo nestedResourceInfo)
	{
		EnterScope(WriterState.NestedResourceInfo, nestedResourceInfo);
		ODataResource oDataResource = (ODataResource)scopeStack.Parent.Item;
		if (oDataResource.MetadataBuilder != null)
		{
			nestedResourceInfo.MetadataBuilder = oDataResource.MetadataBuilder;
		}
	}

	private void VerifyCanWriteEnd(bool synchronousCall)
	{
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
	}

	private void WriteEndImplementation()
	{
		InterceptException(delegate
		{
			Scope currentScope = CurrentScope;
			switch (currentScope.State)
			{
			case WriterState.Resource:
				if (!SkipWriting)
				{
					ODataResource resource = (ODataResource)currentScope.Item;
					EndResource(resource);
					DecreaseResourceDepth();
				}
				break;
			case WriterState.ResourceSet:
				if (!SkipWriting)
				{
					ODataResourceSet resourceSet = (ODataResourceSet)currentScope.Item;
					WriterValidationUtils.ValidateResourceSetAtEnd(resourceSet, !outputContext.WritingResponse);
					EndResourceSet(resourceSet);
				}
				break;
			case WriterState.NestedResourceInfo:
				if (!outputContext.WritingResponse)
				{
					throw new ODataException(Strings.ODataWriterCore_DeferredLinkInRequest);
				}
				if (!SkipWriting)
				{
					ODataNestedResourceInfo oDataNestedResourceInfo2 = (ODataNestedResourceInfo)currentScope.Item;
					DuplicatePropertyNameChecker.ValidatePropertyUniqueness(oDataNestedResourceInfo2);
					WriteDeferredNestedResourceInfo(oDataNestedResourceInfo2);
					MarkNestedResourceInfoAsProcessed(oDataNestedResourceInfo2);
				}
				break;
			case WriterState.NestedResourceInfoWithContent:
				if (!SkipWriting)
				{
					ODataNestedResourceInfo oDataNestedResourceInfo = (ODataNestedResourceInfo)currentScope.Item;
					EndNestedResourceInfoWithContent(oDataNestedResourceInfo);
					MarkNestedResourceInfoAsProcessed(oDataNestedResourceInfo);
				}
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

	private void MarkNestedResourceInfoAsProcessed(ODataNestedResourceInfo link)
	{
		ODataResource oDataResource = (ODataResource)scopeStack.Parent.Item;
		oDataResource.MetadataBuilder.MarkNestedResourceInfoProcessed(link.Name);
	}

	private void VerifyCanWriteEntityReferenceLink(ODataEntityReferenceLink entityReferenceLink, bool synchronousCall)
	{
		ExceptionUtils.CheckArgumentNotNull(entityReferenceLink, "entityReferenceLink");
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
	}

	private void WriteEntityReferenceLinkImplementation(ODataEntityReferenceLink entityReferenceLink)
	{
		if (outputContext.WritingResponse)
		{
			ThrowODataException(Strings.ODataWriterCore_EntityReferenceLinkInResponse, null);
		}
		CheckForNestedResourceInfoWithContent(ODataPayloadKind.EntityReferenceLink, null);
		if (!SkipWriting)
		{
			InterceptException(delegate
			{
				WriterValidationUtils.ValidateEntityReferenceLink(entityReferenceLink);
				WriteEntityReferenceInNavigationLinkContent((ODataNestedResourceInfo)CurrentScope.Item, entityReferenceLink);
			});
		}
	}

	private void VerifyCanFlush(bool synchronousCall)
	{
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
	}

	private void VerifyCallAllowed(bool synchronousCall)
	{
		if (synchronousCall)
		{
			if (!outputContext.Synchronous)
			{
				throw new ODataException(Strings.ODataWriterCore_SyncCallOnAsyncWriter);
			}
		}
		else if (outputContext.Synchronous)
		{
			throw new ODataException(Strings.ODataWriterCore_AsyncCallOnSyncWriter);
		}
	}

	private void ThrowODataException(string errorMessage, ODataItem item)
	{
		EnterScope(WriterState.Error, item);
		throw new ODataException(errorMessage);
	}

	private void StartPayloadInStartState()
	{
		if (State == WriterState.Start)
		{
			InterceptException(StartPayload);
		}
	}

	private void CheckForNestedResourceInfoWithContent(ODataPayloadKind contentPayloadKind, ODataItem contentPayload)
	{
		Scope currentScope = CurrentScope;
		if (currentScope.State == WriterState.NestedResourceInfo || currentScope.State == WriterState.NestedResourceInfoWithContent)
		{
			ODataNestedResourceInfo currentNestedResourceInfo = (ODataNestedResourceInfo)currentScope.Item;
			InterceptException(delegate
			{
				if (ParentResourceType != null)
				{
					IEdmProperty obj = ParentResourceType.FindProperty(currentNestedResourceInfo.Name);
					IEdmStructuralProperty val = (IEdmStructuralProperty)(object)((obj is IEdmStructuralProperty) ? obj : null);
					if (val != null)
					{
						CurrentScope.ResourceType = ExtensionMethods.ToStructuredType(((IEdmProperty)val).Type);
						IEdmNavigationSource parentResourceNavigationSource = ParentResourceNavigationSource;
						CurrentScope.NavigationSource = parentResourceNavigationSource;
					}
					else
					{
						IEdmNavigationProperty val2 = WriterValidator.ValidateNestedResourceInfo(currentNestedResourceInfo, ParentResourceType, contentPayloadKind);
						if (val2 != null)
						{
							CurrentScope.ResourceType = (IEdmStructuredType)(object)ExtensionMethods.ToEntityType(val2);
							IEdmNavigationSource parentResourceNavigationSource2 = ParentResourceNavigationSource;
							if (CurrentScope.NavigationSource == null)
							{
								CurrentScope.NavigationSource = parentResourceNavigationSource2?.FindNavigationTarget(val2, BindingPathHelper.MatchBindingPath, CurrentScope.ODataUri.Path.ToList(), out var _);
							}
						}
					}
				}
			});
			if (currentScope.State == WriterState.NestedResourceInfoWithContent)
			{
				if (outputContext.WritingResponse || currentNestedResourceInfo.IsCollection != true)
				{
					ThrowODataException(Strings.ODataWriterCore_MultipleItemsInNestedResourceInfoWithContent, currentNestedResourceInfo);
				}
				return;
			}
			PromoteNestedResourceInfoScope(contentPayload);
			if (SkipWriting)
			{
				return;
			}
			InterceptException(delegate
			{
				if ((currentNestedResourceInfo.SerializationInfo == null || !currentNestedResourceInfo.SerializationInfo.IsComplex) && (CurrentScope.ResourceType == null || ((IEdmType)(object)CurrentScope.ResourceType).IsEntityOrEntityCollectionType()))
				{
					DuplicatePropertyNameChecker.ValidatePropertyUniqueness(currentNestedResourceInfo);
					StartNestedResourceInfoWithContent(currentNestedResourceInfo);
				}
			});
		}
		else if (contentPayloadKind == ODataPayloadKind.EntityReferenceLink)
		{
			ThrowODataException(Strings.ODataWriterCore_EntityReferenceLinkWithoutNavigationLink, null);
		}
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

	private void IncreaseResourceDepth()
	{
		currentResourceDepth++;
		if (currentResourceDepth > outputContext.MessageWriterSettings.MessageQuotas.MaxNestingDepth)
		{
			ThrowODataException(Strings.ValidationUtils_MaxDepthOfNestedEntriesExceeded(outputContext.MessageWriterSettings.MessageQuotas.MaxNestingDepth), null);
		}
	}

	private void DecreaseResourceDepth()
	{
		currentResourceDepth--;
	}

	private void NotifyListener(WriterState newState)
	{
		if (listener != null)
		{
			if (IsErrorState(newState))
			{
				listener.OnException();
			}
			else if (newState == WriterState.Completed)
			{
				listener.OnCompleted();
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "Debug only cast.")]
	private void EnterScope(WriterState newState, ODataItem item)
	{
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Expected I4, but got Unknown
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected O, but got Unknown
		InterceptException(delegate
		{
			ValidateTransition(newState);
		});
		bool flag = SkipWriting;
		Scope currentScope = CurrentScope;
		IEdmNavigationSource val = null;
		IEdmStructuredType val2 = null;
		SelectedPropertiesNode selectedProperties = currentScope.SelectedProperties;
		ODataUri oDataUri = currentScope.ODataUri.Clone();
		if (oDataUri.Path == null)
		{
			oDataUri.Path = new ODataPath();
		}
		WriterState state = currentScope.State;
		if (newState == WriterState.Resource || newState == WriterState.ResourceSet)
		{
			val = currentScope.NavigationSource;
			val2 = currentScope.ResourceType;
			if (val2 == null && (state == WriterState.Start || state == WriterState.NestedResourceInfo || state == WriterState.NestedResourceInfoWithContent) && newState == WriterState.ResourceSet && item is ODataResourceSet { TypeName: not null } oDataResourceSet && outputContext.Model.IsUserModel())
			{
				IEdmType obj = TypeNameOracle.ResolveAndValidateTypeName(outputContext.Model, oDataResourceSet.TypeName, (EdmTypeKind)4, false, outputContext.WriterValidator);
				IEdmCollectionType val3 = (IEdmCollectionType)(object)((obj is IEdmCollectionType) ? obj : null);
				if (val3 != null)
				{
					IEdmType definition = val3.ElementType.Definition;
					val2 = (IEdmStructuredType)(object)((definition is IEdmStructuredType) ? definition : null);
				}
			}
		}
		if (writingDelta)
		{
			flag = state == WriterState.Start && newState == WriterState.Resource;
		}
		if (state == WriterState.Resource && newState == WriterState.NestedResourceInfo)
		{
			ODataNestedResourceInfo oDataNestedResourceInfo = (ODataNestedResourceInfo)item;
			if (!flag)
			{
				selectedProperties = currentScope.SelectedProperties.GetSelectedPropertiesForNavigationProperty(currentScope.ResourceType, oDataNestedResourceInfo.Name);
				if (outputContext.WritingResponse)
				{
					ODataPath oDataPath = oDataUri.Path;
					IEdmStructuredType resourceType = currentScope.ResourceType;
					ResourceScope resourceScope = currentScope as ResourceScope;
					TypeSegment typeSegment = null;
					if (resourceScope.ResourceTypeFromMetadata != resourceType)
					{
						typeSegment = new TypeSegment((IEdmType)(object)resourceType, null);
					}
					IEdmProperty obj2 = WriterValidator.ValidatePropertyDefined(oDataNestedResourceInfo.Name, resourceType);
					IEdmStructuralProperty val4 = (IEdmStructuralProperty)(object)((obj2 is IEdmStructuralProperty) ? obj2 : null);
					if (val4 != null)
					{
						oDataPath = AppendEntitySetKeySegment(oDataPath, throwIfFail: false);
						val2 = ExtensionMethods.ToStructuredType(((IEdmProperty)val4).Type);
						val = null;
						if (typeSegment != null)
						{
							oDataPath.Add(typeSegment);
						}
						oDataPath = oDataPath.AppendPropertySegment(val4);
					}
					else
					{
						IEdmNavigationProperty val5 = WriterValidator.ValidateNestedResourceInfo(oDataNestedResourceInfo, resourceType, null);
						if (val5 != null)
						{
							val2 = (IEdmStructuredType)(object)ExtensionMethods.ToEntityType(val5);
							IEdmNavigationSource navigationSource = currentScope.NavigationSource;
							if (typeSegment != null)
							{
								oDataPath.Add(typeSegment);
							}
							val = navigationSource?.FindNavigationTarget(val5, BindingPathHelper.MatchBindingPath, oDataPath.ToList(), out var _);
							SelectExpandClause selectAndExpand = oDataUri.SelectAndExpand;
							TypeSegment typeSegment2 = null;
							if (selectAndExpand != null)
							{
								selectAndExpand.GetSubSelectExpandClause(oDataNestedResourceInfo.Name, out var subSelectExpand, out typeSegment2);
								oDataUri.SelectAndExpand = subSelectExpand;
							}
							EdmNavigationSourceKind val6 = ExtensionMethods.NavigationSourceKind(val);
							switch (val6 - 1)
							{
							case 2:
							{
								if (oDataPath.Count == 0)
								{
									throw new ODataException(Strings.ODataWriterCore_PathInODataUriMustBeSetWhenWritingContainedElement);
								}
								oDataPath = AppendEntitySetKeySegment(oDataPath, throwIfFail: true);
								if (oDataPath != null && typeSegment2 != null)
								{
									oDataPath.Add(typeSegment2);
								}
								IEdmContainedEntitySet val7 = (IEdmContainedEntitySet)val;
								oDataPath = oDataPath.AppendNavigationPropertySegment(val7.NavigationProperty, (IEdmNavigationSource)(object)val7);
								break;
							}
							case 0:
								oDataPath = new ODataPath(new EntitySetSegment((IEdmEntitySet)(object)((val is IEdmEntitySet) ? val : null)));
								break;
							case 1:
								oDataPath = new ODataPath(new SingletonSegment((IEdmSingleton)(object)((val is IEdmSingleton) ? val : null)));
								break;
							default:
								oDataPath = null;
								break;
							}
						}
					}
					oDataUri.Path = oDataPath;
				}
			}
		}
		else if (newState == WriterState.Resource && state == WriterState.ResourceSet)
		{
			((ResourceSetScope)currentScope).ResourceCount++;
		}
		if (val == null)
		{
			val = CurrentScope.NavigationSource ?? oDataUri.Path.TargetNavigationSource();
		}
		PushScope(newState, item, val, val2, flag, selectedProperties, oDataUri);
		NotifyListener(newState);
	}

	private ODataPath AppendEntitySetKeySegment(ODataPath odataPath, bool throwIfFail)
	{
		ODataPath oDataPath = odataPath;
		try
		{
			if (EdmExtensionMethods.HasKey(CurrentScope.NavigationSource, CurrentScope.ResourceType))
			{
				IEdmStructuredType resourceType = CurrentScope.ResourceType;
				IEdmEntityType val = (IEdmEntityType)(object)((resourceType is IEdmEntityType) ? resourceType : null);
				ODataResource resource = CurrentScope.Item as ODataResource;
				KeyValuePair<string, object>[] keyProperties = ODataResourceMetadataContext.GetKeyProperties(resource, GetResourceSerializationInfo(resource), val);
				oDataPath = oDataPath.AppendKeySegment(keyProperties, val, CurrentScope.NavigationSource);
			}
		}
		catch (ODataException)
		{
			if (throwIfFail)
			{
				throw;
			}
		}
		return oDataPath;
	}

	private void LeaveScope()
	{
		scopeStack.Pop();
		if (scopeStack.Count == 1)
		{
			Scope scope = scopeStack.Pop();
			PushScope(WriterState.Completed, null, scope.NavigationSource, scope.ResourceType, skipWriting: false, scope.SelectedProperties, scope.ODataUri);
			InterceptException(EndPayload);
			NotifyListener(WriterState.Completed);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "Second cast only in debug.")]
	private void PromoteNestedResourceInfoScope(ODataItem content)
	{
		ValidateTransition(WriterState.NestedResourceInfoWithContent);
		NestedResourceInfoScope nestedResourceInfoScope = (NestedResourceInfoScope)scopeStack.Pop();
		NestedResourceInfoScope nestedResourceInfoScope2 = nestedResourceInfoScope.Clone(WriterState.NestedResourceInfoWithContent);
		scopeStack.Push(nestedResourceInfoScope2);
		if (nestedResourceInfoScope2.ResourceType == null && content != null && !SkipWriting)
		{
			ODataResource oDataResource = content as ODataResource;
			nestedResourceInfoScope2.ResourceType = ((oDataResource != null) ? GetResourceType(oDataResource) : GetResourceSetType(content as ODataResourceSet));
		}
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "All the transition checks are encapsulated in this method.")]
	private void ValidateTransition(WriterState newState)
	{
		if (!IsErrorState(State) && IsErrorState(newState))
		{
			return;
		}
		switch (State)
		{
		case WriterState.Start:
			if (newState != WriterState.ResourceSet && newState != WriterState.Resource)
			{
				throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromStart(State.ToString(), newState.ToString()));
			}
			if (newState == WriterState.ResourceSet && !writingResourceSet)
			{
				throw new ODataException(Strings.ODataWriterCore_CannotWriteTopLevelResourceSetWithResourceWriter);
			}
			if (newState == WriterState.Resource && writingResourceSet)
			{
				throw new ODataException(Strings.ODataWriterCore_CannotWriteTopLevelResourceWithResourceSetWriter);
			}
			break;
		case WriterState.Resource:
			if (CurrentScope.Item == null)
			{
				throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromNullResource(State.ToString(), newState.ToString()));
			}
			if (newState != WriterState.NestedResourceInfo)
			{
				throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromResource(State.ToString(), newState.ToString()));
			}
			break;
		case WriterState.ResourceSet:
			if (newState != WriterState.Resource)
			{
				throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromResourceSet(State.ToString(), newState.ToString()));
			}
			break;
		case WriterState.NestedResourceInfo:
			if (newState != WriterState.NestedResourceInfoWithContent)
			{
				throw new ODataException(Strings.ODataWriterCore_InvalidStateTransition(State.ToString(), newState.ToString()));
			}
			break;
		case WriterState.NestedResourceInfoWithContent:
			if (newState != WriterState.ResourceSet && newState != WriterState.Resource)
			{
				throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromExpandedLink(State.ToString(), newState.ToString()));
			}
			break;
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

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "Debug.Assert check only.")]
	private void PushScope(WriterState state, ODataItem item, IEdmNavigationSource navigationSource, IEdmStructuredType resourceType, bool skipWriting, SelectedPropertiesNode selectedProperties, ODataUri odataUri)
	{
		bool isUndeclared = false;
		if ((state == WriterState.Resource || state == WriterState.ResourceSet) && (CurrentScope.State == WriterState.NestedResourceInfo || CurrentScope.State == WriterState.NestedResourceInfoWithContent))
		{
			isUndeclared = IsUndeclared(CurrentScope.Item as ODataNestedResourceInfo);
		}
		Scope scope;
		switch (state)
		{
		case WriterState.Resource:
			scope = CreateResourceScope((ODataResource)item, navigationSource, resourceType, skipWriting, selectedProperties, odataUri, isUndeclared);
			break;
		case WriterState.ResourceSet:
			scope = CreateResourceSetScope((ODataResourceSet)item, navigationSource, resourceType, skipWriting, selectedProperties, odataUri, isUndeclared);
			break;
		case WriterState.NestedResourceInfo:
		case WriterState.NestedResourceInfoWithContent:
			scope = CreateNestedResourceInfoScope(state, (ODataNestedResourceInfo)item, navigationSource, resourceType, skipWriting, selectedProperties, odataUri);
			break;
		case WriterState.Start:
		case WriterState.Completed:
		case WriterState.Error:
			scope = new Scope(state, item, navigationSource, resourceType, skipWriting, selectedProperties, odataUri);
			break;
		default:
		{
			string message = Strings.General_InternalError(InternalErrorCodes.ODataWriterCore_Scope_Create_UnreachableCodePath);
			throw new ODataException(message);
		}
		}
		scopeStack.Push(scope);
	}

	private bool IsUndeclared(ODataNestedResourceInfo nestedResourceInfo)
	{
		if (nestedResourceInfo.SerializationInfo != null)
		{
			return nestedResourceInfo.SerializationInfo.IsUndeclared;
		}
		if (ParentResourceType != null)
		{
			return ParentResourceType.FindProperty((CurrentScope.Item as ODataNestedResourceInfo).Name) == null;
		}
		return false;
	}
}
