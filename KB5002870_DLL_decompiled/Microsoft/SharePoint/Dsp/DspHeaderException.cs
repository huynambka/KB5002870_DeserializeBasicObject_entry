using System;
using System.Runtime.Serialization;
using System.Web.Services.Protocols;
using System.Xml;

namespace Microsoft.SharePoint.Dsp;

[Serializable]
internal sealed class DspHeaderException : SoapHeaderException
{
	internal DspHeaderException(string message, XmlQualifiedName code)
		: base(message, code)
	{
	}

	private DspHeaderException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
