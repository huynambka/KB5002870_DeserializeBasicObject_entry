using System.Threading;
using Microsoft.Office.Word.Server;

namespace Microsoft.Office.ConversionServices.Service;

internal class SyncJobStatus
{
	private ManualResetEvent m_finishedEvent;

	private ManualResetEvent m_pollingThreadWaitHandle;

	private Result? m_errorCode;

	private byte[] m_outputStreamInBytes;

	internal ManualResetEvent FinishedEvent => m_finishedEvent;

	internal ManualResetEvent PollingThreadWaitHandle => m_pollingThreadWaitHandle;

	internal Result? ErrorCode
	{
		get
		{
			return m_errorCode;
		}
		set
		{
			m_errorCode = value;
		}
	}

	internal byte[] OutputStreamInBytes
	{
		get
		{
			return m_outputStreamInBytes;
		}
		set
		{
			m_outputStreamInBytes = value;
		}
	}

	internal SyncJobStatus()
	{
		m_finishedEvent = new ManualResetEvent(initialState: false);
		m_pollingThreadWaitHandle = new ManualResetEvent(initialState: false);
		m_errorCode = Result.NotFailed;
		m_outputStreamInBytes = null;
	}
}
