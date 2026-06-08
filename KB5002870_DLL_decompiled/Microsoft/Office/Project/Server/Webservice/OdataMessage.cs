using System.Collections.Generic;
using System.IO;
using System.ServiceModel;

namespace Microsoft.Office.Project.Server.Webservice;

[MessageContract]
internal class OdataMessage
{
	[MessageHeader]
	public string RequestMethod { get; set; }

	[MessageHeader]
	public Dictionary<string, string> Headers { get; private set; }

	[MessageHeader(Name = "ContextInfoHeader", Namespace = "http://Microsoft.Office.Project.Server")]
	public string ContextInfoHeader { get; set; }

	[MessageHeader]
	public string ServiceUrl { get; set; }

	[MessageHeader]
	public string RequestUrl { get; set; }

	[MessageHeader]
	public string Version { get; set; }

	[MessageHeader]
	public string RequestLanguage { get; set; }

	[MessageBodyMember]
	public Stream Body { get; set; }

	public void AddHeader(string headerName, string headerValue)
	{
		Headers.Add(headerName.ToLowerInvariant(), headerValue);
	}

	public OdataMessage()
	{
		Headers = new Dictionary<string, string>();
	}
}
