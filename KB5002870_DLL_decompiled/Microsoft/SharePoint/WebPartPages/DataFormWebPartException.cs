using System;
using System.Runtime.Serialization;
using System.Web.Services.Protocols;

namespace Microsoft.SharePoint.WebPartPages;

[Serializable]
internal class DataFormWebPartException : WebPartPageUserException
{
	private SoapException _soapException;

	public override string Message => base.Message;

	public SoapException SoapException => _soapException;

	public DataFormWebPartException(string s, Exception soapException)
		: base(s)
	{
		_soapException = soapException as SoapException;
	}

	protected DataFormWebPartException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public DataFormWebPartException(string exceptionMessage)
		: base(exceptionMessage)
	{
	}
}
