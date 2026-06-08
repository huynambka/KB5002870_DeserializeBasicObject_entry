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
public class UpdateDelegateType : BaseDelegateType
{
	private DelegateUserType[] delegateUsersField;

	private DeliverMeetingRequestsType deliverMeetingRequestsField;

	private bool deliverMeetingRequestsFieldSpecified;

	[XmlArrayItem("DelegateUser", Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public DelegateUserType[] DelegateUsers
	{
		get
		{
			return delegateUsersField;
		}
		set
		{
			delegateUsersField = value;
		}
	}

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
