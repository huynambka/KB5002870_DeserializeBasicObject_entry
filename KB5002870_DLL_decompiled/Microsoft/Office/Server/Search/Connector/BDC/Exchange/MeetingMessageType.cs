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

	private string uIDField;

	private DateTime recurrenceIdField;

	private bool recurrenceIdFieldSpecified;

	private DateTime dateTimeStampField;

	private bool dateTimeStampFieldSpecified;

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

	public string UID
	{
		get
		{
			return uIDField;
		}
		set
		{
			uIDField = value;
		}
	}

	public DateTime RecurrenceId
	{
		get
		{
			return recurrenceIdField;
		}
		set
		{
			recurrenceIdField = value;
		}
	}

	[XmlIgnore]
	public bool RecurrenceIdSpecified
	{
		get
		{
			return recurrenceIdFieldSpecified;
		}
		set
		{
			recurrenceIdFieldSpecified = value;
		}
	}

	public DateTime DateTimeStamp
	{
		get
		{
			return dateTimeStampField;
		}
		set
		{
			dateTimeStampField = value;
		}
	}

	[XmlIgnore]
	public bool DateTimeStampSpecified
	{
		get
		{
			return dateTimeStampFieldSpecified;
		}
		set
		{
			dateTimeStampFieldSpecified = value;
		}
	}
}
