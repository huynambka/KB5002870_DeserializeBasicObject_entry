using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.OData;

public sealed class ODataBatchReader : IODataBatchOperationListener
{
	private enum OperationState
	{
		None,
		MessageCreated,
		StreamRequested,
		StreamDisposed
	}

	private readonly ODataRawInputContext inputContext;

	private readonly ODataBatchReaderStream batchStream;

	private readonly bool synchronous;

	private readonly ODataBatchPayloadUriConverter payloadUriConverter;

	private readonly IServiceProvider container;

	private ODataBatchReaderState batchReaderState;

	private uint currentBatchSize;

	private uint currentChangeSetSize;

	private OperationState operationState;

	private string contentIdToAddOnNextRead;

	private bool allowLegacyContentIdBehaviour;

	public ODataBatchReaderState State
	{
		get
		{
			inputContext.VerifyNotDisposed();
			return batchReaderState;
		}
		private set
		{
			batchReaderState = value;
		}
	}

	internal ODataBatchReader(ODataRawInputContext inputContext, string batchBoundary, Encoding batchEncoding, bool synchronous)
	{
		this.inputContext = inputContext;
		container = inputContext.Container;
		this.synchronous = synchronous;
		payloadUriConverter = new ODataBatchPayloadUriConverter(inputContext.PayloadUriConverter);
		batchStream = new ODataBatchReaderStream(inputContext, batchBoundary, batchEncoding);
		allowLegacyContentIdBehaviour = true;
	}

	public bool Read()
	{
		VerifyCanRead(synchronousCall: true);
		return InterceptException(ReadSynchronously);
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	public Task<bool> ReadAsync()
	{
		VerifyCanRead(synchronousCall: false);
		return ReadAsynchronously().FollowOnFaultWith(delegate
		{
			State = ODataBatchReaderState.Exception;
		});
	}

	public ODataBatchOperationRequestMessage CreateOperationRequestMessage()
	{
		VerifyCanCreateOperationRequestMessage(synchronousCall: true);
		return InterceptException(CreateOperationRequestMessageImplementation);
	}

	public Task<ODataBatchOperationRequestMessage> CreateOperationRequestMessageAsync()
	{
		VerifyCanCreateOperationRequestMessage(synchronousCall: false);
		return TaskUtils.GetTaskForSynchronousOperation((Func<ODataBatchOperationRequestMessage>)CreateOperationRequestMessageImplementation).FollowOnFaultWith(delegate
		{
			State = ODataBatchReaderState.Exception;
		});
	}

	public ODataBatchOperationResponseMessage CreateOperationResponseMessage()
	{
		VerifyCanCreateOperationResponseMessage(synchronousCall: true);
		return InterceptException(CreateOperationResponseMessageImplementation);
	}

	public Task<ODataBatchOperationResponseMessage> CreateOperationResponseMessageAsync()
	{
		VerifyCanCreateOperationResponseMessage(synchronousCall: false);
		return TaskUtils.GetTaskForSynchronousOperation((Func<ODataBatchOperationResponseMessage>)CreateOperationResponseMessageImplementation).FollowOnFaultWith(delegate
		{
			State = ODataBatchReaderState.Exception;
		});
	}

	void IODataBatchOperationListener.BatchOperationContentStreamRequested()
	{
		operationState = OperationState.StreamRequested;
	}

	Task IODataBatchOperationListener.BatchOperationContentStreamRequestedAsync()
	{
		operationState = OperationState.StreamRequested;
		return TaskUtils.CompletedTask;
	}

	void IODataBatchOperationListener.BatchOperationContentStreamDisposed()
	{
		operationState = OperationState.StreamDisposed;
	}

	private ODataBatchReaderState GetEndBoundaryState()
	{
		switch (batchReaderState)
		{
		case ODataBatchReaderState.Initial:
			return ODataBatchReaderState.Completed;
		case ODataBatchReaderState.Operation:
			if (batchStream.ChangeSetBoundary != null)
			{
				return ODataBatchReaderState.ChangesetEnd;
			}
			return ODataBatchReaderState.Completed;
		case ODataBatchReaderState.ChangesetStart:
			return ODataBatchReaderState.ChangesetEnd;
		case ODataBatchReaderState.ChangesetEnd:
			return ODataBatchReaderState.Completed;
		case ODataBatchReaderState.Completed:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReader_GetEndBoundary_Completed));
		case ODataBatchReaderState.Exception:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReader_GetEndBoundary_Exception));
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReader_GetEndBoundary_UnknownValue));
		}
	}

	private bool ReadSynchronously()
	{
		return ReadImplementation();
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "API design calls for a bool being returned from the task here.")]
	private Task<bool> ReadAsynchronously()
	{
		return TaskUtils.GetTaskForSynchronousOperation((Func<bool>)ReadImplementation);
	}

	private bool ReadImplementation()
	{
		switch (State)
		{
		case ODataBatchReaderState.Initial:
			batchReaderState = SkipToNextPartAndReadHeaders();
			break;
		case ODataBatchReaderState.Operation:
			if (operationState == OperationState.None)
			{
				throw new ODataException(Strings.ODataBatchReader_NoMessageWasCreatedForOperation);
			}
			operationState = OperationState.None;
			if (contentIdToAddOnNextRead != null)
			{
				payloadUriConverter.AddContentId(contentIdToAddOnNextRead);
				contentIdToAddOnNextRead = null;
			}
			batchReaderState = SkipToNextPartAndReadHeaders();
			break;
		case ODataBatchReaderState.ChangesetStart:
			batchReaderState = SkipToNextPartAndReadHeaders();
			break;
		case ODataBatchReaderState.ChangesetEnd:
			ResetChangeSetSize();
			batchStream.ResetChangeSetBoundary();
			batchReaderState = SkipToNextPartAndReadHeaders();
			break;
		case ODataBatchReaderState.Completed:
		case ODataBatchReaderState.Exception:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReader_ReadImplementation));
		default:
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReader_ReadImplementation));
		}
		if (batchReaderState != ODataBatchReaderState.Completed)
		{
			return batchReaderState != ODataBatchReaderState.Exception;
		}
		return false;
	}

	private ODataBatchReaderState SkipToNextPartAndReadHeaders()
	{
		if (!batchStream.SkipToBoundary(out var isEndBoundary, out var isParentBoundary))
		{
			if (batchStream.ChangeSetBoundary == null)
			{
				return ODataBatchReaderState.Completed;
			}
			return ODataBatchReaderState.ChangesetEnd;
		}
		ODataBatchReaderState oDataBatchReaderState;
		if (isEndBoundary || isParentBoundary)
		{
			oDataBatchReaderState = GetEndBoundaryState();
			if (oDataBatchReaderState == ODataBatchReaderState.ChangesetEnd)
			{
				payloadUriConverter.Reset();
			}
		}
		else
		{
			bool flag = batchStream.ChangeSetBoundary != null;
			string contentId;
			bool flag2 = batchStream.ProcessPartHeader(out contentId);
			if (flag)
			{
				oDataBatchReaderState = ODataBatchReaderState.Operation;
				IncreaseChangeSetSize();
			}
			else
			{
				oDataBatchReaderState = ((!flag2) ? ODataBatchReaderState.Operation : ODataBatchReaderState.ChangesetStart);
				IncreaseBatchSize();
			}
			if (!flag2)
			{
				if (contentId != null && payloadUriConverter.ContainsContentId(contentId))
				{
					throw new ODataException(Strings.ODataBatchReader_DuplicateContentIDsNotAllowed(contentId));
				}
				contentIdToAddOnNextRead = contentId;
			}
		}
		return oDataBatchReaderState;
	}

	private ODataBatchOperationRequestMessage CreateOperationRequestMessageImplementation()
	{
		operationState = OperationState.MessageCreated;
		string requestLine = batchStream.ReadFirstNonEmptyLine();
		ParseRequestLine(requestLine, out var httpMethod, out var requestUri);
		ODataBatchOperationHeaders oDataBatchOperationHeaders = batchStream.ReadHeaders();
		if (batchStream.ChangeSetBoundary != null)
		{
			if (allowLegacyContentIdBehaviour && contentIdToAddOnNextRead == null && oDataBatchOperationHeaders.TryGetValue("Content-ID", out var value))
			{
				if (value != null && payloadUriConverter.ContainsContentId(value))
				{
					throw new ODataException(Strings.ODataBatchReader_DuplicateContentIDsNotAllowed(value));
				}
				contentIdToAddOnNextRead = value;
			}
			if (contentIdToAddOnNextRead == null)
			{
				throw new ODataException(Strings.ODataBatchOperationHeaderDictionary_KeyNotFound("Content-ID"));
			}
		}
		return ODataBatchOperationRequestMessage.CreateReadMessage(batchStream, httpMethod, requestUri, oDataBatchOperationHeaders, this, contentIdToAddOnNextRead, payloadUriConverter, container);
	}

	private ODataBatchOperationResponseMessage CreateOperationResponseMessageImplementation()
	{
		operationState = OperationState.MessageCreated;
		string responseLine = batchStream.ReadFirstNonEmptyLine();
		int statusCode = ParseResponseLine(responseLine);
		ODataBatchOperationHeaders oDataBatchOperationHeaders = batchStream.ReadHeaders();
		if (batchStream.ChangeSetBoundary != null && allowLegacyContentIdBehaviour && contentIdToAddOnNextRead == null && oDataBatchOperationHeaders.TryGetValue("Content-ID", out var value))
		{
			if (value != null && payloadUriConverter.ContainsContentId(value))
			{
				throw new ODataException(Strings.ODataBatchReader_DuplicateContentIDsNotAllowed(value));
			}
			contentIdToAddOnNextRead = value;
		}
		return ODataBatchOperationResponseMessage.CreateReadMessage(batchStream, statusCode, oDataBatchOperationHeaders, contentIdToAddOnNextRead, this, payloadUriConverter.BatchMessagePayloadUriConverter, container);
	}

	private void ParseRequestLine(string requestLine, out string httpMethod, out Uri requestUri)
	{
		int num = requestLine.IndexOf(' ');
		if (num <= 0 || requestLine.Length - 3 <= num)
		{
			throw new ODataException(Strings.ODataBatchReaderStream_InvalidRequestLine(requestLine));
		}
		int num2 = requestLine.LastIndexOf(' ');
		if (num2 < 0 || num2 - num - 1 <= 0 || requestLine.Length - 1 <= num2)
		{
			throw new ODataException(Strings.ODataBatchReaderStream_InvalidRequestLine(requestLine));
		}
		httpMethod = requestLine.Substring(0, num);
		string uriString = requestLine.Substring(num + 1, num2 - num - 1);
		string text = requestLine.Substring(num2 + 1);
		if (string.CompareOrdinal("HTTP/1.1", text) != 0)
		{
			throw new ODataException(Strings.ODataBatchReaderStream_InvalidHttpVersionSpecified(text, "HTTP/1.1"));
		}
		HttpUtils.ValidateHttpMethod(httpMethod);
		if (batchStream.ChangeSetBoundary != null && HttpUtils.IsQueryMethod(httpMethod))
		{
			throw new ODataException(Strings.ODataBatch_InvalidHttpMethodForChangeSetRequest(httpMethod));
		}
		requestUri = new Uri(uriString, UriKind.RelativeOrAbsolute);
		requestUri = ODataBatchUtils.CreateOperationRequestUri(requestUri, inputContext.MessageReaderSettings.BaseUri, payloadUriConverter);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "'this' is used when built in debug")]
	private int ParseResponseLine(string responseLine)
	{
		int num = responseLine.IndexOf(' ');
		if (num <= 0 || responseLine.Length - 3 <= num)
		{
			throw new ODataException(Strings.ODataBatchReaderStream_InvalidResponseLine(responseLine));
		}
		int num2 = responseLine.IndexOf(' ', num + 1);
		if (num2 < 0 || num2 - num - 1 <= 0 || responseLine.Length - 1 <= num2)
		{
			throw new ODataException(Strings.ODataBatchReaderStream_InvalidResponseLine(responseLine));
		}
		string text = responseLine.Substring(0, num);
		string text2 = responseLine.Substring(num + 1, num2 - num - 1);
		if (string.CompareOrdinal("HTTP/1.1", text) != 0)
		{
			throw new ODataException(Strings.ODataBatchReaderStream_InvalidHttpVersionSpecified(text, "HTTP/1.1"));
		}
		if (!int.TryParse(text2, out var result))
		{
			throw new ODataException(Strings.ODataBatchReaderStream_NonIntegerHttpStatusCode(text2));
		}
		return result;
	}

	private void VerifyCanCreateOperationRequestMessage(bool synchronousCall)
	{
		VerifyReaderReady();
		VerifyCallAllowed(synchronousCall);
		if (inputContext.ReadingResponse)
		{
			ThrowODataException(Strings.ODataBatchReader_CannotCreateRequestOperationWhenReadingResponse);
		}
		if (State != ODataBatchReaderState.Operation)
		{
			ThrowODataException(Strings.ODataBatchReader_InvalidStateForCreateOperationRequestMessage(State));
		}
		if (operationState != OperationState.None)
		{
			ThrowODataException(Strings.ODataBatchReader_OperationRequestMessageAlreadyCreated);
		}
	}

	private void VerifyCanCreateOperationResponseMessage(bool synchronousCall)
	{
		VerifyReaderReady();
		VerifyCallAllowed(synchronousCall);
		if (!inputContext.ReadingResponse)
		{
			ThrowODataException(Strings.ODataBatchReader_CannotCreateResponseOperationWhenReadingRequest);
		}
		if (State != ODataBatchReaderState.Operation)
		{
			ThrowODataException(Strings.ODataBatchReader_InvalidStateForCreateOperationResponseMessage(State));
		}
		if (operationState != OperationState.None)
		{
			ThrowODataException(Strings.ODataBatchReader_OperationResponseMessageAlreadyCreated);
		}
	}

	private void VerifyCanRead(bool synchronousCall)
	{
		VerifyReaderReady();
		VerifyCallAllowed(synchronousCall);
		if (State == ODataBatchReaderState.Exception || State == ODataBatchReaderState.Completed)
		{
			throw new ODataException(Strings.ODataBatchReader_ReadOrReadAsyncCalledInInvalidState(State));
		}
	}

	private void VerifyReaderReady()
	{
		inputContext.VerifyNotDisposed();
		if (operationState == OperationState.StreamRequested)
		{
			throw new ODataException(Strings.ODataBatchReader_CannotUseReaderWhileOperationStreamActive);
		}
	}

	private void VerifyCallAllowed(bool synchronousCall)
	{
		if (synchronousCall)
		{
			if (!synchronous)
			{
				throw new ODataException(Strings.ODataBatchReader_SyncCallOnAsyncReader);
			}
		}
		else if (synchronous)
		{
			throw new ODataException(Strings.ODataBatchReader_AsyncCallOnSyncReader);
		}
	}

	private void IncreaseBatchSize()
	{
		currentBatchSize++;
		if (currentBatchSize > inputContext.MessageReaderSettings.MessageQuotas.MaxPartsPerBatch)
		{
			throw new ODataException(Strings.ODataBatchReader_MaxBatchSizeExceeded(inputContext.MessageReaderSettings.MessageQuotas.MaxPartsPerBatch));
		}
	}

	private void IncreaseChangeSetSize()
	{
		currentChangeSetSize++;
		if (currentChangeSetSize > inputContext.MessageReaderSettings.MessageQuotas.MaxOperationsPerChangeset)
		{
			throw new ODataException(Strings.ODataBatchReader_MaxChangeSetSizeExceeded(inputContext.MessageReaderSettings.MessageQuotas.MaxOperationsPerChangeset));
		}
	}

	private void ResetChangeSetSize()
	{
		currentChangeSetSize = 0u;
	}

	private void ThrowODataException(string errorMessage)
	{
		State = ODataBatchReaderState.Exception;
		throw new ODataException(errorMessage);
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
				State = ODataBatchReaderState.Exception;
			}
			throw;
		}
	}
}
