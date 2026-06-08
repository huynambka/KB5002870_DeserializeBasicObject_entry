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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003B7 RID: 951
	[Guid("8AD9A8B2-383D-473c-B13E-0706F4EC63BE")]
	internal sealed class SPBECWebServiceApplicationProxy : SPServiceApplicationProxy
	{
		// Token: 0x06002D6C RID: 11628 RVA: 0x001F3894 File Offset: 0x001F1A94
		public SPBECWebServiceApplicationProxy()
		{
		}

		// Token: 0x06002D6D RID: 11629 RVA: 0x001F38A7 File Offset: 0x001F1AA7
		internal SPBECWebServiceApplicationProxy(string name, SPBECWebServiceProxy serviceProxy, Uri serviceEndpointUri)
			: base(name, serviceProxy)
		{
			if (null == serviceEndpointUri)
			{
				throw new ArgumentNullException("serviceEndpointUri");
			}
			this.m_ServiceEndpointUri = serviceEndpointUri;
			this.m_ClientCertificate = new SPBECWebServiceClientCertificate(this);
		}

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x06002D6E RID: 11630 RVA: 0x001F38E3 File Offset: 0x001F1AE3
		public SPBECWebServiceClientCertificate ClientCertificate
		{
			get
			{
				return this.m_ClientCertificate;
			}
		}

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x06002D6F RID: 11631 RVA: 0x001F38EB File Offset: 0x001F1AEB
		// (set) Token: 0x06002D70 RID: 11632 RVA: 0x001F38F3 File Offset: 0x001F1AF3
		public bool DiagnosticLoggingEnabled
		{
			get
			{
				return this.m_DiagnosticLoggingEnabled;
			}
			set
			{
				this.m_DiagnosticLoggingEnabled = value;
			}
		}

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x06002D71 RID: 11633 RVA: 0x001F38FC File Offset: 0x001F1AFC
		public override string TypeName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentCulture, "BECWebServiceApplicationProxyTypeName", new object[0]);
			}
		}

		// Token: 0x06002D72 RID: 11634 RVA: 0x001F3914 File Offset: 0x001F1B14
		internal void ExecuteOperation(string operationName, SPBECWebServiceOperationContext operationContext, SPBECWebServiceApplicationProxy.CodeToRun codeToRun)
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
				SPBECWebServiceOperationStatus spbecwebServiceOperationStatus = this.ExecuteOnChannel(operationName, operationContext, this.m_ServiceEndpointUri, codeToRun);
				if (SPBECWebServiceOperationResponseType.RetryableError == spbecwebServiceOperationStatus.ResponseType)
				{
					ULS.SendTraceTag(2131351U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "Retrying the BEC web service operation '{0}'.", new object[] { operationName });
					spbecwebServiceOperationStatus = this.ExecuteOnChannel(operationName, operationContext, this.m_ServiceEndpointUri, codeToRun);
					if (spbecwebServiceOperationStatus.ResponseType != SPBECWebServiceOperationResponseType.Success)
					{
						ULS.SendTraceTag(2131352U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The retried BEC web service operation '{0}' failed and will not be retried again.", new object[] { operationName });
						throw spbecwebServiceOperationStatus.Exception;
					}
				}
				else if (SPBECWebServiceOperationResponseType.Redirect == spbecwebServiceOperationStatus.ResponseType)
				{
					ULS.SendTraceTag(2131353U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "Redirecting the BEC web service operation '{0}'.", new object[] { operationName });
					List<string> redirectionServiceEndpoints = spbecwebServiceOperationStatus.RedirectionServiceEndpoints;
					if (redirectionServiceEndpoints == null || 0 >= redirectionServiceEndpoints.Count)
					{
						throw spbecwebServiceOperationStatus.Exception;
					}
					Uri uri = new Uri(redirectionServiceEndpoints[0]);
					spbecwebServiceOperationStatus = this.ExecuteOnChannel(operationName, operationContext, uri, codeToRun);
					if (SPBECWebServiceOperationResponseType.RetryableError == spbecwebServiceOperationStatus.ResponseType)
					{
						ULS.SendTraceTag(2131354U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "Retrying the redirected BEC web service operation '{0}'.", new object[] { operationName });
						spbecwebServiceOperationStatus = this.ExecuteOnChannel(operationName, operationContext, uri, codeToRun);
						if (spbecwebServiceOperationStatus.ResponseType != SPBECWebServiceOperationResponseType.Success)
						{
							ULS.SendTraceTag(2131355U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The redirected BEC web service operation '{0}' failed and will not be retried.", new object[] { operationName });
							throw spbecwebServiceOperationStatus.Exception;
						}
					}
					else if (SPBECWebServiceOperationResponseType.TransportError == spbecwebServiceOperationStatus.ResponseType)
					{
						if (1 >= redirectionServiceEndpoints.Count)
						{
							ULS.SendTraceTag(2131356U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The redirected BEC web service operation '{0}' failed with a transport error.  Another url is not available, so the operation will not be retried.", new object[] { operationName });
							throw spbecwebServiceOperationStatus.Exception;
						}
						ULS.SendTraceTag(2131357U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The redirected BEC web service operation '{0}' failed with a transport error.  Retrying against the next redirect url.", new object[] { operationName });
						uri = new Uri(redirectionServiceEndpoints[1]);
						spbecwebServiceOperationStatus = this.ExecuteOnChannel(operationName, operationContext, uri, codeToRun);
						if (spbecwebServiceOperationStatus.ResponseType != SPBECWebServiceOperationResponseType.Success)
						{
							ULS.SendTraceTag(2131358U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The redirected and retried BEC web service operation '{0}' failed and will not be retried again.", new object[] { operationName });
							throw spbecwebServiceOperationStatus.Exception;
						}
					}
				}
				else if (SPBECWebServiceOperationResponseType.TransportError == spbecwebServiceOperationStatus.ResponseType)
				{
					ULS.SendTraceTag(2131359U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The BEC web service operation '{0}' failed with a transport error and will not be retried.", new object[] { operationName });
					throw spbecwebServiceOperationStatus.Exception;
				}
			}
			catch (Exception ex)
			{
				SPPrincipalManagementException ex2 = SPBECWebServiceApplicationProxy.BuildException(ex);
				throw ex2;
			}
		}

		// Token: 0x06002D73 RID: 11635 RVA: 0x001F3BBC File Offset: 0x001F1DBC
		private SPBECWebServiceOperationStatus ExecuteOnChannel(string operationName, SPBECWebServiceOperationContext operationContext, Uri serviceEndpointUri, SPBECWebServiceApplicationProxy.CodeToRun codeToRun)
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
			ULS.SendTraceTag(2131360U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "ExecuteBECWebServiceOperation: OperationName '{0}', ServiceEndpointUri '{1}'", new object[]
			{
				operationName,
				serviceEndpointUri.ToString()
			});
			SPBECWebServiceOperationStatus spbecwebServiceOperationStatus = null;
			IChannel channel = this.CreateBecWebServiceChannel(serviceEndpointUri, operationContext);
			try
			{
				using (new SPOutboundCallScope("BEC_SPBECWebServiceApplicationProxy_ExecuteOnChannel"))
				{
					using (new SPMonitoredScope("ExecuteBECWebServiceOperation: " + operationName))
					{
						codeToRun((IBecWebService)channel);
						channel.Close();
						spbecwebServiceOperationStatus = new SPBECWebServiceOperationStatus(SPBECWebServiceOperationResponseType.Success);
						ULS.SendTraceTag(2131361U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "ExecuteBECWebServiceOperation: Operation '{0}' succeeded.", new object[] { operationName });
					}
				}
			}
			catch (Exception ex)
			{
				if (!(ex is ThreadAbortException))
				{
					ULS.SendTraceTag(1865239U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "ExecuteBECWebServiceOperation: An exception occurred while executing operation '{0}'. Exception Details: {1}", new object[]
					{
						operationName,
						ex.ToString()
					});
				}
				FaultException<BindingRedirectionException> faultException = ex as FaultException<BindingRedirectionException>;
				if (faultException != null && faultException.Detail != null)
				{
					ULS.SendTraceTag(2131362U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "ExecuteBECWebServiceOperation: A binding redirect instruction was received from the BEC web service.");
					List<string> list = new List<string>(faultException.Detail.Locations);
					spbecwebServiceOperationStatus = new SPBECWebServiceOperationStatus(SPBECWebServiceOperationResponseType.Redirect)
					{
						Exception = ex,
						RedirectionServiceEndpoints = list
					};
				}
				else if (ex is FaultException<ServiceUnavailableException> || ex is FaultException<InvalidHeaderException> || ex is ServerTooBusyException || ex is ChannelTerminatedException || ex is EndpointNotFoundException || ex is CommunicationObjectAbortedException || ex is TimeoutException)
				{
					ULS.SendTraceTag(2131363U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "ExecuteBECWebServiceOperation: A retryable exception was received from the BEC web service.");
					spbecwebServiceOperationStatus = new SPBECWebServiceOperationStatus(SPBECWebServiceOperationResponseType.RetryableError)
					{
						Exception = ex
					};
				}
				else
				{
					if (ex is FaultException<Microsoft.Online.Administration.WebService.QuotaExceededException>)
					{
						ULS.SendTraceTag(2131392U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "ExecuteBECWebServiceOperation: The BEC web service reported that the tenant quota has been execeeded.");
						throw;
					}
					if (!(ex is CommunicationException) || ex is FaultException)
					{
						throw;
					}
					ULS.SendTraceTag(2131393U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "ExecuteBECWebServiceOperation: A transport exception was received from the BEC web service.");
					spbecwebServiceOperationStatus = new SPBECWebServiceOperationStatus(SPBECWebServiceOperationResponseType.TransportError)
					{
						Exception = ex
					};
				}
			}
			finally
			{
				if (channel.State != CommunicationState.Closed)
				{
					channel.Abort();
				}
			}
			return spbecwebServiceOperationStatus;
		}

		// Token: 0x06002D74 RID: 11636 RVA: 0x001F3E94 File Offset: 0x001F2094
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
			if (this.m_ChannelFactory == null)
			{
				lock (this.m_ChannelFactoryLock)
				{
					if (this.m_ChannelFactory == null)
					{
						string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("WebClients\\BEC");
						Configuration configuration = this.OpenClientConfiguration(currentGenericSetupPath);
						this.m_ChannelFactory = new ConfigurationChannelFactory<IBecWebService>("BECWebService", configuration, null);
						this.m_ChannelFactory.Credentials.ClientCertificate.Certificate = this.ClientCertificate.Certificate;
						SPBECWebServiceBehavior.Attach(this.m_ChannelFactory);
					}
				}
			}
			EndpointAddress endpointAddress = new EndpointAddress(serviceEndpointUri, new AddressHeader[0]);
			IChannel channel = (IChannel)this.m_ChannelFactory.CreateChannel(endpointAddress);
			operationContext.DiagnosticLoggingEnabled = this.m_DiagnosticLoggingEnabled;
			IContextChannel contextChannel = channel as IContextChannel;
			if (contextChannel != null)
			{
				contextChannel.Extensions.Add(operationContext);
			}
			return channel;
		}

		// Token: 0x06002D75 RID: 11637 RVA: 0x001F3F9C File Offset: 0x001F219C
		protected override void OnDeserialization()
		{
			this.m_ClientCertificate.SetServiceApplicationProxy(this);
		}

		// Token: 0x06002D76 RID: 11638 RVA: 0x001F3FAC File Offset: 0x001F21AC
		internal static SPPrincipalManagementException BuildException(Exception exception)
		{
			if (exception == null)
			{
				throw new ArgumentNullException("exception");
			}
			SPPrincipalManagementException ex;
			if (exception is FaultException<ServicePrincipalNotFoundException>)
			{
				ex = new SPPrincipalManagementException(SPPrincipalManagementExceptionDetail.PrincipalNotFound, exception, SPResource.GetString("SpecifiedApplicationPrincipalDoesNotExist", new object[0]));
			}
			else if (exception is FaultException<UniquenessValidationException>)
			{
				ex = new SPPrincipalManagementException(SPPrincipalManagementExceptionDetail.UniquenessConstraintViolation, exception, SPResource.GetString("UniquenessConstraintViolated", new object[0]));
			}
			else if (exception is FaultException<Microsoft.Online.Administration.WebService.QuotaExceededException>)
			{
				ex = new SPPrincipalManagementException(SPPrincipalManagementExceptionDetail.QuotaExceeded, exception, SPResource.GetString("DirectoryQuotaExceeded", new object[0]));
			}
			else
			{
				ex = new SPPrincipalManagementException(SPPrincipalManagementExceptionDetail.None, exception, SPResource.GetString("PrincipalManagementError", new object[0]));
			}
			return ex;
		}

		// Token: 0x06002D77 RID: 11639 RVA: 0x001F4048 File Offset: 0x001F2248
		internal static SPBECWebServiceApplicationProxy GetServiceApplicationProxy(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			return serviceContext.GetDefaultProxy(typeof(SPBECWebServiceApplicationProxy)) as SPBECWebServiceApplicationProxy;
		}

		// Token: 0x040020CF RID: 8399
		private const string EndpointConfigurationName = "BECWebService";

		// Token: 0x040020D0 RID: 8400
		[Persisted]
		private SPBECWebServiceClientCertificate m_ClientCertificate;

		// Token: 0x040020D1 RID: 8401
		[Persisted]
		private Uri m_ServiceEndpointUri;

		// Token: 0x040020D2 RID: 8402
		[Persisted]
		private bool m_DiagnosticLoggingEnabled;

		// Token: 0x040020D3 RID: 8403
		private ConfigurationChannelFactory<IBecWebService> m_ChannelFactory;

		// Token: 0x040020D4 RID: 8404
		private object m_ChannelFactoryLock = new object();

		// Token: 0x040020D5 RID: 8405
		private static Guid GenevaLogSwitch = new Guid("9737bc94-f20e-41cc-a17b-29df8f0d7e1f");

		// Token: 0x020003B8 RID: 952
		// (Invoke) Token: 0x06002D7A RID: 11642
		internal delegate void CodeToRun(IBecWebService client);
	}
}
