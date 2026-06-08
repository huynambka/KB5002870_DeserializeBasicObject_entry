using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using Microsoft.Online.Administration;
using Microsoft.Online.Administration.WebService;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPBECWebServiceBehavior : IEndpointBehavior, IClientMessageInspector
{
	private const string HeaderNamespace = "http://becwebservice.microsoftonline.com/";

	private const string ContractVersionHeaderName = "ContractVersionHeader";

	private const string ContextHeaderName = "BecContext";

	private const string DiagnosticHeaderName = "DiagnosticHeader";

	private const string DiagnosticDataHeaderName = "DiagnosticDataHeader";

	private const string ServerHeaderName = "ServerHeader";

	private const string TrackingHeaderName = "TrackingHeader";

	private static readonly SPBECWebServiceBehavior Singleton = new SPBECWebServiceBehavior();

	private SPBECWebServiceBehavior()
	{
	}

	internal static void Attach(ChannelFactory channelFactory)
	{
		if (channelFactory == null)
		{
			throw new ArgumentNullException("channelFactory");
		}
		channelFactory.Endpoint.Behaviors.Add(Singleton);
	}

	void IEndpointBehavior.ApplyClientBehavior(System.ServiceModel.Description.ServiceEndpoint endpoint, ClientRuntime clientRuntime)
	{
		clientRuntime.MessageInspectors.Add(this);
	}

	void IEndpointBehavior.ApplyDispatchBehavior(System.ServiceModel.Description.ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
	{
	}

	void IEndpointBehavior.AddBindingParameters(System.ServiceModel.Description.ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
	{
	}

	void IEndpointBehavior.Validate(System.ServiceModel.Description.ServiceEndpoint endpoint)
	{
	}

	object IClientMessageInspector.BeforeSendRequest(ref Message request, IClientChannel channel)
	{
		MessageHeader header = CreateContractVersionHeader();
		request.Headers.Add(header);
		MessageHeader header2 = CreateTrackingHeader();
		request.Headers.Add(header2);
		SPBECWebServiceOperationContext sPBECWebServiceOperationContext = null;
		if (channel != null)
		{
			sPBECWebServiceOperationContext = channel.Extensions.Find<SPBECWebServiceOperationContext>();
			if (sPBECWebServiceOperationContext != null)
			{
				MessageHeader header3 = CreateDiagnosticHeader(sPBECWebServiceOperationContext.DiagnosticLoggingEnabled);
				request.Headers.Add(header3);
				if (sPBECWebServiceOperationContext.ContextHeaderValue != null)
				{
					MessageHeader header4 = CreateContextHeader(sPBECWebServiceOperationContext.ContextHeaderValue);
					request.Headers.Add(header4);
				}
			}
		}
		return sPBECWebServiceOperationContext;
	}

	void IClientMessageInspector.AfterReceiveReply(ref Message reply, object correlationState)
	{
		try
		{
			if (correlationState is SPBECWebServiceOperationContext sPBECWebServiceOperationContext)
			{
				int num = reply.Headers.FindHeader("BecContext", "http://becwebservice.microsoftonline.com/");
				if (num >= 0)
				{
					Context header = reply.Headers.GetHeader<Context>(num);
					if (header != null)
					{
						sPBECWebServiceOperationContext.ContextHeaderValue = header;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2131394u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The BEC Web Service context header could not be retrieved.  Exception details: {0}", ex.ToString());
		}
		try
		{
			int num2 = reply.Headers.FindHeader("DiagnosticDataHeader", "http://becwebservice.microsoftonline.com/");
			if (num2 >= 0)
			{
				string header2 = reply.Headers.GetHeader<string>(num2);
				if (header2 != null)
				{
					ProcessDiagnosticDataHeaderValue(header2);
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1888649u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The BEC Web Service diagnostic data header could not be retrieved.  Exception details: {0}", ex2.ToString());
		}
		try
		{
			int num3 = reply.Headers.FindHeader("ServerHeader", "http://becwebservice.microsoftonline.com/");
			if (num3 >= 0)
			{
				string header3 = reply.Headers.GetHeader<string>(num3);
				if (header3 != null)
				{
					ProcessServerHeaderValue(header3);
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1888650u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.High, "The BEC Web Service server header could not be retrieved.  Exception details: {0}", ex3.ToString());
		}
	}

	private static MessageHeader CreateContractVersionHeader()
	{
		ContractVersionHeader contractVersionHeader = new ContractVersionHeader();
		contractVersionHeader.BecVersion = Microsoft.Online.Administration.Version.Version2;
		ContractVersionHeader value = contractVersionHeader;
		return MessageHeader.CreateHeader("ContractVersionHeader", "http://becwebservice.microsoftonline.com/", value);
	}

	private static MessageHeader CreateContextHeader(Context contextHeaderValue)
	{
		if (contextHeaderValue == null)
		{
			throw new ArgumentNullException("contextHeaderValue");
		}
		return MessageHeader.CreateHeader("BecContext", "http://becwebservice.microsoftonline.com/", contextHeaderValue);
	}

	private static MessageHeader CreateTrackingHeader()
	{
		Guid guid = ULS.CorrelationGetVisibleID();
		return MessageHeader.CreateHeader("TrackingHeader", "http://becwebservice.microsoftonline.com/", guid);
	}

	private static MessageHeader CreateDiagnosticHeader(bool diagnosticHeaderValue)
	{
		return MessageHeader.CreateHeader("DiagnosticHeader", "http://becwebservice.microsoftonline.com/", diagnosticHeaderValue);
	}

	private static void ProcessDiagnosticDataHeaderValue(string diagnosticDataHeaderValue)
	{
		if (!string.IsNullOrEmpty(diagnosticDataHeaderValue))
		{
			ULS.SendTraceTag(1888651u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.Verbose, diagnosticDataHeaderValue);
		}
	}

	private static void ProcessServerHeaderValue(string serverHeaderValue)
	{
		if (!string.IsNullOrEmpty(serverHeaderValue))
		{
			ULS.SendTraceTag(1888652u, ULSCat.msoulscat_WSS_BECWebService, ULSTraceLevel.Verbose, "BEC Web Service request processed by server with ID '{0}'.", serverHeaderValue);
		}
	}
}
