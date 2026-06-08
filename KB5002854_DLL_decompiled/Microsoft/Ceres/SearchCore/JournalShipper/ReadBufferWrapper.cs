using System;
using System.Globalization;
using Microsoft.Ceres.Common.IOBuffer.Buffer;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.IndexSystem;
using Microsoft.Ceres.SearchCore.Services.Journal;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

internal sealed class ReadBufferWrapper
{
	private sealed class BufferMutex
	{
	}

	private readonly LogContext log;

	private bool isGenerationComplete;

	private int sendMark;

	private int bufferMark;

	private bool didReportProgress;

	private readonly BufferMutex bufferMutex = new BufferMutex();

	public IJournalShippingHandle ShippingHandle { get; set; }

	public DataBuffer Buffer { get; private set; }

	public bool PrivateBuffer { get; private set; }

	public bool Error { get; private set; }

	public bool DoneSending { get; private set; }

	public bool Transient { get; private set; }

	public string ErrorMessage { get; private set; }

	internal int SendMark
	{
		get
		{
			lock (bufferMutex)
			{
				return sendMark;
			}
		}
	}

	internal int BufferMark
	{
		get
		{
			lock (bufferMutex)
			{
				return bufferMark;
			}
		}
	}

	public ReadBufferWrapper(IIndexSystemComponent component)
	{
		log = LoggingUtils.GetLogger(GetType(), component.IndexSystem, component.IndexCell);
		Reset();
	}

	public void InitFromBuffer(DataBuffer buffer, bool isPrivate = false)
	{
		lock (bufferMutex)
		{
			UnsafeInitFromBuffer(buffer, isPrivate);
		}
	}

	private void UnsafeInitFromBuffer(DataBuffer buffer, bool isPrivate)
	{
		UnsafeReset();
		Buffer = buffer;
		PrivateBuffer = isPrivate;
		if (isPrivate)
		{
			buffer.Clear();
		}
	}

	internal void Reset()
	{
		lock (bufferMutex)
		{
			UnsafeReset();
		}
	}

	private void UnsafeReset()
	{
		sendMark = 0;
		bufferMark = 0;
		didReportProgress = false;
		isGenerationComplete = false;
		Error = false;
		DoneSending = false;
		Transient = true;
		ErrorMessage = null;
		if (PrivateBuffer)
		{
			Buffer.Clear();
		}
	}

	public UniqueGeneration GetPrimary(GenerationId generationId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		ShippingHandle.MovePastGeneration(generationId);
		return ShippingHandle.LastGeneration;
	}

	public void DisposeHandle()
	{
		if (ShippingHandle != null)
		{
			((IDisposable)ShippingHandle).Dispose();
			ShippingHandle = null;
		}
	}

	internal void DisposeHandleIfRollbackIsRequired(GenerationId generationId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (ShippingHandle != null)
		{
			UniqueGeneration lastGeneration = ShippingHandle.LastGeneration;
			if (lastGeneration != (UniqueGeneration)null && lastGeneration.Generation >= generationId)
			{
				ULS.SendTraceTag(2401162u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Disposing shipping handle, it has come to far. Was past: {0} requested: {1}", new object[2] { lastGeneration.Generation, generationId }));
				DisposeHandle();
			}
		}
	}

	internal void MakeNewShippingHandleIfRequired(GenerationId requestGeneration, IJournalReader journalReader)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (ShippingHandle == null)
		{
			ULS.SendTraceTag(2401163u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Creating new shipping handle. Starting at generation: " + requestGeneration, new object[0]));
			ShippingHandle = journalReader.PrepareReadForShipping(requestGeneration);
		}
	}

	public void PulseError()
	{
		UpdateBuffer(null, Error, Transient, ErrorMessage);
	}

	public void UpdateBuffer(DataBuffer buffer, bool error, bool transient, string errorMessage, bool unblockOnError = true)
	{
		lock (bufferMutex)
		{
			if (buffer != null)
			{
				bufferMark = buffer.Low;
				Buffer = buffer;
			}
			else
			{
				bufferMark = (unblockOnError ? (-1) : 0);
			}
			Error = error;
			Transient = transient;
			ErrorMessage = errorMessage;
			WorkerMonitor.PulseAll((object)bufferMutex);
		}
	}

	public void EndGeneration()
	{
		lock (bufferMutex)
		{
			isGenerationComplete = true;
			DoneSending = sendMark == bufferMark;
		}
	}

	public void WaitForProgress(out int currentSendMark, out int currentBufferMark, out bool error, out string errorMessage)
	{
		lock (bufferMutex)
		{
			while (sendMark == bufferMark)
			{
				WorkerMonitor.Wait((object)bufferMutex);
			}
			currentSendMark = sendMark;
			currentBufferMark = bufferMark;
			error = Error;
			errorMessage = ErrorMessage;
			didReportProgress = true;
		}
	}

	public void UpdateSendMark(int newMark)
	{
		lock (bufferMutex)
		{
			if (didReportProgress)
			{
				sendMark = newMark;
				DoneSending = isGenerationComplete && sendMark == bufferMark;
			}
		}
	}

	public void ClearErrorStatus()
	{
		Error = false;
		ErrorMessage = null;
	}

	public override string ToString()
	{
		lock (bufferMutex)
		{
			return string.Format(CultureInfo.InvariantCulture, "ReadBufferWrapper(PrivateBuffer: {0}, IsGenerationComplete: {1}, SendMark: {2}, BufferMark: {3}, Error: {4}, Transient: {5}, Message: {6}, Buffer: {7})", PrivateBuffer, isGenerationComplete, sendMark, bufferMark, Error, Transient, ErrorMessage, Buffer);
		}
	}
}
