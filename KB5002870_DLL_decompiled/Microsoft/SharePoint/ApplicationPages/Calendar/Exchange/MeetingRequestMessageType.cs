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
public class MeetingRequestMessageType : MeetingMessageType
{
	private MeetingRequestTypeType meetingRequestTypeField;

	private bool meetingRequestTypeFieldSpecified;

	private LegacyFreeBusyType intendedFreeBusyStatusField;

	private bool intendedFreeBusyStatusFieldSpecified;

	private DateTime startField;

	private bool startFieldSpecified;

	private DateTime endField;

	private bool endFieldSpecified;

	private DateTime originalStartField;

	private bool originalStartFieldSpecified;

	private bool isAllDayEventField;

	private bool isAllDayEventFieldSpecified;

	private LegacyFreeBusyType legacyFreeBusyStatusField;

	private bool legacyFreeBusyStatusFieldSpecified;

	private string locationField;

	private string whenField;

	private bool isMeetingField;

	private bool isMeetingFieldSpecified;

	private bool isCancelledField;

	private bool isCancelledFieldSpecified;

	private bool isRecurringField;

	private bool isRecurringFieldSpecified;

	private bool meetingRequestWasSentField;

	private bool meetingRequestWasSentFieldSpecified;

	private CalendarItemTypeType calendarItemTypeField;

	private bool calendarItemTypeFieldSpecified;

	private ResponseTypeType myResponseTypeField;

	private bool myResponseTypeFieldSpecified;

	private SingleRecipientType organizerField;

	private AttendeeType[] requiredAttendeesField;

	private AttendeeType[] optionalAttendeesField;

	private AttendeeType[] resourcesField;

	private int conflictingMeetingCountField;

	private bool conflictingMeetingCountFieldSpecified;

	private int adjacentMeetingCountField;

	private bool adjacentMeetingCountFieldSpecified;

	private NonEmptyArrayOfAllItemsType conflictingMeetingsField;

	private NonEmptyArrayOfAllItemsType adjacentMeetingsField;

	private string durationField;

	private string timeZoneField;

	private DateTime appointmentReplyTimeField;

	private bool appointmentReplyTimeFieldSpecified;

	private int appointmentSequenceNumberField;

	private bool appointmentSequenceNumberFieldSpecified;

	private int appointmentStateField;

	private bool appointmentStateFieldSpecified;

	private RecurrenceType recurrenceField;

	private OccurrenceInfoType firstOccurrenceField;

	private OccurrenceInfoType lastOccurrenceField;

	private OccurrenceInfoType[] modifiedOccurrencesField;

	private DeletedOccurrenceInfoType[] deletedOccurrencesField;

	private TimeZoneType meetingTimeZoneField;

	private int conferenceTypeField;

	private bool conferenceTypeFieldSpecified;

	private bool allowNewTimeProposalField;

	private bool allowNewTimeProposalFieldSpecified;

	private bool isOnlineMeetingField;

	private bool isOnlineMeetingFieldSpecified;

	private string meetingWorkspaceUrlField;

	private string netShowUrlField;

	[XmlElement(Order = 0)]
	public MeetingRequestTypeType MeetingRequestType
	{
		get
		{
			return meetingRequestTypeField;
		}
		set
		{
			meetingRequestTypeField = value;
		}
	}

	[XmlIgnore]
	public bool MeetingRequestTypeSpecified
	{
		get
		{
			return meetingRequestTypeFieldSpecified;
		}
		set
		{
			meetingRequestTypeFieldSpecified = value;
		}
	}

	[XmlElement(Order = 1)]
	public LegacyFreeBusyType IntendedFreeBusyStatus
	{
		get
		{
			return intendedFreeBusyStatusField;
		}
		set
		{
			intendedFreeBusyStatusField = value;
		}
	}

	[XmlIgnore]
	public bool IntendedFreeBusyStatusSpecified
	{
		get
		{
			return intendedFreeBusyStatusFieldSpecified;
		}
		set
		{
			intendedFreeBusyStatusFieldSpecified = value;
		}
	}

	[XmlElement(Order = 2)]
	public DateTime Start
	{
		get
		{
			return startField;
		}
		set
		{
			startField = value;
		}
	}

	[XmlIgnore]
	public bool StartSpecified
	{
		get
		{
			return startFieldSpecified;
		}
		set
		{
			startFieldSpecified = value;
		}
	}

	[XmlElement(Order = 3)]
	public DateTime End
	{
		get
		{
			return endField;
		}
		set
		{
			endField = value;
		}
	}

	[XmlIgnore]
	public bool EndSpecified
	{
		get
		{
			return endFieldSpecified;
		}
		set
		{
			endFieldSpecified = value;
		}
	}

	[XmlElement(Order = 4)]
	public DateTime OriginalStart
	{
		get
		{
			return originalStartField;
		}
		set
		{
			originalStartField = value;
		}
	}

	[XmlIgnore]
	public bool OriginalStartSpecified
	{
		get
		{
			return originalStartFieldSpecified;
		}
		set
		{
			originalStartFieldSpecified = value;
		}
	}

	[XmlElement(Order = 5)]
	public bool IsAllDayEvent
	{
		get
		{
			return isAllDayEventField;
		}
		set
		{
			isAllDayEventField = value;
		}
	}

	[XmlIgnore]
	public bool IsAllDayEventSpecified
	{
		get
		{
			return isAllDayEventFieldSpecified;
		}
		set
		{
			isAllDayEventFieldSpecified = value;
		}
	}

	[XmlElement(Order = 6)]
	public LegacyFreeBusyType LegacyFreeBusyStatus
	{
		get
		{
			return legacyFreeBusyStatusField;
		}
		set
		{
			legacyFreeBusyStatusField = value;
		}
	}

	[XmlIgnore]
	public bool LegacyFreeBusyStatusSpecified
	{
		get
		{
			return legacyFreeBusyStatusFieldSpecified;
		}
		set
		{
			legacyFreeBusyStatusFieldSpecified = value;
		}
	}

	[XmlElement(Order = 7)]
	public string Location
	{
		get
		{
			return locationField;
		}
		set
		{
			locationField = value;
		}
	}

	[XmlElement(Order = 8)]
	public string When
	{
		get
		{
			return whenField;
		}
		set
		{
			whenField = value;
		}
	}

	[XmlElement(Order = 9)]
	public bool IsMeeting
	{
		get
		{
			return isMeetingField;
		}
		set
		{
			isMeetingField = value;
		}
	}

	[XmlIgnore]
	public bool IsMeetingSpecified
	{
		get
		{
			return isMeetingFieldSpecified;
		}
		set
		{
			isMeetingFieldSpecified = value;
		}
	}

	[XmlElement(Order = 10)]
	public bool IsCancelled
	{
		get
		{
			return isCancelledField;
		}
		set
		{
			isCancelledField = value;
		}
	}

	[XmlIgnore]
	public bool IsCancelledSpecified
	{
		get
		{
			return isCancelledFieldSpecified;
		}
		set
		{
			isCancelledFieldSpecified = value;
		}
	}

	[XmlElement(Order = 11)]
	public bool IsRecurring
	{
		get
		{
			return isRecurringField;
		}
		set
		{
			isRecurringField = value;
		}
	}

	[XmlIgnore]
	public bool IsRecurringSpecified
	{
		get
		{
			return isRecurringFieldSpecified;
		}
		set
		{
			isRecurringFieldSpecified = value;
		}
	}

	[XmlElement(Order = 12)]
	public bool MeetingRequestWasSent
	{
		get
		{
			return meetingRequestWasSentField;
		}
		set
		{
			meetingRequestWasSentField = value;
		}
	}

	[XmlIgnore]
	public bool MeetingRequestWasSentSpecified
	{
		get
		{
			return meetingRequestWasSentFieldSpecified;
		}
		set
		{
			meetingRequestWasSentFieldSpecified = value;
		}
	}

	[XmlElement(Order = 13)]
	public CalendarItemTypeType CalendarItemType
	{
		get
		{
			return calendarItemTypeField;
		}
		set
		{
			calendarItemTypeField = value;
		}
	}

	[XmlIgnore]
	public bool CalendarItemTypeSpecified
	{
		get
		{
			return calendarItemTypeFieldSpecified;
		}
		set
		{
			calendarItemTypeFieldSpecified = value;
		}
	}

	[XmlElement(Order = 14)]
	public ResponseTypeType MyResponseType
	{
		get
		{
			return myResponseTypeField;
		}
		set
		{
			myResponseTypeField = value;
		}
	}

	[XmlIgnore]
	public bool MyResponseTypeSpecified
	{
		get
		{
			return myResponseTypeFieldSpecified;
		}
		set
		{
			myResponseTypeFieldSpecified = value;
		}
	}

	[XmlElement(Order = 15)]
	public SingleRecipientType Organizer
	{
		get
		{
			return organizerField;
		}
		set
		{
			organizerField = value;
		}
	}

	[XmlArray(Order = 16)]
	[XmlArrayItem("Attendee", IsNullable = false)]
	public AttendeeType[] RequiredAttendees
	{
		get
		{
			return requiredAttendeesField;
		}
		set
		{
			requiredAttendeesField = value;
		}
	}

	[XmlArray(Order = 17)]
	[XmlArrayItem("Attendee", IsNullable = false)]
	public AttendeeType[] OptionalAttendees
	{
		get
		{
			return optionalAttendeesField;
		}
		set
		{
			optionalAttendeesField = value;
		}
	}

	[XmlArray(Order = 18)]
	[XmlArrayItem("Attendee", IsNullable = false)]
	public AttendeeType[] Resources
	{
		get
		{
			return resourcesField;
		}
		set
		{
			resourcesField = value;
		}
	}

	[XmlElement(Order = 19)]
	public int ConflictingMeetingCount
	{
		get
		{
			return conflictingMeetingCountField;
		}
		set
		{
			conflictingMeetingCountField = value;
		}
	}

	[XmlIgnore]
	public bool ConflictingMeetingCountSpecified
	{
		get
		{
			return conflictingMeetingCountFieldSpecified;
		}
		set
		{
			conflictingMeetingCountFieldSpecified = value;
		}
	}

	[XmlElement(Order = 20)]
	public int AdjacentMeetingCount
	{
		get
		{
			return adjacentMeetingCountField;
		}
		set
		{
			adjacentMeetingCountField = value;
		}
	}

	[XmlIgnore]
	public bool AdjacentMeetingCountSpecified
	{
		get
		{
			return adjacentMeetingCountFieldSpecified;
		}
		set
		{
			adjacentMeetingCountFieldSpecified = value;
		}
	}

	[XmlElement(Order = 21)]
	public NonEmptyArrayOfAllItemsType ConflictingMeetings
	{
		get
		{
			return conflictingMeetingsField;
		}
		set
		{
			conflictingMeetingsField = value;
		}
	}

	[XmlElement(Order = 22)]
	public NonEmptyArrayOfAllItemsType AdjacentMeetings
	{
		get
		{
			return adjacentMeetingsField;
		}
		set
		{
			adjacentMeetingsField = value;
		}
	}

	[XmlElement(Order = 23)]
	public string Duration
	{
		get
		{
			return durationField;
		}
		set
		{
			durationField = value;
		}
	}

	[XmlElement(Order = 24)]
	public string TimeZone
	{
		get
		{
			return timeZoneField;
		}
		set
		{
			timeZoneField = value;
		}
	}

	[XmlElement(Order = 25)]
	public DateTime AppointmentReplyTime
	{
		get
		{
			return appointmentReplyTimeField;
		}
		set
		{
			appointmentReplyTimeField = value;
		}
	}

	[XmlIgnore]
	public bool AppointmentReplyTimeSpecified
	{
		get
		{
			return appointmentReplyTimeFieldSpecified;
		}
		set
		{
			appointmentReplyTimeFieldSpecified = value;
		}
	}

	[XmlElement(Order = 26)]
	public int AppointmentSequenceNumber
	{
		get
		{
			return appointmentSequenceNumberField;
		}
		set
		{
			appointmentSequenceNumberField = value;
		}
	}

	[XmlIgnore]
	public bool AppointmentSequenceNumberSpecified
	{
		get
		{
			return appointmentSequenceNumberFieldSpecified;
		}
		set
		{
			appointmentSequenceNumberFieldSpecified = value;
		}
	}

	[XmlElement(Order = 27)]
	public int AppointmentState
	{
		get
		{
			return appointmentStateField;
		}
		set
		{
			appointmentStateField = value;
		}
	}

	[XmlIgnore]
	public bool AppointmentStateSpecified
	{
		get
		{
			return appointmentStateFieldSpecified;
		}
		set
		{
			appointmentStateFieldSpecified = value;
		}
	}

	[XmlElement(Order = 28)]
	public RecurrenceType Recurrence
	{
		get
		{
			return recurrenceField;
		}
		set
		{
			recurrenceField = value;
		}
	}

	[XmlElement(Order = 29)]
	public OccurrenceInfoType FirstOccurrence
	{
		get
		{
			return firstOccurrenceField;
		}
		set
		{
			firstOccurrenceField = value;
		}
	}

	[XmlElement(Order = 30)]
	public OccurrenceInfoType LastOccurrence
	{
		get
		{
			return lastOccurrenceField;
		}
		set
		{
			lastOccurrenceField = value;
		}
	}

	[XmlArray(Order = 31)]
	[XmlArrayItem("Occurrence", IsNullable = false)]
	public OccurrenceInfoType[] ModifiedOccurrences
	{
		get
		{
			return modifiedOccurrencesField;
		}
		set
		{
			modifiedOccurrencesField = value;
		}
	}

	[XmlArray(Order = 32)]
	[XmlArrayItem("DeletedOccurrence", IsNullable = false)]
	public DeletedOccurrenceInfoType[] DeletedOccurrences
	{
		get
		{
			return deletedOccurrencesField;
		}
		set
		{
			deletedOccurrencesField = value;
		}
	}

	[XmlElement(Order = 33)]
	public TimeZoneType MeetingTimeZone
	{
		get
		{
			return meetingTimeZoneField;
		}
		set
		{
			meetingTimeZoneField = value;
		}
	}

	[XmlElement(Order = 34)]
	public int ConferenceType
	{
		get
		{
			return conferenceTypeField;
		}
		set
		{
			conferenceTypeField = value;
		}
	}

	[XmlIgnore]
	public bool ConferenceTypeSpecified
	{
		get
		{
			return conferenceTypeFieldSpecified;
		}
		set
		{
			conferenceTypeFieldSpecified = value;
		}
	}

	[XmlElement(Order = 35)]
	public bool AllowNewTimeProposal
	{
		get
		{
			return allowNewTimeProposalField;
		}
		set
		{
			allowNewTimeProposalField = value;
		}
	}

	[XmlIgnore]
	public bool AllowNewTimeProposalSpecified
	{
		get
		{
			return allowNewTimeProposalFieldSpecified;
		}
		set
		{
			allowNewTimeProposalFieldSpecified = value;
		}
	}

	[XmlElement(Order = 36)]
	public bool IsOnlineMeeting
	{
		get
		{
			return isOnlineMeetingField;
		}
		set
		{
			isOnlineMeetingField = value;
		}
	}

	[XmlIgnore]
	public bool IsOnlineMeetingSpecified
	{
		get
		{
			return isOnlineMeetingFieldSpecified;
		}
		set
		{
			isOnlineMeetingFieldSpecified = value;
		}
	}

	[XmlElement(Order = 37)]
	public string MeetingWorkspaceUrl
	{
		get
		{
			return meetingWorkspaceUrlField;
		}
		set
		{
			meetingWorkspaceUrlField = value;
		}
	}

	[XmlElement(Order = 38)]
	public string NetShowUrl
	{
		get
		{
			return netShowUrlField;
		}
		set
		{
			netShowUrlField = value;
		}
	}
}
