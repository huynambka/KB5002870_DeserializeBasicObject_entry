using System;
using System.Globalization;

namespace AzureJobs.Logging;

public class AzureJobsLog
{
	private static IAzureJobsLog m_log;

	public static IAzureJobsLog Log
	{
		get
		{
			return m_log;
		}
		set
		{
			m_log = value;
		}
	}

	public static void LogInformational(string message, params object[] param)
	{
		try
		{
			string message2 = string.Format(CultureInfo.InvariantCulture, message, param);
			m_log.LogInformational(message2);
		}
		catch (Exception exception)
		{
			LogException(exception);
		}
	}

	public static void LogWarning(string message, params object[] param)
	{
		try
		{
			string message2 = string.Format(CultureInfo.InvariantCulture, message, param);
			m_log.LogInformational(message2);
		}
		catch (Exception exception)
		{
			LogException(exception);
		}
	}

	public static void LogCritical(string message, params object[] param)
	{
		try
		{
			string message2 = string.Format(CultureInfo.InvariantCulture, message, param);
			m_log.LogCritical(message2);
		}
		catch (Exception exception)
		{
			LogException(exception);
		}
	}

	public static void LogException(Exception exception)
	{
		m_log.LogException(exception);
	}
}
