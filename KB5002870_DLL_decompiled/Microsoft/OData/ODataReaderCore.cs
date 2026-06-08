using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal abstract class ODataReaderCore : ODataReader
{
	protected internal class Scope
	{
		private readonly ODataReaderState state;

		private readonly ODataItem item;

		private readonly ODataUri odataUri;

		internal ODataReaderState State => state;

		internal ODataItem Item => item;

		internal ODataUri ODataUri => odataUri;

		internal IEdmNavigationSource NavigationSource { get; set; }

		internal IEdmStructuredType ResourceType { get; set; }

		[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "Debug.Assert check only.")]
		internal Scope(ODataReaderState state, ODataItem item, IEdmNavigationSource navigationSource, IEdmStructuredType expectedResourceType, ODataUri odataUri)
		{
			this.state = state;
			this.item = item;
			ResourceType = expectedResourceType;
			NavigationSource = navigationSource;
			this.odataUri = odataUri;
		}
	}

	private readonly ODataInputContext inputContext;

	private readonly bool readingResourceSet;

	private readonly bool readingDelta;

	private readonly Stack<Scope> scopes = new Stack<Scope>();

	private readonly IODataReaderWriterListener listener;

	private readonly ResourceSetWithoutExpectedTypeValidator resourceSetValidator;

	private int currentResourceDepth;

	public sealed override ODataReaderState State
	{
		get
		{
			inputContext.VerifyNotDisposed();
			return scopes.Peek().State;
		}
	}

	public sealed override ODataItem Item
	{
		get
		{
			inputContext.VerifyNotDisposed();
			return scopes.Peek().Item;
		}
	}

	protected ODataResource CurrentResource => (ODataResource)Item;

	protected ODataResourceSet CurrentResourceSet => (ODataResourceSet)Item;

	protected int CurrentResourceDepth => currentResourceDepth;

	protected ODataNestedResourceInfo CurrentNestedResourceInfo => (ODataNestedResourceInfo)Item;

	protected ODataEntityReferenceLink CurrentEntityReferenceLink => (ODataEntityReferenceLink)Item;

	protected IEdmStructuredType CurrentResourceType
	{
		get
		{
			return scopes.Peek().ResourceType;
		}
		set
		{
			scopes.Peek().ResourceType = value;
		}
	}

	protected IEdmNavigationSource CurrentNavigationSource => scopes.Peek().NavigationSource;

	protected Scope CurrentScope => scopes.Peek();

	protected Stack<Scope> Scopes => scopes;

	protected Scope ParentScope => scopes.Skip(1).First();

	protected bool IsTopLevel => scopes.Count <= 2;

	protected Scope ExpandedLinkContentParentScope
	{
		get
		{
			if (scopes.Count > 1)
			{
				Scope scope = scopes.Skip(1).First();
				if (scope.State == ODataReaderState.NestedResourceInfoStart)
				{
					return scope;
				}
			}
			return null;
		}
	}

	protected bool IsExpandedLinkContent => ExpandedLinkContentParentScope != null;

	protected bool ReadingResourceSet => readingResourceSet;

	protected bool IsReadingNestedPayload
	{
		get
		{
			if (!readingDelta)
			{
				return listener != null;
			}
			return true;
		}
	}

	protected ResourceSetWithoutExpectedTypeValidator CurrentResourceSetValidator
	{
		get
		{
			if (scopes.Count != 3)
			{
				return null;
			}
			return resourceSetValidator;
		}
	}

	protected ODataReaderCore(ODataInputContext inputContext, bool readingResourceSet, bool readingDelta, IODataReaderWriterListener listener)
	{
		this.inputContext = inputContext;
		this.readingResourceSet = readingResourceSet;
		this.readingDelta = readingDelta;
		this.listener = listener;
		currentResourceDepth = 0;
		if (this.readingResourceSet && this.inputContext.Model.IsUserModel())
		{
			resourceSetValidator = new ResourceSetWithoutExpectedTypeValidator();
		}
	}

	public sealed override bool Read()
	{
		VerifyCanRead(synchronousCall: true);
		return InterceptException(ReadSynchronously);
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	public sealed override Task<bool> ReadAsync()
	{
		VerifyCanRead(synchronousCall: false);
		return ReadAsynchronously().FollowOnFaultWith(delegate
		{
			EnterScope(new Scope(ODataReaderState.Exception, null, null, null, null));
		});
	}

	internal Scope SeekScope<T>(int maxDepth) where T : Scope
	{
		int num = 1;
		foreach (Scope scope in scopes)
		{
			if (num > maxDepth)
			{
				return null;
			}
			if (scope is T)
			{
				return scope;
			}
			num++;
		}
		return null;
	}

	protected abstract bool ReadAtStartImplementation();

	protected abstract bool ReadAtResourceSetStartImplementation();

	protected abstract bool ReadAtResourceSetEndImplementation();

	protected abstract bool ReadAtResourceStartImplementation();

	protected abstract bool ReadAtResourceEndImplementation();

	protected abstract bool ReadAtNestedResourceInfoStartImplementation();

	protected abstract bool ReadAtNestedResourceInfoEndImplementation();

	protected abstract bool ReadAtEntityReferenceLink();

	protected void EnterScope(Scope scope)
	{
		scopes.Push(scope);
		if (listener != null)
		{
			if (scope.State == ODataReaderState.Exception)
			{
				listener.OnException();
			}
			else if (scope.State == ODataReaderState.Completed)
			{
				listener.OnCompleted();
			}
		}
	}

	protected void ReplaceScope(Scope scope)
	{
		scopes.Pop();
		EnterScope(scope);
	}

	[SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", MessageId = "scope", Justification = "Used in debug builds in assertions.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "state", Justification = "Used in debug builds in assertions.")]
	protected void PopScope(ODataReaderState state)
	{
		scopes.Pop();
	}

	protected void EndEntry(Scope scope)
	{
		scopes.Pop();
		EnterScope(scope);
	}

	protected void ApplyResourceTypeNameFromPayload(string resourceTypeNameFromPayload)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		EdmTypeKind targetTypeKind;
		ODataTypeAnnotation typeAnnotation;
		IEdmStructuredTypeReference val = (IEdmStructuredTypeReference)inputContext.MessageReaderSettings.Validator.ResolvePayloadTypeNameAndComputeTargetType((EdmTypeKind)0, true, null, ((IEdmType)(object)CurrentResourceType).ToTypeReference(), resourceTypeNameFromPayload, inputContext.Model, () => (EdmTypeKind)2, out targetTypeKind, out typeAnnotation);
		IEdmStructuredType val2 = null;
		ODataResource currentResource = CurrentResource;
		if (val != null)
		{
			val2 = ExtensionMethods.StructuredDefinition(val);
			currentResource.TypeName = ExtensionMethods.FullTypeName((IEdmType)(object)val2);
			if (typeAnnotation != null)
			{
				currentResource.TypeAnnotation = typeAnnotation;
			}
		}
		else if (resourceTypeNameFromPayload != null)
		{
			currentResource.TypeName = resourceTypeNameFromPayload;
		}
		CurrentResourceType = val2;
	}

	protected bool ReadSynchronously()
	{
		return ReadImplementation();
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected virtual Task<bool> ReadAsynchronously()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadImplementation);
	}

	protected void IncreaseResourceDepth()
	{
		currentResourceDepth++;
		if (currentResourceDepth > inputContext.MessageReaderSettings.MessageQuotas.MaxNestingDepth)
		{
			throw new ODataException(Strings.ValidationUtils_MaxDepthOfNestedEntriesExceeded(inputContext.MessageReaderSettings.MessageQuotas.MaxNestingDepth));
		}
	}

	protected void DecreaseResourceDepth()
	{
		currentResourceDepth--;
	}

	private bool ReadImplementation()
	{
		switch (State)
		{
		case ODataReaderState.Start:
			return ReadAtStartImplementation();
		case ODataReaderState.ResourceSetStart:
			return ReadAtResourceSetStartImplementation();
		case ODataReaderState.ResourceSetEnd:
			return ReadAtResourceSetEndImplementation();
		case ODataReaderState.ResourceStart:
			IncreaseResourceDepth();
			return ReadAtResourceStartImplementation();
		case ODataReaderState.ResourceEnd:
			DecreaseResourceDepth();
			return ReadAtResourceEndImplementation();
		case ODataReaderState.NestedResourceInfoStart:
			return ReadAtNestedResourceInfoStartImplementation();
		case ODataReaderState.NestedResourceInfoEnd:
			return ReadAtNestedResourceInfoEndImplementation();
		case ODataReaderState.EntityReferenceLink:
			return ReadAtEntityReferenceLink();
		case ODataReaderState.Exception:
		case ODataReaderState.Completed:
			throw new ODataException(Strings.ODataReaderCore_NoReadCallsAllowed(State));
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataReaderCore_ReadImplementation));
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
				EnterScope(new Scope(ODataReaderState.Exception, null, null, null, null));
			}
			throw;
		}
	}

	private void VerifyCanRead(bool synchronousCall)
	{
		inputContext.VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
		if (State == ODataReaderState.Exception || State == ODataReaderState.Completed)
		{
			throw new ODataException(Strings.ODataReaderCore_ReadOrReadAsyncCalledInInvalidState(State));
		}
	}

	private void VerifyCallAllowed(bool synchronousCall)
	{
		if (synchronousCall)
		{
			if (!inputContext.Synchronous)
			{
				throw new ODataException(Strings.ODataReaderCore_SyncCallOnAsyncReader);
			}
		}
		else if (inputContext.Synchronous)
		{
			throw new ODataException(Strings.ODataReaderCore_AsyncCallOnSyncReader);
		}
	}
}
