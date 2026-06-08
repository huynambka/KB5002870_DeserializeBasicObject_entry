using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

internal class SPUserCodeServiceMapServer
{
	private SPUserCodeServiceInstance instance;

	public SPUserCodeServiceInstance Instance
	{
		get
		{
			return instance;
		}
		set
		{
			instance = value;
		}
	}

	public SPUserCodeServiceMapServer(SPUserCodeServiceInstance instance)
	{
		this.instance = instance;
	}

	public ISPUserCodeExecutionHostProxy Open()
	{
		ISPUserCodeExecutionHostProxy iSPUserCodeExecutionHostProxy = null;
		try
		{
			object obj = Activator.GetObject(typeof(ISPUserCodeExecutionHostProxy), instance.ServiceUrl);
			return obj as ISPUserCodeExecutionHostProxy;
		}
		catch (Exception innerException)
		{
			throw SPUserCodeTracing.TraceExceptionTag(1717908587u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorActivatingRemoteWorkerProcessObjectException"), innerException), null);
		}
	}

	public bool Ping()
	{
		bool result = true;
		string text = null;
		if (null != instance)
		{
			text = instance.ServiceUrl;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "<unknown>";
		}
		string name = string.Format(CultureInfo.InvariantCulture, "SPUserCodeServiceMapServer call into user code host at service {0} to see if it is alive.", new object[1] { text });
		using (SPMonitoredScopeFactory.Create(TaggingUtilities.ReserveTag(7177610u), ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, name))
		{
			try
			{
				ISPUserCodeExecutionHostProxy iSPUserCodeExecutionHostProxy = Open();
				result = iSPUserCodeExecutionHostProxy.Ping();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7177611u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.High, "Failed to contact user code host at service {0}. Exception will be ignored. Exception: {1}", text, ex.ToString());
				result = false;
			}
		}
		return result;
	}
}
