using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal abstract class SearchServiceHostFactoryBase<T> : ServiceHostFactoryBase
{
	protected ServiceHost DoCreateServiceHost(string constructorString, Uri[] baseAddresses)
	{
		ServiceHost serviceHost = null;
		for (int i = 0; i < 7; i++)
		{
			try
			{
				serviceHost = new ServiceHost(typeof(T), baseAddresses);
				SPIisWebServiceApplication.ConfigureServiceHost((ServiceHostBase)serviceHost, (SPServiceAuthenticationMode)0);
				if (SharePointServiceHostUtils.ValidateServiceHost(serviceHost))
				{
					break;
				}
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(19977360u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceHostFactory.CreateServiceHost: Exception occurred. Exception was {1}", ex3);
			}
			SafeAbort(serviceHost, typeof(T).Name);
			if (i < 6)
			{
				int num = (int)Math.Pow(2.0, i + 2);
				ULS.SendTraceTag(19977361u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceHostFactory.CreateServiceHost: Will retry in {0}s.", num);
				Thread.Sleep(num * 1000);
				continue;
			}
			ULS.SendTraceTag(19977362u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "SearchServiceHostFactory.CreateServiceHost: Unable to reconnect after {0} attempts. Giving up.", 7);
			throw new TimeoutException("Unable to create a service host within allotted timeout");
		}
		ULS.SendTraceTag(19977363u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SearchServiceHostFactory.CreateServiceHost: Completed.");
		return serviceHost;
	}

	internal static void SafeAbort(ICommunicationObject communicationObject, string message)
	{
		if (communicationObject != null && communicationObject.State != CommunicationState.Closed)
		{
			try
			{
				communicationObject.Abort();
			}
			catch (CommunicationException ex)
			{
				ULS.SendTraceTag(19977364u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Exception when aborting communication object " + message + ": " + Logs.FormatException((Exception)ex));
			}
			catch (TimeoutException ex2)
			{
				ULS.SendTraceTag(19977365u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Timeout when aborting communication object " + message + ": " + Logs.FormatException((Exception)ex2));
			}
			catch (ObjectDisposedException ex3)
			{
				ULS.SendTraceTag(19977366u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Monitorable, "Object already disposed when aborting communication object " + message + ": " + Logs.FormatException((Exception)ex3));
			}
		}
	}
}
