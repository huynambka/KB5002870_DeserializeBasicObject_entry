using System;

namespace Microsoft.Office.Access.Services;

public sealed class ResponseTimeUsageData
{
	private string m_databaseName;

	private AccessServicesSubsystem m_measureAtLocation;

	private string m_operationType;

	private DateTime m_startTime;

	private DateTime m_endTime;

	private string m_errorDescription;

	private string m_errorType;

	private string m_errorCode;

	private string m_notesForResponseTime;

	public string DatabaseName
	{
		get
		{
			return m_databaseName;
		}
		set
		{
			m_databaseName = value;
		}
	}

	public AccessServicesSubsystem Location
	{
		get
		{
			return m_measureAtLocation;
		}
		set
		{
			m_measureAtLocation = value;
		}
	}

	public string Operation
	{
		get
		{
			return m_operationType;
		}
		set
		{
			m_operationType = value;
		}
	}

	public DateTime StartTime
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

	public DateTime EndTime
	{
		get
		{
			return m_endTime;
		}
		set
		{
			m_endTime = value;
		}
	}

	public string ErrorDescription
	{
		get
		{
			return m_errorDescription;
		}
		set
		{
			m_errorDescription = value;
		}
	}

	public string ErrorType
	{
		get
		{
			return m_errorType;
		}
		set
		{
			m_errorType = value;
		}
	}

	public string ErrorCode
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

	public string Notes
	{
		get
		{
			return m_notesForResponseTime;
		}
		set
		{
			m_notesForResponseTime = value;
		}
	}

	public ResponseTimeUsageData()
	{
		InitializeWithDefaultValues();
	}

	private void InitializeWithDefaultValues()
	{
		m_databaseName = string.Empty;
		m_measureAtLocation = AccessServicesSubsystem.Unknown;
		m_operationType = string.Empty;
		m_startTime = DateTime.MinValue;
		m_endTime = DateTime.MinValue;
	}
}
