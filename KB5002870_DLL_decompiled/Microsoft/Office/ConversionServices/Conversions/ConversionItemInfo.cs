using System;
using Microsoft.Office.Word.Server;

namespace Microsoft.Office.ConversionServices.Conversions;

public abstract class ConversionItemInfo
{
	private Ucid m_ucid;

	private string m_inputFile;

	private string m_outputFile;

	private Result? m_errorCode;

	private LocStringId? m_errorMessage;

	private DateTime? m_startTime;

	private DateTime? m_stopTime;

	private bool m_canceled;

	internal string ErrorMessage
	{
		get
		{
			if (!m_errorCode.HasValue || m_errorCode.Value == Result.NotFailed)
			{
				return string.Empty;
			}
			if (!m_errorMessage.HasValue)
			{
				m_errorMessage = ResourceHelper.GetLocStringIdFromResult(m_errorCode.Value);
			}
			return ResourceHelper.GetString(m_errorMessage.Value);
		}
	}

	internal Guid ConversionId => (Guid)m_ucid;

	internal string InputFile
	{
		get
		{
			return m_inputFile;
		}
		set
		{
			m_inputFile = value;
		}
	}

	internal string OutputFile
	{
		get
		{
			return m_outputFile;
		}
		set
		{
			m_outputFile = value;
		}
	}

	internal int ErrorCode
	{
		get
		{
			return (int)(m_errorCode ?? Result.NotFailed);
		}
		set
		{
			m_errorCode = (Result)value;
		}
	}

	internal bool Canceled
	{
		get
		{
			return m_canceled;
		}
		set
		{
			m_canceled = value;
		}
	}

	internal bool NotStarted
	{
		get
		{
			if (!m_canceled)
			{
				return !m_startTime.HasValue;
			}
			return false;
		}
	}

	internal bool InProgress
	{
		get
		{
			if (m_startTime.HasValue)
			{
				return !m_stopTime.HasValue;
			}
			return false;
		}
	}

	internal bool Succeeded
	{
		get
		{
			if (m_startTime.HasValue && m_stopTime.HasValue)
			{
				return !m_errorCode.HasValue;
			}
			return false;
		}
	}

	internal bool Failed
	{
		get
		{
			if (m_startTime.HasValue && m_stopTime.HasValue)
			{
				return m_errorCode.HasValue;
			}
			return false;
		}
	}

	internal DateTime? StartTime
	{
		get
		{
			return m_startTime;
		}
		set
		{
			m_startTime = value;
		}
	}

	internal DateTime? CompleteTime
	{
		get
		{
			return m_stopTime;
		}
		set
		{
			m_stopTime = value;
		}
	}

	internal ConversionItemInfo()
	{
	}

	internal ConversionItemInfo(Ucid ucid)
	{
		m_ucid = ucid;
	}
}
