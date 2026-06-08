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
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class DelegateUserType
{
	private UserIdType userIdField;

	private DelegatePermissionsType delegatePermissionsField;

	private bool receiveCopiesOfMeetingMessagesField;

	private bool receiveCopiesOfMeetingMessagesFieldSpecified;

	private bool viewPrivateItemsField;

	private bool viewPrivateItemsFieldSpecified;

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
