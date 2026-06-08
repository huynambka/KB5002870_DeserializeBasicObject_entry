using System;
using System.Runtime.Serialization;
using System.Web.Services.Protocols;
using System.Xml;

namespace Microsoft.SharePoint.Dsp;

[Serializable]
internal sealed class DspException : SoapException
{
	internal DspException(string message, XmlQualifiedName code, string actor, XmlNode detail)
		: base(message, code, actor, detail)
	{
	}

	private DspException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
