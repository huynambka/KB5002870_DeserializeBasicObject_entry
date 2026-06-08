using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal abstract class ODataCollectionWriterCore : ODataCollectionWriter, IODataOutputInStreamErrorListener
{
	internal enum CollectionWriterState
	{
		Start,
		Collection,
		Item,
		Completed,
		Error
	}

	private sealed class Scope
	{
		private readonly CollectionWriterState state;

		private readonly object item;

		public CollectionWriterState State => state;

		public object Item => item;

		public Scope(CollectionWriterState state, object item)
		{
			this.state = state;
			this.item = item;
		}
	}

	private readonly ODataOutputContext outputContext;

	private readonly IODataReaderWriterListener listener;

	private readonly Stack<Scope> scopes = new Stack<Scope>();

	private readonly IEdmTypeReference expectedItemType;

	private IDuplicatePropertyNameChecker duplicatePropertyNameChecker;

	private CollectionWithoutExpectedTypeValidator collectionValidator;

	protected CollectionWriterState State => scopes.Peek().State;

	protected IDuplicatePropertyNameChecker DuplicatePropertyNameChecker => duplicatePropertyNameChecker ?? (duplicatePropertyNameChecker = outputContext.MessageWriterSettings.Validator.CreateDuplicatePropertyNameChecker());

	protected CollectionWithoutExpectedTypeValidator CollectionValidator => collectionValidator;

	protected IEdmTypeReference ItemTypeReference => expectedItemType;

	protected ODataCollectionWriterCore(ODataOutputContext outputContext, IEdmTypeReference itemTypeReference)
		: this(outputContext, itemTypeReference, null)
	{
	}

	protected ODataCollectionWriterCore(ODataOutputContext outputContext, IEdmTypeReference expectedItemType, IODataReaderWriterListener listener)
	{
		this.outputContext = outputContext;
		this.expectedItemType = expectedItemType;
		this.listener = listener;
		scopes.Push(new Scope(CollectionWriterState.Start, null));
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
			ReplaceScope(CollectionWriterState.Error, null);
			throw;
		}
	}

	public sealed override Task FlushAsync()
	{
		VerifyCanFlush(synchronousCall: false);
		return FlushAsynchronously().FollowOnFaultWith(delegate
		{
			ReplaceScope(CollectionWriterState.Error, null);
		});
	}

	public sealed override void WriteStart(ODataCollectionStart collectionStart)
	{
		VerifyCanWriteStart(synchronousCall: true, collectionStart);
		WriteStartImplementation(collectionStart);
	}

	public sealed override Task WriteStartAsync(ODataCollectionStart collection)
	{
		VerifyCanWriteStart(synchronousCall: false, collection);
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			WriteStartImplementation(collection);
		});
	}

	public sealed override void WriteItem(object item)
	{
		VerifyCanWriteItem(synchronousCall: true);
		WriteItemImplementation(item);
	}

	public sealed override Task WriteItemAsync(object item)
	{
		VerifyCanWriteItem(synchronousCall: false);
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			WriteItemImplementation(item);
		});
	}

	public sealed override void WriteEnd()
	{
		VerifyCanWriteEnd(synchronousCall: true);
		WriteEndImplementation();
		if (scopes.Peek().State == CollectionWriterState.Completed)
		{
			Flush();
		}
	}

	public sealed override Task WriteEndAsync()
	{
		VerifyCanWriteEnd(synchronousCall: false);
		return TaskUtils.GetTaskForSynchronousOperation(WriteEndImplementation).FollowOnSuccessWithTask((Task task) => (scopes.Peek().State == CollectionWriterState.Completed) ? FlushAsync() : TaskUtils.CompletedTask);
	}

	void IODataOutputInStreamErrorListener.OnInStreamError()
	{
		VerifyNotDisposed();
		if (State == CollectionWriterState.Completed)
		{
			throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromCompleted(State.ToString(), CollectionWriterState.Error.ToString()));
		}
		StartPayloadInStartState();
		EnterScope(CollectionWriterState.Error, scopes.Peek().Item);
	}

	protected static bool IsErrorState(CollectionWriterState state)
	{
		return state == CollectionWriterState.Error;
	}

	protected abstract void VerifyNotDisposed();

	protected abstract void FlushSynchronously();

	protected abstract Task FlushAsynchronously();

	protected abstract void StartPayload();

	protected abstract void EndPayload();

	protected abstract void StartCollection(ODataCollectionStart collectionStart);

	protected abstract void EndCollection();

	protected abstract void WriteCollectionItem(object item, IEdmTypeReference expectedItemTypeReference);

	private void VerifyCanWriteStart(bool synchronousCall, ODataCollectionStart collectionStart)
	{
		ExceptionUtils.CheckArgumentNotNull(collectionStart, "collection");
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
	}

	private void WriteStartImplementation(ODataCollectionStart collectionStart)
	{
		StartPayloadInStartState();
		EnterScope(CollectionWriterState.Collection, collectionStart);
		InterceptException(delegate
		{
			if (expectedItemType == null)
			{
				collectionValidator = new CollectionWithoutExpectedTypeValidator(null);
			}
			StartCollection(collectionStart);
		});
	}

	private void VerifyCanWriteItem(bool synchronousCall)
	{
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
	}

	private void WriteItemImplementation(object item)
	{
		if (scopes.Peek().State != CollectionWriterState.Item)
		{
			EnterScope(CollectionWriterState.Item, item);
		}
		InterceptException(delegate
		{
			ValidationUtils.ValidateCollectionItem(item, isNullable: true);
			WriteCollectionItem(item, expectedItemType);
		});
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
			Scope scope = scopes.Peek();
			switch (scope.State)
			{
			case CollectionWriterState.Collection:
				EndCollection();
				break;
			case CollectionWriterState.Item:
				LeaveScope();
				EndCollection();
				break;
			case CollectionWriterState.Start:
			case CollectionWriterState.Completed:
			case CollectionWriterState.Error:
				throw new ODataException(Strings.ODataCollectionWriterCore_WriteEndCalledInInvalidState(scope.State.ToString()));
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataCollectionWriterCore_WriteEnd_UnreachableCodePath));
			}
			LeaveScope();
		});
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
				throw new ODataException(Strings.ODataCollectionWriterCore_SyncCallOnAsyncWriter);
			}
		}
		else if (outputContext.Synchronous)
		{
			throw new ODataException(Strings.ODataCollectionWriterCore_AsyncCallOnSyncWriter);
		}
	}

	private void StartPayloadInStartState()
	{
		Scope scope = scopes.Peek();
		if (scope.State == CollectionWriterState.Start)
		{
			InterceptException(StartPayload);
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
				EnterScope(CollectionWriterState.Error, scopes.Peek().Item);
			}
			throw;
		}
	}

	private void NotifyListener(CollectionWriterState newState)
	{
		if (listener != null)
		{
			if (IsErrorState(newState))
			{
				listener.OnException();
			}
			else if (newState == CollectionWriterState.Completed)
			{
				listener.OnCompleted();
			}
		}
	}

	private void EnterScope(CollectionWriterState newState, object item)
	{
		InterceptException(delegate
		{
			ValidateTransition(newState);
		});
		scopes.Push(new Scope(newState, item));
		NotifyListener(newState);
	}

	private void LeaveScope()
	{
		scopes.Pop();
		if (scopes.Count == 1)
		{
			scopes.Pop();
			scopes.Push(new Scope(CollectionWriterState.Completed, null));
			InterceptException(EndPayload);
			NotifyListener(CollectionWriterState.Completed);
		}
	}

	private void ReplaceScope(CollectionWriterState newState, ODataItem item)
	{
		ValidateTransition(newState);
		scopes.Pop();
		scopes.Push(new Scope(newState, item));
		NotifyListener(newState);
	}

	private void ValidateTransition(CollectionWriterState newState)
	{
		if (!IsErrorState(State) && IsErrorState(newState))
		{
			return;
		}
		switch (State)
		{
		case CollectionWriterState.Start:
			if (newState != CollectionWriterState.Collection && newState != CollectionWriterState.Completed)
			{
				throw new ODataException(Strings.ODataCollectionWriterCore_InvalidTransitionFromStart(State.ToString(), newState.ToString()));
			}
			break;
		case CollectionWriterState.Collection:
			if (newState != CollectionWriterState.Item && newState != CollectionWriterState.Completed)
			{
				throw new ODataException(Strings.ODataCollectionWriterCore_InvalidTransitionFromCollection(State.ToString(), newState.ToString()));
			}
			break;
		case CollectionWriterState.Item:
			if (newState != CollectionWriterState.Completed)
			{
				throw new ODataException(Strings.ODataCollectionWriterCore_InvalidTransitionFromItem(State.ToString(), newState.ToString()));
			}
			break;
		case CollectionWriterState.Completed:
			throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromCompleted(State.ToString(), newState.ToString()));
		case CollectionWriterState.Error:
			if (newState != CollectionWriterState.Error)
			{
				throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromError(State.ToString(), newState.ToString()));
			}
			break;
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataCollectionWriterCore_ValidateTransition_UnreachableCodePath));
		}
	}
}
