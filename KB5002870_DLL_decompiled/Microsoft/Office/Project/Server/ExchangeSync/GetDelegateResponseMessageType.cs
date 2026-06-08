using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Xml", "2.0.50727.4016")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class GetDelegateResponseMessageType : BaseDelegateResponseMessageType
{
	private DeliverMeetingRequestsType deliverMeetingRequestsField;

	private bool deliverMeetingRequestsFieldSpecified;

	public DeliverMeetingRequestsType DeliverMeetingRequests
	{
		get
		{
			return deliverMeetingRequestsField;
		}
		set
		{
			deliverMeetingRequestsField = value;
		}
	}

	[XmlIgnore]
	public bool DeliverMeetingRequestsSpecified
	{
		get
		{
			return deliverMeetingRequestsFieldSpecified;
		}
		set
		{
			deliverMeetingRequestsFieldSpecified = value;
		}
	}
}
