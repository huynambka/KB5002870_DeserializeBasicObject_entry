using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using Microsoft.Online.Administration;
using Microsoft.Online.Administration.WebService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003B9 RID: 953
	internal sealed class SPBECWebServiceBehavior : IEndpointBehavior, IClientMessageInspector
	{
		// Token: 0x06002D7D RID: 11645 RVA: 0x001F4084 File Offset: 0x001F2284
		private SPBECWebServiceBehavior()
		{
		}

		// Token: 0x06002D7E RID: 11646 RVA: 0x001F408C File Offset: 0x001F228C
		internal static void Attach(ChannelFactory channelFactory)
		{
			if (channelFactory == null)
			{
				throw new ArgumentNullException("channelFactory");
			}
			channelFactory.Endpoint.Behaviors.Add(SPBECWebServiceBehavior.Singleton);
		}

		// Token: 0x06002D7F RID: 11647 RVA: 0x001F40B1 File Offset: 0x001F22B1
		void IEndpointBehavior.ApplyClientBehavior(global::System.ServiceModel.Description.ServiceEndpoint endpoint, ClientRuntime clientRuntime)
		{
			clientRuntime.MessageInspectors.Add(this);
		}

		// Token: 0x06002D80 RID: 11648 RVA: 0x001F40BF File Offset: 0x001F22BF
		void IEndpointBehavior.ApplyDispatchBehavior(global::System.ServiceModel.Description.ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
		{
		}

		// Token: 0x06002D81 RID: 11649 RVA: 0x001F40C1 File Offset: 0x001F22C1
		void IEndpointBehavior.AddBindingParameters(global::System.ServiceModel.Description.ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
		{
		}

		// Token: 0x06002D82 RID: 11650 RVA: 0x001F40C3 File Offset: 0x001F22C3
		void IEndpointBehavior.Validate(global::System.ServiceModel.Description.ServiceEndpoint endpoint)
		{
		}

		// Token: 0x06002D83 RID: 11651 RVA: 0x001F40C8 File Offset: 0x001F22C8
		object IClientMessageInspector.BeforeSendRequest(ref Message request, IClientChannel channel)
		{
			MessageHeader messageHeader = SPBECWebServiceBehavior.CreateContractVersionHeader();
			request.Headers.Add(messageHeader);
			MessageHeader messageHeader2 = SPBECWebServiceBehavior.CreateTrackingHeader();
			request.Headers.Add(messageHeader2);
			SPBECWebServiceOperationContext spbecwebServiceOperationContext = null;
			if (channel != null)
			{
				spbecwebServiceOperationContext = channel.Extensions.Find<SPBECWebServiceOperationContext>();
				if (spbecwebServiceOperationContext != null)
				{
					MessageHeader messageHeader3 = SPBECWebServiceBehavior.CreateDiagnosticHeader(spbecwebServiceOperationContext.DiagnosticLoggingEnabled);
					request.Headers.Add(messageHeader3);
					if (spbecwebServiceOperationContext.ContextHeaderValue != null)
					{
						MessageHeader messageHeader4 = SPBECWebServiceBehavior.CreateContextHeader(spbecwebServiceOperationContext.ContextHeaderValue);
						request.Headers.Add(messageHeader4);
					}
				}
			}
			return spbecwebServiceOperationContext;
		}

		// Token: 0x06002D84 RID: 11652 RVA: 0x001F4150 File Offset: 0x001F2350
		void IClientMessageInspector.AfterReceiveReply(ref Message reply, object correlationState)
		{
			try
			{
				SPBECWebServiceOperationContext spbecwebServiceOperationContext = correlationState as SPBECWebServiceOperationContext;
				if (spbecwebServiceOperationContext != null)
				{
					int num = reply.Headers.FindHeader("BecContext", "http://becwebservice.microsoftonline.com/");
					if (num >= 0)
					{
						Context header = reply.Headers.GetHeader<Context>(num);
						if (header != null)
						{
							spbecwebServiceOperationContext.ContextHeaderValue = header;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2131394U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The BEC Web Service context header could not be retrieved.  Exception details: {0}", new object[] { ex.ToString() });
			}
			try
			{
				int num2 = reply.Headers.FindHeader("DiagnosticDataHeader", "http://becwebservice.microsoftonline.com/");
				if (num2 >= 0)
				{
					string header2 = reply.Headers.GetHeader<string>(num2);
					if (header2 != null)
					{
						SPBECWebServiceBehavior.ProcessDiagnosticDataHeaderValue(header2);
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1888649U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The BEC Web Service diagnostic data header could not be retrieved.  Exception details: {0}", new object[] { ex2.ToString() });
			}
			try
			{
				int num3 = reply.Headers.FindHeader("ServerHeader", "http://becwebservice.microsoftonline.com/");
				if (num3 >= 0)
				{
					string header3 = reply.Headers.GetHeader<string>(num3);
					if (header3 != null)
					{
						SPBECWebServiceBehavior.ProcessServerHeaderValue(header3);
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1888650U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The BEC Web Service server header could not be retrieved.  Exception details: {0}", new object[] { ex3.ToString() });
			}
		}

		// Token: 0x06002D85 RID: 11653 RVA: 0x001F42C4 File Offset: 0x001F24C4
		private static MessageHeader CreateContractVersionHeader()
		{
			ContractVersionHeader contractVersionHeader = new ContractVersionHeader
			{
				BecVersion = Microsoft.Online.Administration.Version.Version2
			};
			return MessageHeader.CreateHeader("ContractVersionHeader", "http://becwebservice.microsoftonline.com/", contractVersionHeader);
		}

		// Token: 0x06002D86 RID: 11654 RVA: 0x001F42F4 File Offset: 0x001F24F4
		private static MessageHeader CreateContextHeader(Context contextHeaderValue)
		{
			if (contextHeaderValue == null)
			{
				throw new ArgumentNullException("contextHeaderValue");
			}
			return MessageHeader.CreateHeader("BecContext", "http://becwebservice.microsoftonline.com/", contextHeaderValue);
		}

		// Token: 0x06002D87 RID: 11655 RVA: 0x001F4324 File Offset: 0x001F2524
		private static MessageHeader CreateTrackingHeader()
		{
			Guid guid = ULS.CorrelationGetVisibleID();
			return MessageHeader.CreateHeader("TrackingHeader", "http://becwebservice.microsoftonline.com/", guid);
		}

		// Token: 0x06002D88 RID: 11656 RVA: 0x001F4350 File Offset: 0x001F2550
		private static MessageHeader CreateDiagnosticHeader(bool diagnosticHeaderValue)
		{
			return MessageHeader.CreateHeader("DiagnosticHeader", "http://becwebservice.microsoftonline.com/", diagnosticHeaderValue);
		}

		// Token: 0x06002D89 RID: 11657 RVA: 0x001F4374 File Offset: 0x001F2574
		private static void ProcessDiagnosticDataHeaderValue(string diagnosticDataHeaderValue)
		{
			if (!string.IsNullOrEmpty(diagnosticDataHeaderValue))
			{
				ULS.SendTraceTag(1888651U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.Verbose, diagnosticDataHeaderValue);
			}
		}

		// Token: 0x06002D8A RID: 11658 RVA: 0x001F4390 File Offset: 0x001F2590
		private static void ProcessServerHeaderValue(string serverHeaderValue)
		{
			if (!string.IsNullOrEmpty(serverHeaderValue))
			{
				ULS.SendTraceTag(1888652U, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.Verbose, "BEC Web Service request processed by server with ID '{0}'.", new object[] { serverHeaderValue });
			}
		}

		// Token: 0x040020D6 RID: 8406
		private const string HeaderNamespace = "http://becwebservice.microsoftonline.com/";

		// Token: 0x040020D7 RID: 8407
		private const string ContractVersionHeaderName = "ContractVersionHeader";

		// Token: 0x040020D8 RID: 8408
		private const string ContextHeaderName = "BecContext";

		// Token: 0x040020D9 RID: 8409
		private const string DiagnosticHeaderName = "DiagnosticHeader";

		// Token: 0x040020DA RID: 8410
		private const string DiagnosticDataHeaderName = "DiagnosticDataHeader";

		// Token: 0x040020DB RID: 8411
		private const string ServerHeaderName = "ServerHeader";

		// Token: 0x040020DC RID: 8412
		private const string TrackingHeaderName = "TrackingHeader";

		// Token: 0x040020DD RID: 8413
		private static readonly SPBECWebServiceBehavior Singleton = new SPBECWebServiceBehavior();
	}
}
