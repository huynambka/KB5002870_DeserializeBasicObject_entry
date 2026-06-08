using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPRequestManagementCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
{
	private long? m_RequestManagementUploadDuration = null;

	private long? m_RequestManagementDownloadDuration = null;

	private long? m_RequestManagementResponseDuration = null;

	private string m_RequestManagementRoutedServerUrl;

	private bool m_RequestManagementThrottled;

	public long? RequestManagementUploadDuration
	{
		get
		{
			return m_RequestManagementUploadDuration;
		}
		set
		{
			m_RequestManagementUploadDuration = value;
		}
	}

	public long? RequestManagementDownloadDuration
	{
		get
		{
			return m_RequestManagementDownloadDuration;
		}
		set
		{
			m_RequestManagementDownloadDuration = value;
		}
	}

	public long? RequestManagementResponseDuration
	{
		get
		{
			return m_RequestManagementResponseDuration;
		}
		set
		{
			m_RequestManagementResponseDuration = value;
		}
	}

	public string RequestManagementRoutedServerUrl
	{
		get
		{
			return m_RequestManagementRoutedServerUrl;
		}
		set
		{
			m_RequestManagementRoutedServerUrl = value;
		}
	}

	public bool RequestManagementThrottled
	{
		get
		{
			return m_RequestManagementThrottled;
		}
		set
		{
			m_RequestManagementThrottled = value;
		}
	}

	string ISPPerformanceMonitor.Name => "Request Management";

	string ISPPerformanceMonitor.Description => "Request Management Counters";

	object ISPPerformanceMonitor.Value => null;

	bool ISPPerformanceMonitor.ValueIsExcessive => false;

	void IDisposable.Dispose()
	{
	}

	string ISPPerformanceMonitor.RenderValueForWeb()
	{
		return "";
	}
}
