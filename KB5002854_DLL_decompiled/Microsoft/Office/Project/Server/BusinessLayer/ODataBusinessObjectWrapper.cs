using System;
using System.Data.Services;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.OData;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Odata;
using Microsoft.Office.Project.Server.Webservice;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ODataBusinessObjectWrapper : BusinessObject
{
	public ODataBusinessObjectWrapper(IPlatformContext context)
		: base(context)
	{
	}

	internal Message ProcessOdataRequest(OdataMessage incomingMessage)
	{
		ValidateIncomingMessage(incomingMessage, _context);
		IODataContext instance = ODataContext.GetInstance(_context, incomingMessage.Version, incomingMessage.RequestLanguage);
		OdataCustomHost instance2 = OdataCustomHost.GetInstance(new Uri(incomingMessage.ServiceUrl), new Uri(incomingMessage.RequestUrl), incomingMessage.Headers, incomingMessage.RequestMethod, instance);
		OdataService serviceInstanceForRequestedLanguage = ODataServiceFactory.GetServiceInstanceForRequestedLanguage(instance);
		return ProcessRequestWithCustomHost(serviceInstanceForRequestedLanguage, instance2, incomingMessage);
	}

	private void ValidateIncomingMessage(OdataMessage incomingMessage, IPlatformContext context)
	{
		if (incomingMessage == null)
		{
			context.Error.SendTraceTag(82564u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "OData incoming message was null!");
			throw new ArgumentNullException("incomingMessage");
		}
		if (incomingMessage.Body == null)
		{
			context.Error.SendTraceTag(82565u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "OData incoming message body was null!");
			throw new ArgumentException("The message Body cannot be NULL, it must be a valid Stream, even if empty");
		}
		if (string.IsNullOrWhiteSpace(incomingMessage.RequestUrl))
		{
			context.Error.SendTraceTag(82566u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "OData incoming message did not have the original request Url!");
			throw new ArgumentException("The original request Url cannot be NULL or an empty string");
		}
		if (string.IsNullOrWhiteSpace(incomingMessage.ServiceUrl))
		{
			context.Error.SendTraceTag(82567u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "OData incoming message did not have the service Url!");
			throw new ArgumentException("The service Url cannot be NULL or an empty string");
		}
		if (string.IsNullOrWhiteSpace(incomingMessage.RequestMethod))
		{
			context.Error.SendTraceTag(82568u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Unexpected, "OData incoming message did not have the HTTP request method!");
			throw new ArgumentException("The HTTP request method cannot be NULL or an empty string");
		}
	}

	private Message ProcessRequestWithCustomHost(OdataService service, OdataCustomHost customHost, OdataMessage message)
	{
		_context.Error.SendTraceTag(82569u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Attaching the custom host to the ODATA service");
		((DataService<object>)service).AttachHost((IDataServiceHost)(object)customHost);
		_context.Error.SendTraceTag(82570u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Succesfully attached the custom host to the ODATA service");
		Message message2 = ((DataService<object>)service).ProcessRequestForMessage(message.Body);
		Message message3 = CreateResponseMessage(OperationContext.Current, message2);
		_context.Error.SendTraceTag(82571u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Adding response headers");
		try
		{
			message3.Headers.Add(MessageHeader.CreateHeader("ResponseCacheControl", "http://tempuri.org/IOData/Headers", customHost.ResponseCacheControl));
			message3.Headers.Add(MessageHeader.CreateHeader("ResponseContentType", "http://tempuri.org/IOData/Headers", customHost.ResponseContentType));
			message3.Headers.Add(MessageHeader.CreateHeader("ResponseETag", "http://tempuri.org/IOData/Headers", customHost.ResponseETag));
			message3.Headers.Add(MessageHeader.CreateHeader("ResponseLocation", "http://tempuri.org/IOData/Headers", customHost.ResponseLocation));
			message3.Headers.Add(MessageHeader.CreateHeader("ResponseStatusCode", "http://tempuri.org/IOData/Headers", customHost.ResponseStatusCode));
			_context.Error.SendTraceTag(82572u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Succesfully added response headers");
			return message3;
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(82573u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Exception encountered when trying to add response headers: {0}", ex);
			throw;
		}
	}

	private Message CreateResponseMessage(OperationContext currentOperationContext, Message message)
	{
		_context.Error.SendTraceTag(278945u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Creating the response Message object");
		ODataDelegateBodyWriter instace = ODataDelegateBodyWriter.GetInstace(message, currentOperationContext, _context, null);
		Message result = Message.CreateMessage(MessageVersion.Soap12WSAddressing10, "http://tempuri.org/IOData/ProcessOdataMessageResponse", instace);
		_context.Error.SendTraceTag(278946u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Succesfully created response Message object");
		return result;
	}
}
