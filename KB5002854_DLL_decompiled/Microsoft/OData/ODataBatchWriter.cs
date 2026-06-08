using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Threading.Tasks;

namespace Microsoft.OData;

public sealed class ODataBatchWriter : IODataBatchOperationListener, IODataOutputInStreamErrorListener
{
	private enum BatchWriterState
	{
		Start,
		BatchStarted,
		ChangeSetStarted,
		OperationCreated,
		OperationStreamRequested,
		OperationStreamDisposed,
		ChangeSetCompleted,
		BatchCompleted,
		Error
	}

	private readonly ODataRawOutputContext rawOutputContext;

	private readonly string batchBoundary;

	private readonly ODataBatchPayloadUriConverter payloadUriConverter;

	private readonly IServiceProvider container;

	private BatchWriterState state;

	private string changeSetBoundary;

	private bool batchStartBoundaryWritten;

	private bool changesetStartBoundaryWritten;

	private ODataBatchOperationRequestMessage currentOperationRequestMessage;

	private ODataBatchOperationResponseMessage currentOperationResponseMessage;

	private string currentOperationContentId;

	private uint currentBatchSize;

	private uint currentChangeSetSize;

	private ODataBatchOperationRequestMessage CurrentOperationRequestMessage
	{
		get
		{
			return currentOperationRequestMessage;
		}
		set
		{
			currentOperationRequestMessage = value;
		}
	}

	private ODataBatchOperationResponseMessage CurrentOperationResponseMessage
	{
		get
		{
			return currentOperationResponseMessage;
		}
		set
		{
			currentOperationResponseMessage = value;
		}
	}

	private ODataBatchOperationMessage CurrentOperationMessage
	{
		get
		{
			if (currentOperationRequestMessage != null)
			{
				return currentOperationRequestMessage.OperationMessage;
			}
			if (currentOperationResponseMessage != null)
			{
				return currentOperationResponseMessage.OperationMessage;
			}
			return null;
		}
	}

	internal ODataBatchWriter(ODataRawOutputContext rawOutputContext, string batchBoundary)
	{
		ExceptionUtils.CheckArgumentNotNull(batchBoundary, "batchBoundary");
		this.rawOutputContext = rawOutputContext;
		container = rawOutputContext.Container;
		this.batchBoundary = batchBoundary;
		payloadUriConverter = new ODataBatchPayloadUriConverter(rawOutputContext.PayloadUriConverter);
		this.rawOutputContext.InitializeRawValueWriter();
	}

	public void WriteStartBatch()
	{
		VerifyCanWriteStartBatch(synchronousCall: true);
		WriteStartBatchImplementation();
	}

	public Task WriteStartBatchAsync()
	{
		VerifyCanWriteStartBatch(synchronousCall: false);
		return TaskUtils.GetTaskForSynchronousOperation(WriteStartBatchImplementation);
	}

	public void WriteEndBatch()
	{
		VerifyCanWriteEndBatch(synchronousCall: true);
		WriteEndBatchImplementation();
		Flush();
	}

	public Task WriteEndBatchAsync()
	{
		VerifyCanWriteEndBatch(synchronousCall: false);
		return TaskUtils.GetTaskForSynchronousOperation(WriteEndBatchImplementation).FollowOnSuccessWithTask((Task task) => FlushAsync());
	}

	public void WriteStartChangeset()
	{
		VerifyCanWriteStartChangeset(synchronousCall: true);
		WriteStartChangesetImplementation();
	}

	public Task WriteStartChangesetAsync()
	{
		VerifyCanWriteStartChangeset(synchronousCall: false);
		return TaskUtils.GetTaskForSynchronousOperation(WriteStartChangesetImplementation);
	}

	public void WriteEndChangeset()
	{
		VerifyCanWriteEndChangeset(synchronousCall: true);
		WriteEndChangesetImplementation();
	}

	public Task WriteEndChangesetAsync()
	{
		VerifyCanWriteEndChangeset(synchronousCall: false);
		return TaskUtils.GetTaskForSynchronousOperation(WriteEndChangesetImplementation);
	}

	public ODataBatchOperationRequestMessage CreateOperationRequestMessage(string method, Uri uri, string contentId)
	{
		return CreateOperationRequestMessage(method, uri, contentId, BatchPayloadUriOption.AbsoluteUri);
	}

	public ODataBatchOperationRequestMessage CreateOperationRequestMessage(string method, Uri uri, string contentId, BatchPayloadUriOption payloadUriOption)
	{
		VerifyCanCreateOperationRequestMessage(synchronousCall: true, method, uri, contentId);
		return CreateOperationRequestMessageImplementation(method, uri, contentId, payloadUriOption);
	}

	public Task<ODataBatchOperationRequestMessage> CreateOperationRequestMessageAsync(string method, Uri uri, string contentId)
	{
		return CreateOperationRequestMessageAsync(method, uri, contentId, BatchPayloadUriOption.AbsoluteUri);
	}

	public Task<ODataBatchOperationRequestMessage> CreateOperationRequestMessageAsync(string method, Uri uri, string contentId, BatchPayloadUriOption payloadUriOption)
	{
		VerifyCanCreateOperationRequestMessage(synchronousCall: false, method, uri, contentId);
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateOperationRequestMessageImplementation(method, uri, contentId, payloadUriOption));
	}

	public ODataBatchOperationResponseMessage CreateOperationResponseMessage(string contentId)
	{
		VerifyCanCreateOperationResponseMessage(synchronousCall: true);
		return CreateOperationResponseMessageImplementation(contentId);
	}

	public Task<ODataBatchOperationResponseMessage> CreateOperationResponseMessageAsync(string contentId)
	{
		VerifyCanCreateOperationResponseMessage(synchronousCall: false);
		return TaskUtils.GetTaskForSynchronousOperation(() => CreateOperationResponseMessageImplementation(contentId));
	}

	public void Flush()
	{
		VerifyCanFlush(synchronousCall: true);
		try
		{
			rawOutputContext.Flush();
		}
		catch
		{
			SetState(BatchWriterState.Error);
			throw;
		}
	}

	public Task FlushAsync()
	{
		VerifyCanFlush(synchronousCall: false);
		return rawOutputContext.FlushAsync().FollowOnFaultWith(delegate
		{
			SetState(BatchWriterState.Error);
		});
	}

	void IODataBatchOperationListener.BatchOperationContentStreamRequested()
	{
		StartBatchOperationContent();
		rawOutputContext.FlushBuffers();
		DisposeBatchWriterAndSetContentStreamRequestedState();
	}

	Task IODataBatchOperationListener.BatchOperationContentStreamRequestedAsync()
	{
		StartBatchOperationContent();
		return rawOutputContext.FlushBuffersAsync().FollowOnSuccessWith(delegate
		{
			DisposeBatchWriterAndSetContentStreamRequestedState();
		});
	}

	void IODataBatchOperationListener.BatchOperationContentStreamDisposed()
	{
		SetState(BatchWriterState.OperationStreamDisposed);
		CurrentOperationRequestMessage = null;
		CurrentOperationResponseMessage = null;
		rawOutputContext.InitializeRawValueWriter();
	}

	void IODataOutputInStreamErrorListener.OnInStreamError()
	{
		rawOutputContext.VerifyNotDisposed();
		SetState(BatchWriterState.Error);
		rawOutputContext.TextWriter.Flush();
		throw new ODataException(Strings.ODataBatchWriter_CannotWriteInStreamErrorForBatch);
	}

	private static bool IsErrorState(BatchWriterState state)
	{
		return state == BatchWriterState.Error;
	}

	private void VerifyCanWriteStartBatch(bool synchronousCall)
	{
		ValidateWriterReady();
		VerifyCallAllowed(synchronousCall);
	}

	private void WriteStartBatchImplementation()
	{
		SetState(BatchWriterState.BatchStarted);
	}

	private void VerifyCanWriteEndBatch(bool synchronousCall)
	{
		ValidateWriterReady();
		VerifyCallAllowed(synchronousCall);
	}

	private void WriteEndBatchImplementation()
	{
		WritePendingMessageData(reportMessageCompleted: true);
		SetState(BatchWriterState.BatchCompleted);
		ODataBatchWriterUtils.WriteEndBoundary(rawOutputContext.TextWriter, batchBoundary, !batchStartBoundaryWritten);
		rawOutputContext.TextWriter.WriteLine();
	}

	private void VerifyCanWriteStartChangeset(bool synchronousCall)
	{
		ValidateWriterReady();
		VerifyCallAllowed(synchronousCall);
	}

	private void WriteStartChangesetImplementation()
	{
		WritePendingMessageData(reportMessageCompleted: true);
		SetState(BatchWriterState.ChangeSetStarted);
		ResetChangeSetSize();
		InterceptException(IncreaseBatchSize);
		ODataBatchWriterUtils.WriteStartBoundary(rawOutputContext.TextWriter, batchBoundary, !batchStartBoundaryWritten);
		batchStartBoundaryWritten = true;
		ODataBatchWriterUtils.WriteChangeSetPreamble(rawOutputContext.TextWriter, changeSetBoundary);
		changesetStartBoundaryWritten = false;
	}

	private void VerifyCanWriteEndChangeset(bool synchronousCall)
	{
		ValidateWriterReady();
		VerifyCallAllowed(synchronousCall);
	}

	private void WriteEndChangesetImplementation()
	{
		WritePendingMessageData(reportMessageCompleted: true);
		string boundary = changeSetBoundary;
		SetState(BatchWriterState.ChangeSetCompleted);
		ODataBatchWriterUtils.WriteEndBoundary(rawOutputContext.TextWriter, boundary, !changesetStartBoundaryWritten);
		payloadUriConverter.Reset();
		currentOperationContentId = null;
	}

	private void VerifyCanCreateOperationRequestMessage(bool synchronousCall, string method, Uri uri, string contentId)
	{
		ValidateWriterReady();
		VerifyCallAllowed(synchronousCall);
		if (rawOutputContext.WritingResponse)
		{
			ThrowODataException(Strings.ODataBatchWriter_CannotCreateRequestOperationWhenWritingResponse);
		}
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(method, "method");
		if (changeSetBoundary != null)
		{
			if (HttpUtils.IsQueryMethod(method))
			{
				ThrowODataException(Strings.ODataBatch_InvalidHttpMethodForChangeSetRequest(method));
			}
			if (string.IsNullOrEmpty(contentId))
			{
				ThrowODataException(Strings.ODataBatchOperationHeaderDictionary_KeyNotFound("Content-ID"));
			}
		}
		ExceptionUtils.CheckArgumentNotNull(uri, "uri");
	}

	private ODataBatchOperationRequestMessage CreateOperationRequestMessageImplementation(string method, Uri uri, string contentId, BatchPayloadUriOption payloadUriOption)
	{
		if (changeSetBoundary == null)
		{
			InterceptException(IncreaseBatchSize);
		}
		else
		{
			InterceptException(IncreaseChangeSetSize);
		}
		WritePendingMessageData(reportMessageCompleted: true);
		if (currentOperationContentId != null)
		{
			payloadUriConverter.AddContentId(currentOperationContentId);
		}
		InterceptException(delegate
		{
			uri = ODataBatchUtils.CreateOperationRequestUri(uri, rawOutputContext.MessageWriterSettings.BaseUri, payloadUriConverter);
		});
		CurrentOperationRequestMessage = ODataBatchOperationRequestMessage.CreateWriteMessage(rawOutputContext.OutputStream, method, uri, this, payloadUriConverter, container);
		if (changeSetBoundary != null)
		{
			RememberContentIdHeader(contentId);
		}
		SetState(BatchWriterState.OperationCreated);
		WriteStartBoundaryForOperation();
		ODataBatchWriterUtils.WriteRequestPreamble(rawOutputContext.TextWriter, method, uri, rawOutputContext.MessageWriterSettings.BaseUri, changeSetBoundary != null, contentId, payloadUriOption);
		return CurrentOperationRequestMessage;
	}

	private void VerifyCanCreateOperationResponseMessage(bool synchronousCall)
	{
		ValidateWriterReady();
		VerifyCallAllowed(synchronousCall);
		if (!rawOutputContext.WritingResponse)
		{
			ThrowODataException(Strings.ODataBatchWriter_CannotCreateResponseOperationWhenWritingRequest);
		}
	}

	private ODataBatchOperationResponseMessage CreateOperationResponseMessageImplementation(string contentId)
	{
		WritePendingMessageData(reportMessageCompleted: true);
		CurrentOperationResponseMessage = ODataBatchOperationResponseMessage.CreateWriteMessage(rawOutputContext.OutputStream, this, payloadUriConverter.BatchMessagePayloadUriConverter, container);
		SetState(BatchWriterState.OperationCreated);
		WriteStartBoundaryForOperation();
		ODataBatchWriterUtils.WriteResponsePreamble(rawOutputContext.TextWriter, changeSetBoundary != null, contentId);
		return CurrentOperationResponseMessage;
	}

	private void StartBatchOperationContent()
	{
		WritePendingMessageData(reportMessageCompleted: false);
		rawOutputContext.TextWriter.Flush();
	}

	private void DisposeBatchWriterAndSetContentStreamRequestedState()
	{
		rawOutputContext.CloseWriter();
		SetState(BatchWriterState.OperationStreamRequested);
	}

	private void RememberContentIdHeader(string contentId)
	{
		currentOperationContentId = contentId;
		if (contentId != null && payloadUriConverter.ContainsContentId(contentId))
		{
			throw new ODataException(Strings.ODataBatchWriter_DuplicateContentIDsNotAllowed(contentId));
		}
	}

	private void VerifyCanFlush(bool synchronousCall)
	{
		rawOutputContext.VerifyNotDisposed();
		VerifyCallAllowed(synchronousCall);
		if (state == BatchWriterState.OperationStreamRequested)
		{
			ThrowODataException(Strings.ODataBatchWriter_FlushOrFlushAsyncCalledInStreamRequestedState);
		}
	}

	private void VerifyCallAllowed(bool synchronousCall)
	{
		if (synchronousCall)
		{
			if (!rawOutputContext.Synchronous)
			{
				throw new ODataException(Strings.ODataBatchWriter_SyncCallOnAsyncWriter);
			}
		}
		else if (rawOutputContext.Synchronous)
		{
			throw new ODataException(Strings.ODataBatchWriter_AsyncCallOnSyncWriter);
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
			if (!IsErrorState(state))
			{
				SetState(BatchWriterState.Error);
			}
			throw;
		}
	}

	private void SetState(BatchWriterState newState)
	{
		InterceptException(delegate
		{
			ValidateTransition(newState);
		});
		switch (newState)
		{
		case BatchWriterState.ChangeSetStarted:
			changeSetBoundary = ODataBatchWriterUtils.CreateChangeSetBoundary(rawOutputContext.WritingResponse);
			break;
		case BatchWriterState.ChangeSetCompleted:
			changeSetBoundary = null;
			break;
		}
		state = newState;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Validating the transition in the state machine should stay in a single method.")]
	private void ValidateTransition(BatchWriterState newState)
	{
		if (!IsErrorState(state) && IsErrorState(newState))
		{
			return;
		}
		if (newState == BatchWriterState.ChangeSetStarted && changeSetBoundary != null)
		{
			throw new ODataException(Strings.ODataBatchWriter_CannotStartChangeSetWithActiveChangeSet);
		}
		if (newState == BatchWriterState.ChangeSetCompleted && changeSetBoundary == null)
		{
			throw new ODataException(Strings.ODataBatchWriter_CannotCompleteChangeSetWithoutActiveChangeSet);
		}
		if (newState == BatchWriterState.BatchCompleted && changeSetBoundary != null)
		{
			throw new ODataException(Strings.ODataBatchWriter_CannotCompleteBatchWithActiveChangeSet);
		}
		switch (state)
		{
		case BatchWriterState.Start:
			if (newState != BatchWriterState.BatchStarted)
			{
				throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromStart);
			}
			break;
		case BatchWriterState.BatchStarted:
			if (newState != BatchWriterState.ChangeSetStarted && newState != BatchWriterState.OperationCreated && newState != BatchWriterState.BatchCompleted)
			{
				throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromBatchStarted);
			}
			break;
		case BatchWriterState.ChangeSetStarted:
			if (newState != BatchWriterState.OperationCreated && newState != BatchWriterState.ChangeSetCompleted)
			{
				throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromChangeSetStarted);
			}
			break;
		case BatchWriterState.OperationCreated:
			if (newState != BatchWriterState.OperationCreated && newState != BatchWriterState.OperationStreamRequested && newState != BatchWriterState.ChangeSetStarted && newState != BatchWriterState.ChangeSetCompleted && newState != BatchWriterState.BatchCompleted)
			{
				throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromOperationCreated);
			}
			break;
		case BatchWriterState.OperationStreamRequested:
			if (newState != BatchWriterState.OperationStreamDisposed)
			{
				throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromOperationContentStreamRequested);
			}
			break;
		case BatchWriterState.OperationStreamDisposed:
			if (newState != BatchWriterState.OperationCreated && newState != BatchWriterState.ChangeSetStarted && newState != BatchWriterState.ChangeSetCompleted && newState != BatchWriterState.BatchCompleted)
			{
				throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromOperationContentStreamDisposed);
			}
			break;
		case BatchWriterState.ChangeSetCompleted:
			if (newState != BatchWriterState.BatchCompleted && newState != BatchWriterState.ChangeSetStarted && newState != BatchWriterState.OperationCreated)
			{
				throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromChangeSetCompleted);
			}
			break;
		case BatchWriterState.BatchCompleted:
			throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromBatchCompleted);
		case BatchWriterState.Error:
			if (newState != BatchWriterState.Error)
			{
				throw new ODataException(Strings.ODataWriterCore_InvalidTransitionFromError(state.ToString(), newState.ToString()));
			}
			break;
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchWriter_ValidateTransition_UnreachableCodePath));
		}
	}

	private void ValidateWriterReady()
	{
		rawOutputContext.VerifyNotDisposed();
		if (state == BatchWriterState.OperationStreamRequested)
		{
			throw new ODataException(Strings.ODataBatchWriter_InvalidTransitionFromOperationContentStreamRequested);
		}
	}

	private void WritePendingMessageData(bool reportMessageCompleted)
	{
		if (CurrentOperationMessage == null)
		{
			return;
		}
		if (CurrentOperationResponseMessage != null)
		{
			int statusCode = CurrentOperationResponseMessage.StatusCode;
			string statusMessage = HttpUtils.GetStatusMessage(statusCode);
			rawOutputContext.TextWriter.WriteLine("{0} {1} {2}", new object[3] { "HTTP/1.1", statusCode, statusMessage });
		}
		IEnumerable<KeyValuePair<string, string>> headers = CurrentOperationMessage.Headers;
		if (headers != null)
		{
			foreach (KeyValuePair<string, string> item in headers)
			{
				string key = item.Key;
				string value = item.Value;
				rawOutputContext.TextWriter.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[2] { key, value }));
			}
		}
		rawOutputContext.TextWriter.WriteLine();
		if (reportMessageCompleted)
		{
			CurrentOperationMessage.PartHeaderProcessingCompleted();
			CurrentOperationRequestMessage = null;
			CurrentOperationResponseMessage = null;
		}
	}

	private void WriteStartBoundaryForOperation()
	{
		if (changeSetBoundary == null)
		{
			ODataBatchWriterUtils.WriteStartBoundary(rawOutputContext.TextWriter, batchBoundary, !batchStartBoundaryWritten);
			batchStartBoundaryWritten = true;
		}
		else
		{
			ODataBatchWriterUtils.WriteStartBoundary(rawOutputContext.TextWriter, changeSetBoundary, !changesetStartBoundaryWritten);
			changesetStartBoundaryWritten = true;
		}
	}

	private void ThrowODataException(string errorMessage)
	{
		SetState(BatchWriterState.Error);
		throw new ODataException(errorMessage);
	}

	private void IncreaseBatchSize()
	{
		currentBatchSize++;
		if (currentBatchSize > rawOutputContext.MessageWriterSettings.MessageQuotas.MaxPartsPerBatch)
		{
			throw new ODataException(Strings.ODataBatchWriter_MaxBatchSizeExceeded(rawOutputContext.MessageWriterSettings.MessageQuotas.MaxPartsPerBatch));
		}
	}

	private void IncreaseChangeSetSize()
	{
		currentChangeSetSize++;
		if (currentChangeSetSize > rawOutputContext.MessageWriterSettings.MessageQuotas.MaxOperationsPerChangeset)
		{
			throw new ODataException(Strings.ODataBatchWriter_MaxChangeSetSizeExceeded(rawOutputContext.MessageWriterSettings.MessageQuotas.MaxOperationsPerChangeset));
		}
	}

	private void ResetChangeSetSize()
	{
		currentChangeSetSize = 0u;
	}
}
