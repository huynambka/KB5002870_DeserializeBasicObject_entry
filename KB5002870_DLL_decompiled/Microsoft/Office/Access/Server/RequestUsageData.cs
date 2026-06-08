using System;

namespace Microsoft.Office.Access.Server;

public sealed class RequestUsageData
{
	private AccessServicesSubsystem m_subsystem;

	private string m_operation;

	private string m_webUrl;

	private DateTime m_startTime;

	private DateTime m_endTime;

	private string m_error;

	private string m_errorType;

	private string m_errorCode;

	public AccessServicesSubsystem Subsystem
	{
		get
		{
			return m_subsystem;
		}
		set
		{
			m_subsystem = value;
		}
	}

	public string Operation
	{
		get
		{
			return m_operation;
		}
		set
		{
			m_operation = value;
		}
	}

	public string WebUrl
	{
		get
		{
			return m_webUrl;
		}
		set
		{
			m_webUrl = value;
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

	public string Error
	{
		get
		{
			return m_error;
		}
		set
		{
			m_error = value;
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

	public RequestUsageData()
	{
		InitializeValues();
	}

	private void InitializeValues()
	{
		m_subsystem = AccessServicesSubsystem.Unknown;
		m_operation = string.Empty;
		m_webUrl = string.Empty;
		m_startTime = DateTime.MinValue;
		m_endTime = DateTime.MinValue;
		m_error = string.Empty;
		m_errorType = string.Empty;
		m_errorCode = string.Empty;
	}
}
