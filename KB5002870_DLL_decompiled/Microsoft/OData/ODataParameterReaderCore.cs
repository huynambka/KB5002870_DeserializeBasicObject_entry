using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal abstract class ODataParameterReaderCore : ODataParameterReader, IODataReaderWriterListener
{
	private enum SubReaderState
	{
		None,
		Active,
		Completed
	}

	protected sealed class Scope
	{
		private readonly ODataParameterReaderState state;

		private readonly string name;

		private readonly object value;

		public ODataParameterReaderState State => state;

		public string Name => name;

		public object Value => value;

		public Scope(ODataParameterReaderState state, string name, object value)
		{
			this.state = state;
			this.name = name;
			this.value = value;
		}
	}

	private readonly ODataInputContext inputContext;

	private readonly IEdmOperation operation;

	private readonly Stack<Scope> scopes = new Stack<Scope>();

	private readonly HashSet<string> parametersRead = new HashSet<string>(StringComparer.Ordinal);

	private SubReaderState subReaderState;

	public sealed override ODataParameterReaderState State
	{
		get
		{
			inputContext.VerifyNotDisposed();
			return scopes.Peek().State;
		}
	}

	public override string Name
	{
		get
		{
			inputContext.VerifyNotDisposed();
			return scopes.Peek().Name;
		}
	}

	public override object Value
	{
		get
		{
			inputContext.VerifyNotDisposed();
			return scopes.Peek().Value;
		}
	}

	protected IEdmOperation Operation => operation;

	protected ODataParameterReaderCore(ODataInputContext inputContext, IEdmOperation operation)
	{
		this.inputContext = inputContext;
		this.operation = operation;
		EnterScope(ODataParameterReaderState.Start, null, null);
	}

	public override ODataReader CreateResourceReader()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		VerifyCanCreateSubReader(ODataParameterReaderState.Resource);
		subReaderState = SubReaderState.Active;
		IEdmStructuredType expectedResourceType = (IEdmStructuredType)GetParameterTypeReference(Name).Definition;
		return CreateResourceReader(expectedResourceType);
	}

	public override ODataReader CreateResourceSetReader()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		VerifyCanCreateSubReader(ODataParameterReaderState.ResourceSet);
		subReaderState = SubReaderState.Active;
		IEdmStructuredType expectedResourceType = (IEdmStructuredType)((IEdmCollectionType)GetParameterTypeReference(Name).Definition).ElementType.Definition;
		return CreateResourceSetReader(expectedResourceType);
	}

	public override ODataCollectionReader CreateCollectionReader()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		VerifyCanCreateSubReader(ODataParameterReaderState.Collection);
		subReaderState = SubReaderState.Active;
		IEdmTypeReference elementType = ((IEdmCollectionType)GetParameterTypeReference(Name).Definition).ElementType;
		return CreateCollectionReader(elementType);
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
			EnterScope(ODataParameterReaderState.Exception, null, null);
		});
	}

	void IODataReaderWriterListener.OnException()
	{
		EnterScope(ODataParameterReaderState.Exception, null, null);
	}

	void IODataReaderWriterListener.OnCompleted()
	{
		subReaderState = SubReaderState.Completed;
	}

	protected internal IEdmTypeReference GetParameterTypeReference(string parameterName)
	{
		IEdmOperationParameter val = Operation.FindParameter(parameterName);
		if (val == null)
		{
			throw new ODataException(Strings.ODataParameterReaderCore_ParameterNameNotInMetadata(parameterName, ((IEdmNamedElement)Operation).Name));
		}
		return inputContext.EdmTypeResolver.GetParameterType(val);
	}

	protected internal void EnterScope(ODataParameterReaderState state, string name, object value)
	{
		if (state == ODataParameterReaderState.Value && value != null && !EdmLibraryExtensions.IsPrimitiveType(value.GetType()) && !(value is ODataEnumValue))
		{
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterReaderCore_ValueMustBePrimitiveOrNull));
		}
		if (scopes.Count != 0 && State == ODataParameterReaderState.Exception)
		{
			return;
		}
		if (state == ODataParameterReaderState.Completed)
		{
			List<string> list = new List<string>();
			foreach (IEdmOperationParameter item in Operation.Parameters.Skip(Operation.IsBound ? 1 : 0))
			{
				if (!parametersRead.Contains(((IEdmNamedElement)item).Name) && !inputContext.EdmTypeResolver.GetParameterType(item).IsNullable)
				{
					list.Add(((IEdmNamedElement)item).Name);
				}
			}
			if (list.Count > 0)
			{
				scopes.Push(new Scope(ODataParameterReaderState.Exception, null, null));
				throw new ODataException(Strings.ODataParameterReaderCore_ParametersMissingInPayload(((IEdmNamedElement)Operation).Name, string.Join(",", list.ToArray())));
			}
		}
		else if (name != null)
		{
			if (parametersRead.Contains(name))
			{
				throw new ODataException(Strings.ODataParameterReaderCore_DuplicateParametersInPayload(name));
			}
			parametersRead.Add(name);
		}
		scopes.Push(new Scope(state, name, value));
	}

	[SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", MessageId = "scope", Justification = "Used in debug builds in assertions.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "state", Justification = "Used in debug builds in assertions.")]
	protected internal void PopScope(ODataParameterReaderState state)
	{
		scopes.Pop();
	}

	protected void OnParameterCompleted()
	{
		subReaderState = SubReaderState.None;
	}

	protected bool ReadImplementation()
	{
		bool flag = false;
		switch (State)
		{
		case ODataParameterReaderState.Start:
			return ReadAtStartImplementation();
		case ODataParameterReaderState.Value:
		case ODataParameterReaderState.Collection:
		case ODataParameterReaderState.Resource:
		case ODataParameterReaderState.ResourceSet:
			OnParameterCompleted();
			return ReadNextParameterImplementation();
		case ODataParameterReaderState.Exception:
		case ODataParameterReaderState.Completed:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterReaderCore_ReadImplementation));
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterReaderCore_ReadImplementation));
		}
	}

	protected abstract bool ReadAtStartImplementation();

	protected abstract bool ReadNextParameterImplementation();

	protected abstract ODataReader CreateResourceReader(IEdmStructuredType expectedResourceType);

	protected abstract ODataReader CreateResourceSetReader(IEdmStructuredType expectedResourceType);

	protected abstract ODataCollectionReader CreateCollectionReader(IEdmTypeReference expectedItemTypeReference);

	protected bool ReadSynchronously()
	{
		return ReadImplementation();
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected virtual Task<bool> ReadAsynchronously()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadImplementation);
	}

	private static string GetCreateReaderMethodName(ODataParameterReaderState state)
	{
		return "Create" + state.ToString() + "Reader";
	}

	private void VerifyCanCreateSubReader(ODataParameterReaderState expectedState)
	{
		inputContext.VerifyNotDisposed();
		if (State != expectedState)
		{
			throw new ODataException(Strings.ODataParameterReaderCore_InvalidCreateReaderMethodCalledForState(GetCreateReaderMethodName(expectedState), State));
		}
		if (subReaderState != SubReaderState.None)
		{
			throw new ODataException(Strings.ODataParameterReaderCore_CreateReaderAlreadyCalled(GetCreateReaderMethodName(expectedState), Name));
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
				EnterScope(ODataParameterReaderState.Exception, null, null);
			}
			throw;
		}
	}

	private void VerifyCanRead(bool synchronousCall)
	{
		inputContext.VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
		if (State == ODataParameterReaderState.Exception || State == ODataParameterReaderState.Completed)
		{
			throw new ODataException(Strings.ODataParameterReaderCore_ReadOrReadAsyncCalledInInvalidState(State));
		}
		if (State == ODataParameterReaderState.Resource || State == ODataParameterReaderState.ResourceSet || State == ODataParameterReaderState.Collection)
		{
			if (subReaderState == SubReaderState.None)
			{
				throw new ODataException(Strings.ODataParameterReaderCore_SubReaderMustBeCreatedAndReadToCompletionBeforeTheNextReadOrReadAsyncCall(State, GetCreateReaderMethodName(State)));
			}
			if (subReaderState == SubReaderState.Active)
			{
				throw new ODataException(Strings.ODataParameterReaderCore_SubReaderMustBeInCompletedStateBeforeTheNextReadOrReadAsyncCall(State, GetCreateReaderMethodName(State)));
			}
		}
	}

	private void VerifyCallAllowed(bool synchronousCall)
	{
		if (synchronousCall)
		{
			VerifySynchronousCallAllowed();
		}
		else
		{
			VerifyAsynchronousCallAllowed();
		}
	}

	private void VerifySynchronousCallAllowed()
	{
		if (!inputContext.Synchronous)
		{
			throw new ODataException(Strings.ODataParameterReaderCore_SyncCallOnAsyncReader);
		}
	}

	private void VerifyAsynchronousCallAllowed()
	{
		if (inputContext.Synchronous)
		{
			throw new ODataException(Strings.ODataParameterReaderCore_AsyncCallOnSyncReader);
		}
	}
}
