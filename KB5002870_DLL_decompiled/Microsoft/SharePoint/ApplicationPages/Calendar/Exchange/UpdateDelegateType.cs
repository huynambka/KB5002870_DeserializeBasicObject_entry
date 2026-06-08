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
public class UpdateDelegateType : BaseDelegateType
{
	private DelegateUserType[] delegateUsersField;

	private DeliverMeetingRequestsType deliverMeetingRequestsField;

	private bool deliverMeetingRequestsFieldSpecified;

	[XmlArray(Order = 0)]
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

	[XmlElement(Order = 1)]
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
