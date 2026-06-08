using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.InfoPath.Server.Upgrade;

internal class LogWrapper
{
	private class UpgradeLogWrapper : LogWrapper
	{
		private SPLog _log;

		internal UpgradeLogWrapper(SPLog log)
		{
			_log = log;
		}

		internal override void Debug(string message)
		{
			_log.Debug(message);
		}

		internal override void Debug(string message, Exception exception)
		{
			_log.Debug(message, exception);
		}

		internal override void Error(string message)
		{
			_log.Error(message);
		}

		internal override void Error(string message, Exception exception)
		{
			_log.Error(message, exception);
		}

		internal override void Info(string message)
		{
			_log.Info(message);
		}

		internal override void Info(string message, Exception exception)
		{
			_log.Info(message, exception);
		}

		internal override void Warning(string message)
		{
			_log.Warning(message);
		}

		internal override void Warning(string message, Exception exception)
		{
			_log.Warning(message, exception);
		}

		internal override void WriteLog(string message, LogLevel level)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			_log.WriteLog(message, level);
		}

		internal override void WriteLog(string message, Exception exception, LogLevel level)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			_log.WriteLog(message, exception, level);
		}
	}

	internal static LogWrapper Create(SPLog log)
	{
		return new UpgradeLogWrapper(log);
	}

	internal virtual void Debug(string message)
	{
		WriteLog(message, null, (LogLevel)2);
	}

	internal virtual void Debug(string message, Exception exception)
	{
		WriteLog(message, exception, (LogLevel)2);
	}

	internal virtual void Error(string message)
	{
		WriteLog(message, null, (LogLevel)5);
	}

	internal virtual void Error(string message, Exception exception)
	{
		WriteLog(message, exception, (LogLevel)5);
	}

	internal virtual void Info(string message)
	{
		WriteLog(message, null, (LogLevel)3);
	}

	internal virtual void Info(string message, Exception exception)
	{
		WriteLog(message, exception, (LogLevel)3);
	}

	internal virtual void Warning(string message)
	{
		WriteLog(message, null, (LogLevel)4);
	}

	internal virtual void Warning(string message, Exception exception)
	{
		WriteLog(message, exception, (LogLevel)4);
	}

	internal virtual void WriteLog(string message, LogLevel level)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		WriteLog(message, null, level);
	}

	internal virtual void WriteLog(string message, Exception exception, LogLevel level)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected I4, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected I4, but got Unknown
		if (exception != null)
		{
			ULS.SendTraceTag(1832018286u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.High, "UpgradeLogWrapper:WriteLog (level={0}) {1}. Exception:{2}", (int)level, message, exception.Message);
		}
		else
		{
			ULS.SendTraceTag(1832018287u, ULSCat.msoulscat_formservices_maintenance, ULSTraceLevel.Verbose, "UpgradeLogWrapper:WriteLog (level={0}) {1}", (int)level, message);
		}
	}
}
