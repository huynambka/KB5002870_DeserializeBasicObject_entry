using System;
using Microsoft.Office.Word.Server;

namespace Microsoft.Office.ConversionServices.Service;

internal sealed class BatchItem : IFormattable
{
	private Ucid m_ucid;

	private string m_inputFile;

	private string m_outputFile;

	private Guid? m_workerServerInstanceId;

	private byte m_attemptsRemaining;

	private Result? m_errorCode;

	private DateTime? m_startTime;

	private bool m_startNewAttempt;

	private DateTime m_createTime;

	private bool m_pseudoRestart;

	internal Ucid Ucid
	{
		get
		{
			return m_ucid;
		}
		set
		{
			m_ucid = value;
		}
	}

	public ulong JobId
	{
		get
		{
			return m_ucid.JobId;
		}
		set
		{
			m_ucid.JobId = value;
		}
	}

	public short GroupId
	{
		get
		{
			return m_ucid.GroupId;
		}
		set
		{
			m_ucid.GroupId = value;
		}
	}

	public int ItemId
	{
		get
		{
			return m_ucid.ItemId;
		}
		set
		{
			m_ucid.ItemId = value;
		}
	}

	public string InputFile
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

	public string OutputFile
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

	internal Guid? WorkerServerInstanceId
	{
		get
		{
			return m_workerServerInstanceId;
		}
		set
		{
			m_workerServerInstanceId = value;
		}
	}

	internal byte AttemptsRemaining
	{
		get
		{
			return m_attemptsRemaining;
		}
		set
		{
			m_attemptsRemaining = value;
		}
	}

	public Result? ErrorCode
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

	public DateTime? StartTime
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

	public DateTime CreateTime
	{
		get
		{
			return m_createTime;
		}
		set
		{
			m_createTime = value;
		}
	}

	public bool PseudoRestart
	{
		get
		{
			return m_pseudoRestart;
		}
		set
		{
			m_pseudoRestart = value;
		}
	}

	public bool StartNewAttempt
	{
		get
		{
			return m_startNewAttempt;
		}
		set
		{
			m_startNewAttempt = value;
		}
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		if (string.Equals(format, "T", StringComparison.Ordinal))
		{
			return string.Format(formatProvider, "Item {0}", new object[1] { Ucid });
		}
		return ToString();
	}
}
