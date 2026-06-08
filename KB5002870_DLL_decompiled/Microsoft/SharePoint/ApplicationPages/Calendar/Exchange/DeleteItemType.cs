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
public class DeleteItemType : BaseRequestType
{
	private BaseItemIdType[] itemIdsField;

	private DisposalType deleteTypeField;

	private CalendarItemCreateOrDeleteOperationType sendMeetingCancellationsField;

	private bool sendMeetingCancellationsFieldSpecified;

	private AffectedTaskOccurrencesType affectedTaskOccurrencesField;

	private bool affectedTaskOccurrencesFieldSpecified;

	[XmlArray(Order = 0)]
	[XmlArrayItem("ItemId", typeof(ItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	[XmlArrayItem("OccurrenceItemId", typeof(OccurrenceItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	[XmlArrayItem("RecurringMasterItemId", typeof(RecurringMasterItemIdType), Namespace = "http://schemas.microsoft.com/exchange/services/2006/types", IsNullable = false)]
	public BaseItemIdType[] ItemIds
	{
		get
		{
			return itemIdsField;
		}
		set
		{
			itemIdsField = value;
		}
	}

	[XmlAttribute]
	public DisposalType DeleteType
	{
		get
		{
			return deleteTypeField;
		}
		set
		{
			deleteTypeField = value;
		}
	}

	[XmlAttribute]
	public CalendarItemCreateOrDeleteOperationType SendMeetingCancellations
	{
		get
		{
			return sendMeetingCancellationsField;
		}
		set
		{
			sendMeetingCancellationsField = value;
		}
	}

	[XmlIgnore]
	public bool SendMeetingCancellationsSpecified
	{
		get
		{
			return sendMeetingCancellationsFieldSpecified;
		}
		set
		{
			sendMeetingCancellationsFieldSpecified = value;
		}
	}

	[XmlAttribute]
	public AffectedTaskOccurrencesType AffectedTaskOccurrences
	{
		get
		{
			return affectedTaskOccurrencesField;
		}
		set
		{
			affectedTaskOccurrencesField = value;
		}
	}

	[XmlIgnore]
	public bool AffectedTaskOccurrencesSpecified
	{
		get
		{
			return affectedTaskOccurrencesFieldSpecified;
		}
		set
		{
			affectedTaskOccurrencesFieldSpecified = value;
		}
	}
}
