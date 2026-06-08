using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class ServiceError
{
	[DataMember]
	[XmlAttribute]
	public string Code { get; set; }

	[DataMember]
	[XmlAttribute]
	public string Message { get; set; }

	[DataMember]
	[XmlAttribute]
	public string CorrelationId { get; set; }

	[DataMember]
	[XmlAttribute]
	public string Timestamp { get; set; }

	public ServiceError()
	{
	}

	public ServiceError(Exception exception)
	{
		if (exception is AccessServerMessageIdException ex)
		{
			Code = ExceptionHelper.GetMessageIdSubcode(ex.ExceptionMessage.Id).Code.Name;
			Message = ex.Message;
			CorrelationId = ex.ExceptionMessage.RequestCorrelationId.ToString();
			Timestamp = ex.ExceptionMessage.Timestamp.ToString();
			return;
		}
		ULS.SendTraceTag(2888388u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "ServiceError: Cannot create ServiceError from exception: {{{0}}}", exception);
		throw new ApplicationDesignException(AccessServerMessageId.AccessSqlException_GenericError);
	}
}
