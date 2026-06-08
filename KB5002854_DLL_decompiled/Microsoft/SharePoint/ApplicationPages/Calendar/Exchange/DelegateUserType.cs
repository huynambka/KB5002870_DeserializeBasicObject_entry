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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class DelegateUserType
{
	private UserIdType userIdField;

	private DelegatePermissionsType delegatePermissionsField;

	private bool receiveCopiesOfMeetingMessagesField;

	private bool receiveCopiesOfMeetingMessagesFieldSpecified;

	private bool viewPrivateItemsField;

	private bool viewPrivateItemsFieldSpecified;

	[XmlElement(Order = 0)]
	public UserIdType UserId
	{
		get
		{
			return userIdField;
		}
		set
		{
			userIdField = value;
		}
	}

	[XmlElement(Order = 1)]
	public DelegatePermissionsType DelegatePermissions
	{
		get
		{
			return delegatePermissionsField;
		}
		set
		{
			delegatePermissionsField = value;
		}
	}

	[XmlElement(Order = 2)]
	public bool ReceiveCopiesOfMeetingMessages
	{
		get
		{
			return receiveCopiesOfMeetingMessagesField;
		}
		set
		{
			receiveCopiesOfMeetingMessagesField = value;
		}
	}

	[XmlIgnore]
	public bool ReceiveCopiesOfMeetingMessagesSpecified
	{
		get
		{
			return receiveCopiesOfMeetingMessagesFieldSpecified;
		}
		set
		{
			receiveCopiesOfMeetingMessagesFieldSpecified = value;
		}
	}

	[XmlElement(Order = 3)]
	public bool ViewPrivateItems
	{
		get
		{
			return viewPrivateItemsField;
		}
		set
		{
			viewPrivateItemsField = value;
		}
	}

	[XmlIgnore]
	public bool ViewPrivateItemsSpecified
	{
		get
		{
			return viewPrivateItemsFieldSpecified;
		}
		set
		{
			viewPrivateItemsFieldSpecified = value;
		}
	}
}
