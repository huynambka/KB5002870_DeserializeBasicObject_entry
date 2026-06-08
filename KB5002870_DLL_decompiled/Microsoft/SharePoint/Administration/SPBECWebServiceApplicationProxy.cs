using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Runtime.InteropServices;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using System.Threading;
using Microsoft.Online.Administration.WebService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("8AD9A8B2-383D-473c-B13E-0706F4EC63BE")]
internal sealed class SPBECWebServiceApplicationProxy : SPServiceApplicationProxy
{
	internal delegate void CodeToRun(IBecWebService client);

	private const string EndpointConfigurationName = "BECWebService";

	[Persisted]
	private SPBECWebServiceClientCertificate m_ClientCertificate;

	[Persisted]
	private Uri m_ServiceEndpointUri;

	[Persisted]
	private bool m_DiagnosticLoggingEnabled;

	private ConfigurationChannelFactory<IBecWebService> m_ChannelFactory;

	private object m_ChannelFactoryLock = new object();

	private static Guid GenevaLogSwitch = new Guid("9737bc94-f20e-41cc-a17b-29df8f0d7e1f");

	public SPBECWebServiceClientCertificate ClientCertificate => m_ClientCertificate;

	public bool DiagnosticLoggingEnabled
	{
		get
		{
			return m_DiagnosticLoggingEnabled;
		}
		set
		{
			m_DiagnosticLoggingEnabled = value;
		}
	}

	public override string TypeName => SPResource.GetString(CultureInfo.CurrentCulture, "BECWebServiceApplicationProxyTypeName");

	public SPBECWebServiceApplicationProxy()
	{
	}

	internal SPBECWebServiceApplicationProxy(string name, SPBECWebServiceProxy serviceProxy, Uri serviceEndpointUri)
		: base(name, serviceProxy)
	{
		if (null == serviceEndpointUri)
		{
			throw new ArgumentNullException("serviceEndpointUri");
		}
		m_ServiceEndpointUri = serviceEndpointUri;
		m_ClientCertificate = new SPBECWebServiceClientCertificate(this);
	}

	internal void ExecuteOperation(string operationName, SPBECWebServiceOperationContext operationContext, CodeToRun codeToRun)
	{
		if (string.IsNullOrEmpty(operationName))
		{
			throw new ArgumentNullException("operationName");
		}
		if (operationContext == null)
		{
			throw new ArgumentNullException("operationContext");
		}
		if (codeToRun == null)
		{
			throw new ArgumentNullException("codeToRun");
		}
		try
		{
			SPBECWebServiceOperationStatus sPBECWebServiceOperationStatus = ExecuteOnChannel(operationName, operationContext, m_ServiceEndpointUri, codeToRun);
			if (SPBECWebServiceOperationResponseType.RetryableError == sPBECWebServiceOperationStatus.ResponseType)
			{
				ULS.SendTraceTag(2131351u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "Retrying the BEC web service operation '{0}'.", operationName);
				sPBECWebServiceOperationStatus = ExecuteOnChannel(operationName, operationContext, m_ServiceEndpointUri, codeToRun);
				if (sPBECWebServiceOperationStatus.ResponseType != SPBECWebServiceOperationResponseType.Success)
				{
					ULS.SendTraceTag(2131352u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The retried BEC web service operation '{0}' failed and will not be retried again.", operationName);
					throw sPBECWebServiceOperationStatus.Exception;
				}
			}
			else if (SPBECWebServiceOperationResponseType.Redirect == sPBECWebServiceOperationStatus.ResponseType)
			{
				ULS.SendTraceTag(2131353u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "Redirecting the BEC web service operation '{0}'.", operationName);
				List<string> redirectionServiceEndpoints = sPBECWebServiceOperationStatus.RedirectionServiceEndpoints;
				if (redirectionServiceEndpoints == null || 0 >= redirectionServiceEndpoints.Count)
				{
					throw sPBECWebServiceOperationStatus.Exception;
				}
				Uri serviceEndpointUri = new Uri(redirectionServiceEndpoints[0]);
				sPBECWebServiceOperationStatus = ExecuteOnChannel(operationName, operationContext, serviceEndpointUri, codeToRun);
				if (SPBECWebServiceOperationResponseType.RetryableError == sPBECWebServiceOperationStatus.ResponseType)
				{
					ULS.SendTraceTag(2131354u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "Retrying the redirected BEC web service operation '{0}'.", operationName);
					sPBECWebServiceOperationStatus = ExecuteOnChannel(operationName, operationContext, serviceEndpointUri, codeToRun);
					if (sPBECWebServiceOperationStatus.ResponseType != SPBECWebServiceOperationResponseType.Success)
					{
						ULS.SendTraceTag(2131355u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The redirected BEC web service operation '{0}' failed and will not be retried.", operationName);
						throw sPBECWebServiceOperationStatus.Exception;
					}
				}
				else if (SPBECWebServiceOperationResponseType.TransportError == sPBECWebServiceOperationStatus.ResponseType)
				{
					if (1 >= redirectionServiceEndpoints.Count)
					{
						ULS.SendTraceTag(2131356u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The redirected BEC web service operation '{0}' failed with a transport error.  Another url is not available, so the operation will not be retried.", operationName);
						throw sPBECWebServiceOperationStatus.Exception;
					}
					ULS.SendTraceTag(2131357u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The redirected BEC web service operation '{0}' failed with a transport error.  Retrying against the next redirect url.", operationName);
					serviceEndpointUri = new Uri(redirectionServiceEndpoints[1]);
					sPBECWebServiceOperationStatus = ExecuteOnChannel(operationName, operationContext, serviceEndpointUri, codeToRun);
					if (sPBECWebServiceOperationStatus.ResponseType != SPBECWebServiceOperationResponseType.Success)
					{
						ULS.SendTraceTag(2131358u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The redirected and retried BEC web service operation '{0}' failed and will not be retried again.", operationName);
						throw sPBECWebServiceOperationStatus.Exception;
					}
				}
			}
			else if (SPBECWebServiceOperationResponseType.TransportError == sPBECWebServiceOperationStatus.ResponseType)
			{
				ULS.SendTraceTag(2131359u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The BEC web service operation '{0}' failed with a transport error and will not be retried.", operationName);
				throw sPBECWebServiceOperationStatus.Exception;
			}
		}
		catch (Exception exception)
		{
			SPPrincipalManagementException ex = BuildException(exception);
			throw ex;
		}
	}

	private SPBECWebServiceOperationStatus ExecuteOnChannel(string operationName, SPBECWebServiceOperationContext operationContext, Uri serviceEndpointUri, CodeToRun codeToRun)
	{
		if (string.IsNullOrEmpty(operationName))
		{
			throw new ArgumentNullException("operationName");
		}
		if (operationContext == null)
		{
			throw new ArgumentNullException("operationContext");
		}
		if (null == serviceEndpointUri)
		{
			throw new ArgumentNullException("serviceEndpointUri");
		}
		if (codeToRun == null)
		{
			throw new ArgumentNullException("codeToRun");
		}
		ULS.SendTraceTag(2131360u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "ExecuteBECWebServiceOperation: OperationName '{0}', ServiceEndpointUri '{1}'", operationName, serviceEndpointUri.ToString());
		SPBECWebServiceOperationStatus result = null;
		IChannel channel = CreateBecWebServiceChannel(serviceEndpointUri, operationContext);
		try
		{
			using (new SPOutboundCallScope("BEC_SPBECWebServiceApplicationProxy_ExecuteOnChannel"))
			{
				using (new SPMonitoredScope("ExecuteBECWebServiceOperation: " + operationName))
				{
					codeToRun((IBecWebService)channel);
					channel.Close();
					result = new SPBECWebServiceOperationStatus(SPBECWebServiceOperationResponseType.Success);
					ULS.SendTraceTag(2131361u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "ExecuteBECWebServiceOperation: Operation '{0}' succeeded.", operationName);
				}
			}
		}
		catch (Exception ex)
		{
			if (!(ex is ThreadAbortException))
			{
				ULS.SendTraceTag(1865239u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "ExecuteBECWebServiceOperation: An exception occurred while executing operation '{0}'. Exception Details: {1}", operationName, ex.ToString());
			}
			if (ex is FaultException<BindingRedirectionException> { Detail: not null } ex2)
			{
				ULS.SendTraceTag(2131362u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "ExecuteBECWebServiceOperation: A binding redirect instruction was received from the BEC web service.");
				List<string> redirectionServiceEndpoints = new List<string>(ex2.Detail.Locations);
				SPBECWebServiceOperationStatus sPBECWebServiceOperationStatus = new SPBECWebServiceOperationStatus(SPBECWebServiceOperationResponseType.Redirect);
				sPBECWebServiceOperationStatus.Exception = ex;
				sPBECWebServiceOperationStatus.RedirectionServiceEndpoints = redirectionServiceEndpoints;
				result = sPBECWebServiceOperationStatus;
			}
			else if (ex is FaultException<ServiceUnavailableException> || ex is FaultException<InvalidHeaderException> || ex is ServerTooBusyException || ex is ChannelTerminatedException || ex is EndpointNotFoundException || ex is CommunicationObjectAbortedException || ex is TimeoutException)
			{
				ULS.SendTraceTag(2131363u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "ExecuteBECWebServiceOperation: A retryable exception was received from the BEC web service.");
				SPBECWebServiceOperationStatus sPBECWebServiceOperationStatus2 = new SPBECWebServiceOperationStatus(SPBECWebServiceOperationResponseType.RetryableError);
				sPBECWebServiceOperationStatus2.Exception = ex;
				result = sPBECWebServiceOperationStatus2;
			}
			else
			{
				if (ex is FaultException<Microsoft.Online.Administration.WebService.QuotaExceededException>)
				{
					ULS.SendTraceTag(2131392u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "ExecuteBECWebServiceOperation: The BEC web service reported that the tenant quota has been execeeded.");
					throw;
				}
				if (!(ex is CommunicationException) || ex is FaultException)
				{
					throw;
				}
				ULS.SendTraceTag(2131393u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "ExecuteBECWebServiceOperation: A transport exception was received from the BEC web service.");
				SPBECWebServiceOperationStatus sPBECWebServiceOperationStatus3 = new SPBECWebServiceOperationStatus(SPBECWebServiceOperationResponseType.TransportError);
				sPBECWebServiceOperationStatus3.Exception = ex;
				result = sPBECWebServiceOperationStatus3;
			}
		}
		finally
		{
			if (channel.State != CommunicationState.Closed)
			{
				channel.Abort();
			}
		}
		return result;
	}

	private IChannel CreateBecWebServiceChannel(Uri serviceEndpointUri, SPBECWebServiceOperationContext operationContext)
	{
		if (null == serviceEndpointUri)
		{
			throw new ArgumentNullException("serviceEndpointUri");
		}
		if (operationContext == null)
		{
			throw new ArgumentNullException("operationContext");
		}
		if (m_ChannelFactory == null)
		{
			lock (m_ChannelFactoryLock)
			{
				if (m_ChannelFactory == null)
				{
					string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\BEC");
					Configuration configuration = OpenClientConfiguration(currentGenericSetupPath);
					m_ChannelFactory = new ConfigurationChannelFactory<IBecWebService>("BECWebService", configuration, null);
					m_ChannelFactory.Credentials.ClientCertificate.Certificate = ClientCertificate.Certificate;
					SPBECWebServiceBehavior.Attach(m_ChannelFactory);
				}
			}
		}
		EndpointAddress address = new EndpointAddress(serviceEndpointUri);
		IChannel channel = (IChannel)m_ChannelFactory.CreateChannel(address);
		operationContext.DiagnosticLoggingEnabled = m_DiagnosticLoggingEnabled;
		if (channel is IContextChannel contextChannel)
		{
			contextChannel.Extensions.Add(operationContext);
		}
		return channel;
	}

	protected override void OnDeserialization()
	{
		m_ClientCertificate.SetServiceApplicationProxy(this);
	}

	internal static SPPrincipalManagementException BuildException(Exception exception)
	{
		if (exception == null)
		{
			throw new ArgumentNullException("exception");
		}
		SPPrincipalManagementException ex = null;
		if (exception is FaultException<ServicePrincipalNotFoundException>)
		{
			return new SPPrincipalManagementException(SPPrincipalManagementExceptionDetail.PrincipalNotFound, exception, SPResource.GetString("SpecifiedApplicationPrincipalDoesNotExist"));
		}
		if (exception is FaultException<UniquenessValidationException>)
		{
			return new SPPrincipalManagementException(SPPrincipalManagementExceptionDetail.UniquenessConstraintViolation, exception, SPResource.GetString("UniquenessConstraintViolated"));
		}
		if (exception is FaultException<Microsoft.Online.Administration.WebService.QuotaExceededException>)
		{
			return new SPPrincipalManagementException(SPPrincipalManagementExceptionDetail.QuotaExceeded, exception, SPResource.GetString("DirectoryQuotaExceeded"));
		}
		return new SPPrincipalManagementException(SPPrincipalManagementExceptionDetail.None, exception, SPResource.GetString("PrincipalManagementError"));
	}

	internal static SPBECWebServiceApplicationProxy GetServiceApplicationProxy(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		return serviceContext.GetDefaultProxy(typeof(SPBECWebServiceApplicationProxy)) as SPBECWebServiceApplicationProxy;
	}
}
