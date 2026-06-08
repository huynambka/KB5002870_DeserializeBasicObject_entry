using System;
using System.Threading;
using Microsoft.Office.Word.Server;

namespace Microsoft.Office.ConversionServices.Local;

internal class ImmediateConversionState
{
	private bool m_IsStream;

	private DateTime? m_LastPieceSubmitTime;

	private DateTime? m_FinishTime;

	private Guid? m_PartitionId;

	private Result? m_ErrorCode;

	private bool m_finished;

	private LocalConversionItem m_Item;

	private ManualResetEvent m_finishedWorkersEvent = new ManualResetEvent(initialState: false);

	private byte[] m_inputStreamBytes;

	private byte[] m_outputStreamBytes;

	private bool m_streamSubmitComplete;

	internal byte[] InputStreamBytes
	{
		get
		{
			return m_inputStreamBytes;
		}
		set
		{
			m_inputStreamBytes = value;
		}
	}

	internal byte[] OutputStreamBytes
	{
		get
		{
			return m_outputStreamBytes;
		}
		set
		{
			m_outputStreamBytes = value;
		}
	}

	internal bool IsStream => m_IsStream;

	internal DateTime? LastPieceSubmitTime
	{
		get
		{
			return m_LastPieceSubmitTime;
		}
		set
		{
			m_LastPieceSubmitTime = value;
		}
	}

	internal bool StreamSubmitComplete
	{
		get
		{
			return m_streamSubmitComplete;
		}
		set
		{
			m_streamSubmitComplete = value;
		}
	}

	internal DateTime? FinishTime
	{
		get
		{
			return m_FinishTime;
		}
		set
		{
			m_FinishTime = value;
		}
	}

	internal Guid? PartitionId
	{
		get
		{
			return m_PartitionId;
		}
		set
		{
			m_PartitionId = value;
		}
	}

	internal Result? ErrorCode
	{
		get
		{
			return m_ErrorCode;
		}
		set
		{
			m_ErrorCode = value;
		}
	}

	internal bool JobFinished
	{
		get
		{
			return m_finished;
		}
		set
		{
			m_finished = value;
		}
	}

	internal LocalConversionItem Item
	{
		get
		{
			return m_Item;
		}
		set
		{
			m_Item = value;
		}
	}

	internal ManualResetEvent FinishedWorkersEvent => m_finishedWorkersEvent;

	internal ImmediateConversionState(bool isStream, LocalConversionItem item, Guid? partitionId, bool isLastPiece)
	{
		m_IsStream = isStream;
		m_Item = item;
		m_PartitionId = partitionId;
		m_ErrorCode = Result.NotFailed;
		m_inputStreamBytes = null;
		m_outputStreamBytes = null;
		m_LastPieceSubmitTime = DateTime.Now;
		if (isStream)
		{
			m_streamSubmitComplete = isLastPiece;
		}
	}

	internal ImmediateConversionState(bool isStream, LocalConversionItem item, Guid? partitionId)
		: this(isStream, item, partitionId, isLastPiece: true)
	{
	}
}
