using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal class SPUserCodeReliabilityMonitor : IDisposable
{
	private SPReliabilityMonitor m_monitor;

	private bool m_disposed;

	internal SPUserCodeReliabilityMonitor(string label, uint startTag, uint successTag, uint unknownFailureTag, Guid siteSubscriptionId)
	{
		TryCreateMonitor(label, startTag, successTag, unknownFailureTag, siteSubscriptionId);
	}

	public void Dispose()
	{
		TryDispose();
	}

	internal void ExpectedFailure(uint tag, string message, params object[] args)
	{
		TryMonitor(isExpectedFailure: true, tag, message, args);
	}

	internal void UnexpectedFailure(uint tag, string message, params object[] args)
	{
		TryMonitor(isExpectedFailure: false, tag, message, args);
	}

	internal void Success()
	{
		TrySuccess();
	}

	internal static void ExpectedFailure(SPUserCodeReliabilityMonitor monitor, uint tag, string message, params object[] args)
	{
		monitor?.ExpectedFailure(tag, message, args);
	}

	internal static void UnexpectedFailure(SPUserCodeReliabilityMonitor monitor, uint tag, string message, params object[] args)
	{
		monitor?.UnexpectedFailure(tag, message, args);
	}

	private void TryCreateMonitor(string label, uint startTag, uint successTag, uint unknownFailureTag, Guid siteSubscriptionId)
	{
		try
		{
			m_monitor = new SPReliabilityMonitor(label, startTag, successTag, unknownFailureTag, SPLogType.Diagnostic);
			m_monitor.SiteSubscriptionId = siteSubscriptionId;
		}
		catch (Exception ex)
		{
			m_monitor = null;
			try
			{
				ULS.SendTraceTag(17929488u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Reliability monitoring failed to initialize. Failure will be ignored and operation will continue. Exception is {0}.", ex.ToString());
			}
			catch
			{
			}
		}
	}

	private void TryMonitor(bool isExpectedFailure, uint tag, string message, params object[] args)
	{
		try
		{
			if (m_monitor != null)
			{
				string text = null;
				text = (string.IsNullOrEmpty(message) ? string.Empty : ((args == null || 0 >= args.Length) ? message : string.Format(CultureInfo.InvariantCulture, message, args)));
				if (isExpectedFailure)
				{
					m_monitor.ExpectedFailure(tag, text);
				}
				else
				{
					m_monitor.UnexpectedFailure(tag, text);
				}
			}
		}
		catch (Exception ex)
		{
			try
			{
				ULS.SendTraceTag(17929489u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Reliability monitoring failed to log. Failure will be ignored and operation will continue. Exception is {0}.", ex.ToString());
			}
			catch
			{
			}
		}
	}

	private void TrySuccess()
	{
		try
		{
			if (m_monitor != null)
			{
				m_monitor.Success();
			}
		}
		catch (Exception ex)
		{
			try
			{
				ULS.SendTraceTag(17929490u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Reliability monitoring failed to log success. Failure will be ignored and operation will continue. Exception is {0}.", ex.ToString());
			}
			catch
			{
			}
		}
	}

	private void TryDispose()
	{
		try
		{
			if (!m_disposed)
			{
				m_disposed = true;
				if (m_monitor != null)
				{
					m_monitor.Dispose();
					m_monitor = null;
				}
			}
		}
		catch (Exception ex)
		{
			try
			{
				ULS.SendTraceTag(17929491u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Reliability monitoring failed to dispose. Failure will be ignored and operation will continue. Exception is {0}.", ex.ToString());
			}
			catch
			{
			}
		}
	}
}
