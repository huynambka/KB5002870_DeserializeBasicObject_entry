using System;
using System.Runtime.CompilerServices;
using System.Web;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class RequestMonitoredScope : IDisposable
{
	private delegate void MonitoredScopeOperation();

	private RequestUsageEntry m_usageEntry;

	public RequestUsageEntry UsageEntry
	{
		get
		{
			if (m_usageEntry == null)
			{
				m_usageEntry = new RequestUsageEntry();
			}
			return m_usageEntry;
		}
	}

	public RequestMonitoredScope(string location, string operation)
	{
		RequestMonitoredScope requestMonitoredScope = this;
		MonitoredScopeOperation operation2 = delegate
		{
			requestMonitoredScope.InitializeUsageData(location, operation);
		};
		ExecuteMonitoredScopeOperation(operation2);
	}

	void IDisposable.Dispose()
	{
		ExecuteMonitoredScopeOperation(delegate
		{
			GC.SuppressFinalize(this);
			WriteUsageData();
		});
	}

	public void SetErrorDetails(Exception ex)
	{
		ExecuteMonitoredScopeOperation(delegate
		{
			ExtractErrorInfo(ex);
		});
	}

	public static string GetRequestUrl()
	{
		string requestUrl = string.Empty;
		ExecuteMonitoredScopeOperation(delegate
		{
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				HttpRequest request = current.Request;
				requestUrl = ((request != null) ? request.Url.ToString() : string.Empty);
			}
		});
		return requestUrl;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void InitializeUsageData(string location, string operation)
	{
		UsageEntry.StartTime = DateTime.Now;
		UsageEntry.Location = location;
		UsageEntry.Operation = operation;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ExtractErrorInfo(Exception ex)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(UsageEntry.Error))
		{
			UsageEntry.Error = ex.ToString();
			UsageEntry.ErrorType = ex.GetType().Name;
			if (ex is SPException)
			{
				UsageEntry.ErrorCode = ((SPException)ex).ErrorCode.ToString();
			}
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void WriteUsageData()
	{
		UsageEntry.EndTime = DateTime.Now;
		UsageEntry.RequestUrl = GetRequestUrl();
		RequestUsageProvider.WriteUsageData(UsageEntry);
	}

	private static void ExecuteMonitoredScopeOperation(MonitoredScopeOperation operation)
	{
		try
		{
			if (!PartialTrustExecutorHelper.IsPartialTrustAppDomain)
			{
				operation();
			}
			else
			{
				ULS.SendTraceTag(4012243u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "RequestMonitoredScope: Usage logging is disabled in Partial Trust AppDomain. Skipping operation");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4012244u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Medium, "RequestMonitoredScope: Consuming exception: {0}", ex);
		}
	}
}
