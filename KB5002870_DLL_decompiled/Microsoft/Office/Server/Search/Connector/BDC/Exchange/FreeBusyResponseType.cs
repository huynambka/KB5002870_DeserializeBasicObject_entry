using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class FreeBusyResponseType
{
	private ResponseMessageType responseMessageField;

	private FreeBusyView freeBusyViewField;

	public ResponseMessageType ResponseMessage
	{
		get
		{
			return responseMessageField;
		}
		set
		{
			responseMessageField = value;
		}
	}

	public FreeBusyView FreeBusyView
	{
		get
		{
			return freeBusyViewField;
		}
		set
		{
			freeBusyViewField = value;
		}
	}
}
