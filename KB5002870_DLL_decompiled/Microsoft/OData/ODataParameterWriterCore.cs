using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal abstract class ODataParameterWriterCore : ODataParameterWriter, IODataReaderWriterListener, IODataOutputInStreamErrorListener
{
	private enum ParameterWriterState
	{
		Start,
		CanWriteParameter,
		ActiveSubWriter,
		Completed,
		Error
	}

	private readonly ODataOutputContext outputContext;

	private readonly IEdmOperation operation;

	private Stack<ParameterWriterState> scopes = new Stack<ParameterWriterState>();

	private HashSet<string> parameterNamesWritten = new HashSet<string>(StringComparer.Ordinal);

	private IDuplicatePropertyNameChecker duplicatePropertyNameChecker;

	protected IDuplicatePropertyNameChecker DuplicatePropertyNameChecker => duplicatePropertyNameChecker ?? (duplicatePropertyNameChecker = outputContext.MessageWriterSettings.Validator.CreateDuplicatePropertyNameChecker());

	private ParameterWriterState State => scopes.Peek();

	protected ODataParameterWriterCore(ODataOutputContext outputContext, IEdmOperation operation)
	{
		this.outputContext = outputContext;
		this.operation = operation;
		scopes.Push(ParameterWriterState.Start);
	}

	public sealed override void Flush()
	{
		VerifyCanFlush(synchronousCall: true);
		InterceptException(FlushSynchronously);
	}

	public sealed override Task FlushAsync()
	{
		VerifyCanFlush(synchronousCall: false);
		return FlushAsynchronously().FollowOnFaultWith(delegate
		{
			EnterErrorScope();
		});
	}

	public sealed override void WriteStart()
	{
		VerifyCanWriteStart(synchronousCall: true);
		InterceptException(delegate
		{
			WriteStartImplementation();
		});
	}

	public sealed override Task WriteStartAsync()
	{
		VerifyCanWriteStart(synchronousCall: false);
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			InterceptException(delegate
			{
				WriteStartImplementation();
			});
		});
	}

	public sealed override void WriteValue(string parameterName, object parameterValue)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(parameterName, "parameterName");
		IEdmTypeReference expectedTypeReference = VerifyCanWriteValueParameter(synchronousCall: true, parameterName, parameterValue);
		InterceptException(delegate
		{
			WriteValueImplementation(parameterName, parameterValue, expectedTypeReference);
		});
	}

	public sealed override Task WriteValueAsync(string parameterName, object parameterValue)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(parameterName, "parameterName");
		IEdmTypeReference expectedTypeReference = VerifyCanWriteValueParameter(synchronousCall: false, parameterName, parameterValue);
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			InterceptException(delegate
			{
				WriteValueImplementation(parameterName, parameterValue, expectedTypeReference);
			});
		});
	}

	public sealed override ODataCollectionWriter CreateCollectionWriter(string parameterName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(parameterName, "parameterName");
		IEdmTypeReference itemTypeReference = VerifyCanCreateCollectionWriter(synchronousCall: true, parameterName);
		return InterceptException(() => CreateCollectionWriterImplementation(parameterName, itemTypeReference));
	}

	public sealed override Task<ODataCollectionWriter> CreateCollectionWriterAsync(string parameterName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(parameterName, "parameterName");
		IEdmTypeReference itemTypeReference = VerifyCanCreateCollectionWriter(synchronousCall: false, parameterName);
		return TaskUtils.GetTaskForSynchronousOperation(() => InterceptException(() => CreateCollectionWriterImplementation(parameterName, itemTypeReference)));
	}

	public sealed override ODataWriter CreateResourceWriter(string parameterName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(parameterName, "parameterName");
		IEdmTypeReference itemTypeReference = VerifyCanCreateResourceWriter(synchronousCall: true, parameterName);
		return InterceptException(() => CreateResourceWriterImplementation(parameterName, itemTypeReference));
	}

	public sealed override Task<ODataWriter> CreateResourceWriterAsync(string parameterName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(parameterName, "parameterName");
		IEdmTypeReference itemTypeReference = VerifyCanCreateResourceWriter(synchronousCall: false, parameterName);
		return TaskUtils.GetTaskForSynchronousOperation(() => InterceptException(() => CreateResourceWriterImplementation(parameterName, itemTypeReference)));
	}

	public sealed override ODataWriter CreateResourceSetWriter(string parameterName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(parameterName, "parameterName");
		IEdmTypeReference itemTypeReference = VerifyCanCreateResourceSetWriter(synchronousCall: true, parameterName);
		return InterceptException(() => CreateResourceSetWriterImplementation(parameterName, itemTypeReference));
	}

	public sealed override Task<ODataWriter> CreateResourceSetWriterAsync(string parameterName)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(parameterName, "parameterName");
		IEdmTypeReference itemTypeReference = VerifyCanCreateResourceSetWriter(synchronousCall: false, parameterName);
		return TaskUtils.GetTaskForSynchronousOperation(() => InterceptException(() => CreateResourceSetWriterImplementation(parameterName, itemTypeReference)));
	}

	public sealed override void WriteEnd()
	{
		VerifyCanWriteEnd(synchronousCall: true);
		InterceptException(delegate
		{
			WriteEndImplementation();
		});
		if (State == ParameterWriterState.Completed)
		{
			Flush();
		}
	}

	public sealed override Task WriteEndAsync()
	{
		VerifyCanWriteEnd(synchronousCall: false);
		return TaskUtils.GetTaskForSynchronousOperation(delegate
		{
			InterceptException(delegate
			{
				WriteEndImplementation();
			});
		}).FollowOnSuccessWithTask((Task task) => (State == ParameterWriterState.Completed) ? FlushAsync() : TaskUtils.CompletedTask);
	}

	void IODataReaderWriterListener.OnException()
	{
		ReplaceScope(ParameterWriterState.Error);
	}

	void IODataReaderWriterListener.OnCompleted()
	{
		ReplaceScope(ParameterWriterState.CanWriteParameter);
	}

	void IODataOutputInStreamErrorListener.OnInStreamError()
	{
		throw new ODataException(Strings.ODataParameterWriter_InStreamErrorNotSupported);
	}

	protected abstract void VerifyNotDisposed();

	protected abstract void FlushSynchronously();

	protected abstract Task FlushAsynchronously();

	protected abstract void StartPayload();

	protected abstract void WriteValueParameter(string parameterName, object parameterValue, IEdmTypeReference expectedTypeReference);

	protected abstract ODataCollectionWriter CreateFormatCollectionWriter(string parameterName, IEdmTypeReference expectedItemType);

	protected abstract ODataWriter CreateFormatResourceWriter(string parameterName, IEdmTypeReference expectedItemType);

	protected abstract ODataWriter CreateFormatResourceSetWriter(string parameterName, IEdmTypeReference expectedItemType);

	protected abstract void EndPayload();

	private void VerifyCanWriteStart(bool synchronousCall)
	{
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
		if (State != ParameterWriterState.Start)
		{
			throw new ODataException(Strings.ODataParameterWriterCore_CannotWriteStart);
		}
	}

	private void WriteStartImplementation()
	{
		InterceptException(StartPayload);
		EnterScope(ParameterWriterState.CanWriteParameter);
	}

	private IEdmTypeReference VerifyCanWriteParameterAndGetTypeReference(bool synchronousCall, string parameterName)
	{
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
		VerifyNotInErrorOrCompletedState();
		if (State != ParameterWriterState.CanWriteParameter)
		{
			throw new ODataException(Strings.ODataParameterWriterCore_CannotWriteParameter);
		}
		if (parameterNamesWritten.Contains(parameterName))
		{
			throw new ODataException(Strings.ODataParameterWriterCore_DuplicatedParameterNameNotAllowed(parameterName));
		}
		parameterNamesWritten.Add(parameterName);
		return GetParameterTypeReference(parameterName);
	}

	private IEdmTypeReference VerifyCanWriteValueParameter(bool synchronousCall, string parameterName, object parameterValue)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IEdmTypeReference val = VerifyCanWriteParameterAndGetTypeReference(synchronousCall, parameterName);
		if (val != null && !val.IsODataPrimitiveTypeKind() && !val.IsODataEnumTypeKind() && !val.IsODataTypeDefinitionTypeKind())
		{
			throw new ODataException(Strings.ODataParameterWriterCore_CannotWriteValueOnNonValueTypeKind(parameterName, ExtensionMethods.TypeKind(val)));
		}
		if (parameterValue != null && (!EdmLibraryExtensions.IsPrimitiveType(parameterValue.GetType()) || parameterValue is Stream) && !(parameterValue is ODataEnumValue))
		{
			throw new ODataException(Strings.ODataParameterWriterCore_CannotWriteValueOnNonSupportedValueType(parameterName, parameterValue.GetType()));
		}
		return val;
	}

	private IEdmTypeReference VerifyCanCreateCollectionWriter(bool synchronousCall, string parameterName)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		IEdmTypeReference val = VerifyCanWriteParameterAndGetTypeReference(synchronousCall, parameterName);
		if (val != null && !val.IsNonEntityCollectionType())
		{
			throw new ODataException(Strings.ODataParameterWriterCore_CannotCreateCollectionWriterOnNonCollectionTypeKind(parameterName, ExtensionMethods.TypeKind(val)));
		}
		return val?.GetCollectionItemType();
	}

	private IEdmTypeReference VerifyCanCreateResourceWriter(bool synchronousCall, string parameterName)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		IEdmTypeReference val = VerifyCanWriteParameterAndGetTypeReference(synchronousCall, parameterName);
		if (val != null && !EdmTypeSemantics.IsStructured(val))
		{
			throw new ODataException(Strings.ODataParameterWriterCore_CannotCreateResourceWriterOnNonEntityOrComplexTypeKind(parameterName, ExtensionMethods.TypeKind(val)));
		}
		return val;
	}

	private IEdmTypeReference VerifyCanCreateResourceSetWriter(bool synchronousCall, string parameterName)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		IEdmTypeReference val = VerifyCanWriteParameterAndGetTypeReference(synchronousCall, parameterName);
		if (val != null && !val.IsStructuredCollectionType())
		{
			throw new ODataException(Strings.ODataParameterWriterCore_CannotCreateResourceSetWriterOnNonStructuredCollectionTypeKind(parameterName, ExtensionMethods.TypeKind(val)));
		}
		return val;
	}

	private IEdmTypeReference GetParameterTypeReference(string parameterName)
	{
		if (operation != null)
		{
			IEdmOperationParameter val = operation.FindParameter(parameterName);
			if (val == null)
			{
				throw new ODataException(Strings.ODataParameterWriterCore_ParameterNameNotFoundInOperation(parameterName, ((IEdmNamedElement)operation).Name));
			}
			return outputContext.EdmTypeResolver.GetParameterType(val);
		}
		return null;
	}

	private void WriteValueImplementation(string parameterName, object parameterValue, IEdmTypeReference expectedTypeReference)
	{
		InterceptException(delegate
		{
			WriteValueParameter(parameterName, parameterValue, expectedTypeReference);
		});
	}

	private ODataCollectionWriter CreateCollectionWriterImplementation(string parameterName, IEdmTypeReference expectedItemType)
	{
		ODataCollectionWriter result = CreateFormatCollectionWriter(parameterName, expectedItemType);
		ReplaceScope(ParameterWriterState.ActiveSubWriter);
		return result;
	}

	private ODataWriter CreateResourceWriterImplementation(string parameterName, IEdmTypeReference expectedItemType)
	{
		ODataWriter result = CreateFormatResourceWriter(parameterName, expectedItemType);
		ReplaceScope(ParameterWriterState.ActiveSubWriter);
		return result;
	}

	private ODataWriter CreateResourceSetWriterImplementation(string parameterName, IEdmTypeReference expectedItemType)
	{
		ODataWriter result = CreateFormatResourceSetWriter(parameterName, expectedItemType);
		ReplaceScope(ParameterWriterState.ActiveSubWriter);
		return result;
	}

	private void VerifyCanWriteEnd(bool synchronousCall)
	{
		VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
		VerifyNotInErrorOrCompletedState();
		if (State != ParameterWriterState.CanWriteParameter)
		{
			throw new ODataException(Strings.ODataParameterWriterCore_CannotWriteEnd);
		}
		VerifyAllParametersWritten();
	}

	private void VerifyAllParametersWritten()
	{
		if (operation == null || operation.Parameters == null)
		{
			return;
		}
		IEnumerable<IEdmOperationParameter> enumerable = null;
		enumerable = ((!operation.IsBound) ? operation.Parameters : operation.Parameters.Skip(1));
		IEnumerable<string> source = from p in enumerable
			where !parameterNamesWritten.Contains(((IEdmNamedElement)p).Name) && !outputContext.EdmTypeResolver.GetParameterType(p).IsNullable
			select ((IEdmNamedElement)p).Name;
		if (source.Any())
		{
			source = source.Select((string name) => string.Format(CultureInfo.InvariantCulture, "'{0}'", new object[1] { name }));
			throw new ODataException(Strings.ODataParameterWriterCore_MissingParameterInParameterPayload(string.Join(", ", source.ToArray()), ((IEdmNamedElement)operation).Name));
		}
	}

	private void WriteEndImplementation()
	{
		InterceptException(delegate
		{
			EndPayload();
		});
		LeaveScope();
	}

	private void VerifyNotInErrorOrCompletedState()
	{
		if (State == ParameterWriterState.Error || State == ParameterWriterState.Completed)
		{
			throw new ODataException(Strings.ODataParameterWriterCore_CannotWriteInErrorOrCompletedState);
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
				throw new ODataException(Strings.ODataParameterWriterCore_SyncCallOnAsyncWriter);
			}
		}
		else if (outputContext.Synchronous)
		{
			throw new ODataException(Strings.ODataParameterWriterCore_AsyncCallOnSyncWriter);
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
			EnterErrorScope();
			throw;
		}
	}

	private T InterceptException<T>(Func<T> function)
	{
		try
		{
			return function();
		}
		catch
		{
			EnterErrorScope();
			throw;
		}
	}

	private void EnterErrorScope()
	{
		if (State != ParameterWriterState.Error)
		{
			EnterScope(ParameterWriterState.Error);
		}
	}

	private void EnterScope(ParameterWriterState newState)
	{
		ValidateTransition(newState);
		scopes.Push(newState);
	}

	private void LeaveScope()
	{
		ValidateTransition(ParameterWriterState.Completed);
		if (State == ParameterWriterState.CanWriteParameter)
		{
			scopes.Pop();
		}
		ReplaceScope(ParameterWriterState.Completed);
	}

	private void ReplaceScope(ParameterWriterState newState)
	{
		ValidateTransition(newState);
		scopes.Pop();
		scopes.Push(newState);
	}

	private void ValidateTransition(ParameterWriterState newState)
	{
		if (State != ParameterWriterState.Error && newState == ParameterWriterState.Error)
		{
			return;
		}
		switch (State)
		{
		case ParameterWriterState.Start:
			if (newState != ParameterWriterState.CanWriteParameter && newState != ParameterWriterState.Completed)
			{
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterWriterCore_ValidateTransition_InvalidTransitionFromStart));
			}
			break;
		case ParameterWriterState.CanWriteParameter:
			if (newState != ParameterWriterState.CanWriteParameter && newState != ParameterWriterState.ActiveSubWriter && newState != ParameterWriterState.Completed)
			{
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterWriterCore_ValidateTransition_InvalidTransitionFromCanWriteParameter));
			}
			break;
		case ParameterWriterState.ActiveSubWriter:
			if (newState != ParameterWriterState.CanWriteParameter)
			{
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterWriterCore_ValidateTransition_InvalidTransitionFromActiveSubWriter));
			}
			break;
		case ParameterWriterState.Completed:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterWriterCore_ValidateTransition_InvalidTransitionFromCompleted));
		case ParameterWriterState.Error:
			if (newState != ParameterWriterState.Error)
			{
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterWriterCore_ValidateTransition_InvalidTransitionFromError));
			}
			break;
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataParameterWriterCore_ValidateTransition_UnreachableCodePath));
		}
	}
}
