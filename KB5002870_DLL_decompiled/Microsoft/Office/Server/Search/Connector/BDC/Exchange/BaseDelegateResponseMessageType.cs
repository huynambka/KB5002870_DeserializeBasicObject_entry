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
[XmlInclude(typeof(AddDelegateResponseMessageType))]
[XmlInclude(typeof(GetDelegateResponseMessageType))]
[XmlInclude(typeof(RemoveDelegateResponseMessageType))]
[XmlInclude(typeof(UpdateDelegateResponseMessageType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public abstract class BaseDelegateResponseMessageType : ResponseMessageType
{
	private DelegateUserResponseMessageType[] responseMessagesField;

	[XmlArrayItem(IsNullable = false)]
	public DelegateUserResponseMessageType[] ResponseMessages
	{
		get
		{
			return responseMessagesField;
		}
		set
		{
			responseMessagesField = value;
		}
	}
}
