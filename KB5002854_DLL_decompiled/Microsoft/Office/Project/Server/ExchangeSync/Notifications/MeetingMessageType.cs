using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlInclude(typeof(MeetingCancellationMessageType))]
[XmlInclude(typeof(MeetingRequestMessageType))]
[XmlInclude(typeof(MeetingResponseMessageType))]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class MeetingMessageType : MessageType
{
	private ItemIdType associatedCalendarItemIdField;

	private bool isDelegatedField;

	private bool isDelegatedFieldSpecified;

	private bool isOutOfDateField;

	private bool isOutOfDateFieldSpecified;

	private bool hasBeenProcessedField;

	private bool hasBeenProcessedFieldSpecified;

	private ResponseTypeType responseTypeField;

	private bool responseTypeFieldSpecified;

	public ItemIdType AssociatedCalendarItemId
	{
		get
		{
			return associatedCalendarItemIdField;
		}
		set
		{
			associatedCalendarItemIdField = value;
		}
	}

	public bool IsDelegated
	{
		get
		{
			return isDelegatedField;
		}
		set
		{
			isDelegatedField = value;
		}
	}

	[XmlIgnore]
	public bool IsDelegatedSpecified
	{
		get
		{
			return isDelegatedFieldSpecified;
		}
		set
		{
			isDelegatedFieldSpecified = value;
		}
	}

	public bool IsOutOfDate
	{
		get
		{
			return isOutOfDateField;
		}
		set
		{
			isOutOfDateField = value;
		}
	}

	[XmlIgnore]
	public bool IsOutOfDateSpecified
	{
		get
		{
			return isOutOfDateFieldSpecified;
		}
		set
		{
			isOutOfDateFieldSpecified = value;
		}
	}

	public bool HasBeenProcessed
	{
		get
		{
			return hasBeenProcessedField;
		}
		set
		{
			hasBeenProcessedField = value;
		}
	}

	[XmlIgnore]
	public bool HasBeenProcessedSpecified
	{
		get
		{
			return hasBeenProcessedFieldSpecified;
		}
		set
		{
			hasBeenProcessedFieldSpecified = value;
		}
	}

	public ResponseTypeType ResponseType
	{
		get
		{
			return responseTypeField;
		}
		set
		{
			responseTypeField = value;
		}
	}

	[XmlIgnore]
	public bool ResponseTypeSpecified
	{
		get
		{
			return responseTypeFieldSpecified;
		}
		set
		{
			responseTypeFieldSpecified = value;
		}
	}
}
