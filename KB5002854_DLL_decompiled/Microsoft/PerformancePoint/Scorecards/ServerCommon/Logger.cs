using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public static class Logger
{
	private const int maxMessageLen = 32000;

	private static void LogMessage(ULSEventBase eventTag, object message, int eventId)
	{
		if (message == null)
		{
			throw new ArgumentNullException("message");
		}
		try
		{
			if (ServerUtils.ShouldLog())
			{
				string text = string.Empty;
				if (eventId != 0)
				{
					string format = "\n\n" + ServerCommonResources.GetString("ErrorCode_PpmsErrorCode");
					text = string.Format(CultureInfo.CurrentCulture, format, new object[1] { eventId });
				}
				int num = 32000 - text.Length;
				StringBuilder stringBuilder = new StringBuilder();
				if (message.ToString().Length > num)
				{
					stringBuilder.Append(message.ToString().Substring(num));
				}
				else
				{
					stringBuilder.Append(message.ToString());
				}
				ULS.SendMappedEventTag(1701197946u, eventTag, stringBuilder.Append(text).ToString());
			}
		}
		catch
		{
		}
	}

	private static string BuildMessage(object message, Exception ex)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (message != null)
		{
			stringBuilder.Append(message.ToString());
		}
		if (ex != null)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append("\n\n");
			}
			stringBuilder.Append(ex.ToString());
		}
		return stringBuilder.ToString();
	}

	public static void Info(object message, int eventId)
	{
		LogMessage(ULSEvent.eventPpsUnmappedInformational_s, message, eventId);
	}

	public static void Info(object message)
	{
		Info(message, 0);
	}

	public static void Info(object message, ErrorCode errorCode)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected I4, but got Unknown
		Info(message, (int)errorCode);
	}

	public static void Warn(object message, int eventId)
	{
		LogMessage(ULSEvent.eventPpsUnmappedWarning_s, message, eventId);
	}

	public static void Warn(object message)
	{
		Warn(message, 0);
	}

	public static void Warn(object message, ErrorCode errorCode)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected I4, but got Unknown
		Warn(message, (int)errorCode);
	}

	public static void Warn(object message, Exception ex, int eventId)
	{
		Warn(BuildMessage(message, ex), eventId);
	}

	public static void Warn(object message, Exception ex)
	{
		Warn(message, ex, 0);
	}

	public static void Warn(object message, Exception ex, ErrorCode errorCode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected I4, but got Unknown
		Warn(message, ex, (int)errorCode);
	}

	public static void Error(object message, int eventId)
	{
		LogMessage(ULSEvent.eventPpsUnmappedError_s, message, eventId);
	}

	public static void Error(object message)
	{
		Error(message, 0);
	}

	public static void Error(object message, ErrorCode errorCode)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected I4, but got Unknown
		Error(message, (int)errorCode);
	}

	public static void Error(object message, Exception ex, int eventId)
	{
		Error(BuildMessage(message, ex), eventId);
	}

	public static void Error(object message, Exception ex)
	{
		Error(message, ex, 0);
	}

	public static void Error(object message, Exception ex, ErrorCode errorCode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected I4, but got Unknown
		Error(message, ex, (int)errorCode);
	}

	public static void Trace(string message)
	{
		ULS.SendTraceTag(1701198128u, ULSCat.msoulscat_PPS_MonitoringAndAnalytics, ULSTraceLevel.Verbose, message);
	}
}
