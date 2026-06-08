using System;
using System.Runtime.Serialization;
using System.Web.Services.Protocols;

namespace Microsoft.SharePoint.WebPartPages;

[Serializable]
internal sealed class DataViewWebPartException : WebPartPageUserException
{
	private SoapException _soapException;

	public SoapException SoapException => _soapException;

	public DataViewWebPartException(string s, Exception soapException)
		: base(s)
	{
		_soapException = soapException as SoapException;
	}

	public DataViewWebPartException(string exceptionMessage)
		: base(exceptionMessage)
	{
	}

	private DataViewWebPartException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
