using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal abstract class ODataCollectionReaderCore : ODataCollectionReader
{
	protected sealed class Scope
	{
		private readonly ODataCollectionReaderState state;

		private readonly object item;

		private readonly bool isCollectionElementEmpty;

		public ODataCollectionReaderState State => state;

		public object Item => item;

		public bool IsCollectionElementEmpty => isCollectionElementEmpty;

		[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "Debug.Assert check only.")]
		public Scope(ODataCollectionReaderState state, object item)
			: this(state, item, isCollectionElementEmpty: false)
		{
		}

		[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "Debug.Assert check only.")]
		public Scope(ODataCollectionReaderState state, object item, bool isCollectionElementEmpty)
		{
			this.state = state;
			this.item = item;
			this.isCollectionElementEmpty = isCollectionElementEmpty;
			_ = this.isCollectionElementEmpty;
		}
	}

	private readonly ODataInputContext inputContext;

	private readonly Stack<Scope> scopes = new Stack<Scope>();

	private readonly IODataReaderWriterListener listener;

	private CollectionWithoutExpectedTypeValidator collectionValidator;

	private IEdmTypeReference expectedItemTypeReference;

	public sealed override ODataCollectionReaderState State
	{
		get
		{
			inputContext.VerifyNotDisposed();
			return scopes.Peek().State;
		}
	}

	public sealed override object Item
	{
		get
		{
			inputContext.VerifyNotDisposed();
			return scopes.Peek().Item;
		}
	}

	protected bool IsCollectionElementEmpty => scopes.Peek().IsCollectionElementEmpty;

	protected IEdmTypeReference ExpectedItemTypeReference
	{
		get
		{
			return expectedItemTypeReference;
		}
		set
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(value, "value");
			if (State != ODataCollectionReaderState.Start)
			{
				throw new ODataException(Strings.ODataCollectionReaderCore_ExpectedItemTypeSetInInvalidState(State.ToString(), ODataCollectionReaderState.Start.ToString()));
			}
			if (expectedItemTypeReference != value)
			{
				expectedItemTypeReference = value;
				collectionValidator = null;
			}
		}
	}

	protected CollectionWithoutExpectedTypeValidator CollectionValidator => collectionValidator;

	protected bool IsReadingNestedPayload => listener != null;

	protected ODataCollectionReaderCore(ODataInputContext inputContext, IEdmTypeReference expectedItemTypeReference, IODataReaderWriterListener listener)
	{
		this.inputContext = inputContext;
		this.expectedItemTypeReference = expectedItemTypeReference;
		if (this.expectedItemTypeReference == null)
		{
			collectionValidator = new CollectionWithoutExpectedTypeValidator(null);
		}
		this.listener = listener;
		EnterScope(ODataCollectionReaderState.Start, null);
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
			EnterScope(ODataCollectionReaderState.Exception, null);
		});
	}

	protected bool ReadImplementation()
	{
		switch (State)
		{
		case ODataCollectionReaderState.Start:
			return ReadAtStartImplementation();
		case ODataCollectionReaderState.CollectionStart:
			return ReadAtCollectionStartImplementation();
		case ODataCollectionReaderState.Value:
			return ReadAtValueImplementation();
		case ODataCollectionReaderState.CollectionEnd:
			return ReadAtCollectionEndImplementation();
		case ODataCollectionReaderState.Exception:
		case ODataCollectionReaderState.Completed:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataCollectionReaderCore_ReadImplementation));
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataCollectionReaderCore_ReadImplementation));
		}
	}

	protected abstract bool ReadAtStartImplementation();

	protected abstract bool ReadAtCollectionStartImplementation();

	protected abstract bool ReadAtValueImplementation();

	protected abstract bool ReadAtCollectionEndImplementation();

	protected bool ReadSynchronously()
	{
		return ReadImplementation();
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	protected virtual Task<bool> ReadAsynchronously()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadImplementation);
	}

	protected void EnterScope(ODataCollectionReaderState state, object item)
	{
		EnterScope(state, item, isCollectionElementEmpty: false);
	}

	protected void EnterScope(ODataCollectionReaderState state, object item, bool isCollectionElementEmpty)
	{
		if (state == ODataCollectionReaderState.Value)
		{
			ValidationUtils.ValidateCollectionItem(item, isNullable: true);
		}
		scopes.Push(new Scope(state, item, isCollectionElementEmpty));
		if (listener != null)
		{
			switch (state)
			{
			case ODataCollectionReaderState.Exception:
				listener.OnException();
				break;
			case ODataCollectionReaderState.Completed:
				listener.OnCompleted();
				break;
			}
		}
	}

	protected void ReplaceScope(ODataCollectionReaderState state, object item)
	{
		if (state == ODataCollectionReaderState.Value)
		{
			ValidationUtils.ValidateCollectionItem(item, isNullable: true);
		}
		scopes.Pop();
		EnterScope(state, item);
	}

	[SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", MessageId = "scope", Justification = "Used in debug builds in assertions.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "state", Justification = "Used in debug builds in assertions.")]
	protected void PopScope(ODataCollectionReaderState state)
	{
		scopes.Pop();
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
				EnterScope(ODataCollectionReaderState.Exception, null);
			}
			throw;
		}
	}

	private void VerifyCanRead(bool synchronousCall)
	{
		inputContext.VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
		if (State == ODataCollectionReaderState.Exception || State == ODataCollectionReaderState.Completed)
		{
			throw new ODataException(Strings.ODataCollectionReaderCore_ReadOrReadAsyncCalledInInvalidState(State));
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
			throw new ODataException(Strings.ODataCollectionReaderCore_SyncCallOnAsyncReader);
		}
	}

	private void VerifyAsynchronousCallAllowed()
	{
		if (inputContext.Synchronous)
		{
			throw new ODataException(Strings.ODataCollectionReaderCore_AsyncCallOnSyncReader);
		}
	}
}
