using System;
using System.Globalization;
using System.ServiceModel;
using System.Web;
using Microsoft.Office.Access.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Server;

internal class RequestMonitoredScope : MandatoryUsingObject, IDisposable
{
	private RequestUsageData m_usageData;

	public RequestUsageData UsageData
	{
		get
		{
			if (m_usageData == null)
			{
				m_usageData = new RequestUsageData();
			}
			return m_usageData;
		}
	}

	public RequestMonitoredScope(AccessServicesSubsystem system, string operation)
	{
		UsageData.StartTime = DateTime.Now;
		UsageData.Subsystem = system;
		UsageData.Operation = operation;
	}

	public RequestMonitoredScope(AccessServicesSubsystem system, WebServiceMethod method)
		: this(system, method.ToString())
	{
	}

	public RequestMonitoredScope(AccessServicesSubsystem system, FrontEndWebMethod method)
		: this(system, method.ToString())
	{
	}

	internal RequestMonitoredScope(AccessServicesSubsystem system, DataAccessMethod method)
		: this(system, method.ToString())
	{
	}

	public RequestMonitoredScope(AccessServicesSubsystem system, WebMethodType method)
		: this(system, method.ToString())
	{
	}

	public RequestMonitoredScope(AccessServicesSubsystem system, SPEventReceiverType eventReceiver)
		: this(system, ((object)eventReceiver).ToString())
	{
	}//IL_0002: Unknown result type (might be due to invalid IL or missing references)


	void IDisposable.Dispose()
	{
		try
		{
			GC.SuppressFinalize(this);
			UsageData.EndTime = DateTime.Now;
			UsageData.WebUrl = GetWebUrl();
			RequestUsageProvider.WriteUsageData(UsageData);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5277120u, ULSCat.msoulscat_ACCSRV14_Unknown, ULSTraceLevel.Medium, "RequestMonitoredScope.Dispose: Consuming exception: {0}", ex);
		}
	}

	public void SetErrorDetails(Exception ex)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		UsageData.Error = ex.ToString();
		UsageData.ErrorType = ex.GetType().Name;
		if (ex is AccessServerMessageIdException)
		{
			UsageData.ErrorCode = ((AccessServerMessageIdException)ex).ExceptionMessage.Id.ToString();
		}
		else if (ex is SPException)
		{
			UsageData.ErrorCode = ((SPException)ex).ErrorCode.ToString(CultureInfo.InvariantCulture);
		}
		else if (ex is FaultException<AccessServerMessage>)
		{
			UsageData.ErrorCode = ((FaultException<AccessServerMessage>)ex).Detail.ErrorNumber.ToString();
		}
	}

	public static string GetWebUrl()
	{
		string result = string.Empty;
		try
		{
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(current);
				if (contextWeb != null)
				{
					result = contextWeb.Url;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5277121u, ULSCat.msoulscat_ACCSRV14_Unknown, ULSTraceLevel.Medium, "RequestMonitoredScope.GetWebUrl: Consuming exception: {0}", ex);
		}
		return result;
	}
}
