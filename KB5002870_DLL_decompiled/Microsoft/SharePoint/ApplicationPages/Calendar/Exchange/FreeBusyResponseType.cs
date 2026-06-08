using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class FreeBusyResponseType
{
	private ResponseMessageType responseMessageField;

	private FreeBusyView freeBusyViewField;

	[XmlElement(Order = 0)]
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

	[XmlElement(Order = 1)]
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
