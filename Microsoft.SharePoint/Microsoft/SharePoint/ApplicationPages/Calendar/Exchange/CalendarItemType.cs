using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DC8 RID: 3528
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class CalendarItemType : ItemType
	{
		// Token: 0x17002D93 RID: 11667
		// (get) Token: 0x0600979B RID: 38811 RVA: 0x00408E29 File Offset: 0x00407029
		// (set) Token: 0x0600979C RID: 38812 RVA: 0x00408E31 File Offset: 0x00407031
		[XmlElement(Order = 0)]
		public string UID
		{
			get
			{
				return this.uIDField;
			}
			set
			{
				this.uIDField = value;
			}
		}

		// Token: 0x17002D94 RID: 11668
		// (get) Token: 0x0600979D RID: 38813 RVA: 0x00408E3A File Offset: 0x0040703A
		// (set) Token: 0x0600979E RID: 38814 RVA: 0x00408E42 File Offset: 0x00407042
		[XmlElement(Order = 1)]
		public DateTime RecurrenceId
		{
			get
			{
				return this.recurrenceIdField;
			}
			set
			{
				this.recurrenceIdField = value;
			}
		}

		// Token: 0x17002D95 RID: 11669
		// (get) Token: 0x0600979F RID: 38815 RVA: 0x00408E4B File Offset: 0x0040704B
		// (set) Token: 0x060097A0 RID: 38816 RVA: 0x00408E53 File Offset: 0x00407053
		[XmlIgnore]
		public bool RecurrenceIdSpecified
		{
			get
			{
				return this.recurrenceIdFieldSpecified;
			}
			set
			{
				this.recurrenceIdFieldSpecified = value;
			}
		}

		// Token: 0x17002D96 RID: 11670
		// (get) Token: 0x060097A1 RID: 38817 RVA: 0x00408E5C File Offset: 0x0040705C
		// (set) Token: 0x060097A2 RID: 38818 RVA: 0x00408E64 File Offset: 0x00407064
		[XmlElement(Order = 2)]
		public DateTime DateTimeStamp
		{
			get
			{
				return this.dateTimeStampField;
			}
			set
			{
				this.dateTimeStampField = value;
			}
		}

		// Token: 0x17002D97 RID: 11671
		// (get) Token: 0x060097A3 RID: 38819 RVA: 0x00408E6D File Offset: 0x0040706D
		// (set) Token: 0x060097A4 RID: 38820 RVA: 0x00408E75 File Offset: 0x00407075
		[XmlIgnore]
		public bool DateTimeStampSpecified
		{
			get
			{
				return this.dateTimeStampFieldSpecified;
			}
			set
			{
				this.dateTimeStampFieldSpecified = value;
			}
		}

		// Token: 0x17002D98 RID: 11672
		// (get) Token: 0x060097A5 RID: 38821 RVA: 0x00408E7E File Offset: 0x0040707E
		// (set) Token: 0x060097A6 RID: 38822 RVA: 0x00408E86 File Offset: 0x00407086
		[XmlElement(Order = 3)]
		public DateTime Start
		{
			get
			{
				return this.startField;
			}
			set
			{
				this.startField = value;
			}
		}

		// Token: 0x17002D99 RID: 11673
		// (get) Token: 0x060097A7 RID: 38823 RVA: 0x00408E8F File Offset: 0x0040708F
		// (set) Token: 0x060097A8 RID: 38824 RVA: 0x00408E97 File Offset: 0x00407097
		[XmlIgnore]
		public bool StartSpecified
		{
			get
			{
				return this.startFieldSpecified;
			}
			set
			{
				this.startFieldSpecified = value;
			}
		}

		// Token: 0x17002D9A RID: 11674
		// (get) Token: 0x060097A9 RID: 38825 RVA: 0x00408EA0 File Offset: 0x004070A0
		// (set) Token: 0x060097AA RID: 38826 RVA: 0x00408EA8 File Offset: 0x004070A8
		[XmlElement(Order = 4)]
		public DateTime End
		{
			get
			{
				return this.endField;
			}
			set
			{
				this.endField = value;
			}
		}

		// Token: 0x17002D9B RID: 11675
		// (get) Token: 0x060097AB RID: 38827 RVA: 0x00408EB1 File Offset: 0x004070B1
		// (set) Token: 0x060097AC RID: 38828 RVA: 0x00408EB9 File Offset: 0x004070B9
		[XmlIgnore]
		public bool EndSpecified
		{
			get
			{
				return this.endFieldSpecified;
			}
			set
			{
				this.endFieldSpecified = value;
			}
		}

		// Token: 0x17002D9C RID: 11676
		// (get) Token: 0x060097AD RID: 38829 RVA: 0x00408EC2 File Offset: 0x004070C2
		// (set) Token: 0x060097AE RID: 38830 RVA: 0x00408ECA File Offset: 0x004070CA
		[XmlElement(Order = 5)]
		public DateTime OriginalStart
		{
			get
			{
				return this.originalStartField;
			}
			set
			{
				this.originalStartField = value;
			}
		}

		// Token: 0x17002D9D RID: 11677
		// (get) Token: 0x060097AF RID: 38831 RVA: 0x00408ED3 File Offset: 0x004070D3
		// (set) Token: 0x060097B0 RID: 38832 RVA: 0x00408EDB File Offset: 0x004070DB
		[XmlIgnore]
		public bool OriginalStartSpecified
		{
			get
			{
				return this.originalStartFieldSpecified;
			}
			set
			{
				this.originalStartFieldSpecified = value;
			}
		}

		// Token: 0x17002D9E RID: 11678
		// (get) Token: 0x060097B1 RID: 38833 RVA: 0x00408EE4 File Offset: 0x004070E4
		// (set) Token: 0x060097B2 RID: 38834 RVA: 0x00408EEC File Offset: 0x004070EC
		[XmlElement(Order = 6)]
		public bool IsAllDayEvent
		{
			get
			{
				return this.isAllDayEventField;
			}
			set
			{
				this.isAllDayEventField = value;
			}
		}

		// Token: 0x17002D9F RID: 11679
		// (get) Token: 0x060097B3 RID: 38835 RVA: 0x00408EF5 File Offset: 0x004070F5
		// (set) Token: 0x060097B4 RID: 38836 RVA: 0x00408EFD File Offset: 0x004070FD
		[XmlIgnore]
		public bool IsAllDayEventSpecified
		{
			get
			{
				return this.isAllDayEventFieldSpecified;
			}
			set
			{
				this.isAllDayEventFieldSpecified = value;
			}
		}

		// Token: 0x17002DA0 RID: 11680
		// (get) Token: 0x060097B5 RID: 38837 RVA: 0x00408F06 File Offset: 0x00407106
		// (set) Token: 0x060097B6 RID: 38838 RVA: 0x00408F0E File Offset: 0x0040710E
		[XmlElement(Order = 7)]
		public LegacyFreeBusyType LegacyFreeBusyStatus
		{
			get
			{
				return this.legacyFreeBusyStatusField;
			}
			set
			{
				this.legacyFreeBusyStatusField = value;
			}
		}

		// Token: 0x17002DA1 RID: 11681
		// (get) Token: 0x060097B7 RID: 38839 RVA: 0x00408F17 File Offset: 0x00407117
		// (set) Token: 0x060097B8 RID: 38840 RVA: 0x00408F1F File Offset: 0x0040711F
		[XmlIgnore]
		public bool LegacyFreeBusyStatusSpecified
		{
			get
			{
				return this.legacyFreeBusyStatusFieldSpecified;
			}
			set
			{
				this.legacyFreeBusyStatusFieldSpecified = value;
			}
		}

		// Token: 0x17002DA2 RID: 11682
		// (get) Token: 0x060097B9 RID: 38841 RVA: 0x00408F28 File Offset: 0x00407128
		// (set) Token: 0x060097BA RID: 38842 RVA: 0x00408F30 File Offset: 0x00407130
		[XmlElement(Order = 8)]
		public string Location
		{
			get
			{
				return this.locationField;
			}
			set
			{
				this.locationField = value;
			}
		}

		// Token: 0x17002DA3 RID: 11683
		// (get) Token: 0x060097BB RID: 38843 RVA: 0x00408F39 File Offset: 0x00407139
		// (set) Token: 0x060097BC RID: 38844 RVA: 0x00408F41 File Offset: 0x00407141
		[XmlElement(Order = 9)]
		public string When
		{
			get
			{
				return this.whenField;
			}
			set
			{
				this.whenField = value;
			}
		}

		// Token: 0x17002DA4 RID: 11684
		// (get) Token: 0x060097BD RID: 38845 RVA: 0x00408F4A File Offset: 0x0040714A
		// (set) Token: 0x060097BE RID: 38846 RVA: 0x00408F52 File Offset: 0x00407152
		[XmlElement(Order = 10)]
		public bool IsMeeting
		{
			get
			{
				return this.isMeetingField;
			}
			set
			{
				this.isMeetingField = value;
			}
		}

		// Token: 0x17002DA5 RID: 11685
		// (get) Token: 0x060097BF RID: 38847 RVA: 0x00408F5B File Offset: 0x0040715B
		// (set) Token: 0x060097C0 RID: 38848 RVA: 0x00408F63 File Offset: 0x00407163
		[XmlIgnore]
		public bool IsMeetingSpecified
		{
			get
			{
				return this.isMeetingFieldSpecified;
			}
			set
			{
				this.isMeetingFieldSpecified = value;
			}
		}

		// Token: 0x17002DA6 RID: 11686
		// (get) Token: 0x060097C1 RID: 38849 RVA: 0x00408F6C File Offset: 0x0040716C
		// (set) Token: 0x060097C2 RID: 38850 RVA: 0x00408F74 File Offset: 0x00407174
		[XmlElement(Order = 11)]
		public bool IsCancelled
		{
			get
			{
				return this.isCancelledField;
			}
			set
			{
				this.isCancelledField = value;
			}
		}

		// Token: 0x17002DA7 RID: 11687
		// (get) Token: 0x060097C3 RID: 38851 RVA: 0x00408F7D File Offset: 0x0040717D
		// (set) Token: 0x060097C4 RID: 38852 RVA: 0x00408F85 File Offset: 0x00407185
		[XmlIgnore]
		public bool IsCancelledSpecified
		{
			get
			{
				return this.isCancelledFieldSpecified;
			}
			set
			{
				this.isCancelledFieldSpecified = value;
			}
		}

		// Token: 0x17002DA8 RID: 11688
		// (get) Token: 0x060097C5 RID: 38853 RVA: 0x00408F8E File Offset: 0x0040718E
		// (set) Token: 0x060097C6 RID: 38854 RVA: 0x00408F96 File Offset: 0x00407196
		[XmlElement(Order = 12)]
		public bool IsRecurring
		{
			get
			{
				return this.isRecurringField;
			}
			set
			{
				this.isRecurringField = value;
			}
		}

		// Token: 0x17002DA9 RID: 11689
		// (get) Token: 0x060097C7 RID: 38855 RVA: 0x00408F9F File Offset: 0x0040719F
		// (set) Token: 0x060097C8 RID: 38856 RVA: 0x00408FA7 File Offset: 0x004071A7
		[XmlIgnore]
		public bool IsRecurringSpecified
		{
			get
			{
				return this.isRecurringFieldSpecified;
			}
			set
			{
				this.isRecurringFieldSpecified = value;
			}
		}

		// Token: 0x17002DAA RID: 11690
		// (get) Token: 0x060097C9 RID: 38857 RVA: 0x00408FB0 File Offset: 0x004071B0
		// (set) Token: 0x060097CA RID: 38858 RVA: 0x00408FB8 File Offset: 0x004071B8
		[XmlElement(Order = 13)]
		public bool MeetingRequestWasSent
		{
			get
			{
				return this.meetingRequestWasSentField;
			}
			set
			{
				this.meetingRequestWasSentField = value;
			}
		}

		// Token: 0x17002DAB RID: 11691
		// (get) Token: 0x060097CB RID: 38859 RVA: 0x00408FC1 File Offset: 0x004071C1
		// (set) Token: 0x060097CC RID: 38860 RVA: 0x00408FC9 File Offset: 0x004071C9
		[XmlIgnore]
		public bool MeetingRequestWasSentSpecified
		{
			get
			{
				return this.meetingRequestWasSentFieldSpecified;
			}
			set
			{
				this.meetingRequestWasSentFieldSpecified = value;
			}
		}

		// Token: 0x17002DAC RID: 11692
		// (get) Token: 0x060097CD RID: 38861 RVA: 0x00408FD2 File Offset: 0x004071D2
		// (set) Token: 0x060097CE RID: 38862 RVA: 0x00408FDA File Offset: 0x004071DA
		[XmlElement(Order = 14)]
		public bool IsResponseRequested
		{
			get
			{
				return this.isResponseRequestedField;
			}
			set
			{
				this.isResponseRequestedField = value;
			}
		}

		// Token: 0x17002DAD RID: 11693
		// (get) Token: 0x060097CF RID: 38863 RVA: 0x00408FE3 File Offset: 0x004071E3
		// (set) Token: 0x060097D0 RID: 38864 RVA: 0x00408FEB File Offset: 0x004071EB
		[XmlIgnore]
		public bool IsResponseRequestedSpecified
		{
			get
			{
				return this.isResponseRequestedFieldSpecified;
			}
			set
			{
				this.isResponseRequestedFieldSpecified = value;
			}
		}

		// Token: 0x17002DAE RID: 11694
		// (get) Token: 0x060097D1 RID: 38865 RVA: 0x00408FF4 File Offset: 0x004071F4
		// (set) Token: 0x060097D2 RID: 38866 RVA: 0x00408FFC File Offset: 0x004071FC
		[XmlElement("CalendarItemType", Order = 15)]
		public CalendarItemTypeType CalendarItemType1
		{
			get
			{
				return this.calendarItemType1Field;
			}
			set
			{
				this.calendarItemType1Field = value;
			}
		}

		// Token: 0x17002DAF RID: 11695
		// (get) Token: 0x060097D3 RID: 38867 RVA: 0x00409005 File Offset: 0x00407205
		// (set) Token: 0x060097D4 RID: 38868 RVA: 0x0040900D File Offset: 0x0040720D
		[XmlIgnore]
		public bool CalendarItemType1Specified
		{
			get
			{
				return this.calendarItemType1FieldSpecified;
			}
			set
			{
				this.calendarItemType1FieldSpecified = value;
			}
		}

		// Token: 0x17002DB0 RID: 11696
		// (get) Token: 0x060097D5 RID: 38869 RVA: 0x00409016 File Offset: 0x00407216
		// (set) Token: 0x060097D6 RID: 38870 RVA: 0x0040901E File Offset: 0x0040721E
		[XmlElement(Order = 16)]
		public ResponseTypeType MyResponseType
		{
			get
			{
				return this.myResponseTypeField;
			}
			set
			{
				this.myResponseTypeField = value;
			}
		}

		// Token: 0x17002DB1 RID: 11697
		// (get) Token: 0x060097D7 RID: 38871 RVA: 0x00409027 File Offset: 0x00407227
		// (set) Token: 0x060097D8 RID: 38872 RVA: 0x0040902F File Offset: 0x0040722F
		[XmlIgnore]
		public bool MyResponseTypeSpecified
		{
			get
			{
				return this.myResponseTypeFieldSpecified;
			}
			set
			{
				this.myResponseTypeFieldSpecified = value;
			}
		}

		// Token: 0x17002DB2 RID: 11698
		// (get) Token: 0x060097D9 RID: 38873 RVA: 0x00409038 File Offset: 0x00407238
		// (set) Token: 0x060097DA RID: 38874 RVA: 0x00409040 File Offset: 0x00407240
		[XmlElement(Order = 17)]
		public SingleRecipientType Organizer
		{
			get
			{
				return this.organizerField;
			}
			set
			{
				this.organizerField = value;
			}
		}

		// Token: 0x17002DB3 RID: 11699
		// (get) Token: 0x060097DB RID: 38875 RVA: 0x00409049 File Offset: 0x00407249
		// (set) Token: 0x060097DC RID: 38876 RVA: 0x00409051 File Offset: 0x00407251
		[XmlArrayItem("Attendee", IsNullable = false)]
		[XmlArray(Order = 18)]
		public AttendeeType[] RequiredAttendees
		{
			get
			{
				return this.requiredAttendeesField;
			}
			set
			{
				this.requiredAttendeesField = value;
			}
		}

		// Token: 0x17002DB4 RID: 11700
		// (get) Token: 0x060097DD RID: 38877 RVA: 0x0040905A File Offset: 0x0040725A
		// (set) Token: 0x060097DE RID: 38878 RVA: 0x00409062 File Offset: 0x00407262
		[XmlArrayItem("Attendee", IsNullable = false)]
		[XmlArray(Order = 19)]
		public AttendeeType[] OptionalAttendees
		{
			get
			{
				return this.optionalAttendeesField;
			}
			set
			{
				this.optionalAttendeesField = value;
			}
		}

		// Token: 0x17002DB5 RID: 11701
		// (get) Token: 0x060097DF RID: 38879 RVA: 0x0040906B File Offset: 0x0040726B
		// (set) Token: 0x060097E0 RID: 38880 RVA: 0x00409073 File Offset: 0x00407273
		[XmlArray(Order = 20)]
		[XmlArrayItem("Attendee", IsNullable = false)]
		public AttendeeType[] Resources
		{
			get
			{
				return this.resourcesField;
			}
			set
			{
				this.resourcesField = value;
			}
		}

		// Token: 0x17002DB6 RID: 11702
		// (get) Token: 0x060097E1 RID: 38881 RVA: 0x0040907C File Offset: 0x0040727C
		// (set) Token: 0x060097E2 RID: 38882 RVA: 0x00409084 File Offset: 0x00407284
		[XmlElement(Order = 21)]
		public int ConflictingMeetingCount
		{
			get
			{
				return this.conflictingMeetingCountField;
			}
			set
			{
				this.conflictingMeetingCountField = value;
			}
		}

		// Token: 0x17002DB7 RID: 11703
		// (get) Token: 0x060097E3 RID: 38883 RVA: 0x0040908D File Offset: 0x0040728D
		// (set) Token: 0x060097E4 RID: 38884 RVA: 0x00409095 File Offset: 0x00407295
		[XmlIgnore]
		public bool ConflictingMeetingCountSpecified
		{
			get
			{
				return this.conflictingMeetingCountFieldSpecified;
			}
			set
			{
				this.conflictingMeetingCountFieldSpecified = value;
			}
		}

		// Token: 0x17002DB8 RID: 11704
		// (get) Token: 0x060097E5 RID: 38885 RVA: 0x0040909E File Offset: 0x0040729E
		// (set) Token: 0x060097E6 RID: 38886 RVA: 0x004090A6 File Offset: 0x004072A6
		[XmlElement(Order = 22)]
		public int AdjacentMeetingCount
		{
			get
			{
				return this.adjacentMeetingCountField;
			}
			set
			{
				this.adjacentMeetingCountField = value;
			}
		}

		// Token: 0x17002DB9 RID: 11705
		// (get) Token: 0x060097E7 RID: 38887 RVA: 0x004090AF File Offset: 0x004072AF
		// (set) Token: 0x060097E8 RID: 38888 RVA: 0x004090B7 File Offset: 0x004072B7
		[XmlIgnore]
		public bool AdjacentMeetingCountSpecified
		{
			get
			{
				return this.adjacentMeetingCountFieldSpecified;
			}
			set
			{
				this.adjacentMeetingCountFieldSpecified = value;
			}
		}

		// Token: 0x17002DBA RID: 11706
		// (get) Token: 0x060097E9 RID: 38889 RVA: 0x004090C0 File Offset: 0x004072C0
		// (set) Token: 0x060097EA RID: 38890 RVA: 0x004090C8 File Offset: 0x004072C8
		[XmlElement(Order = 23)]
		public NonEmptyArrayOfAllItemsType ConflictingMeetings
		{
			get
			{
				return this.conflictingMeetingsField;
			}
			set
			{
				this.conflictingMeetingsField = value;
			}
		}

		// Token: 0x17002DBB RID: 11707
		// (get) Token: 0x060097EB RID: 38891 RVA: 0x004090D1 File Offset: 0x004072D1
		// (set) Token: 0x060097EC RID: 38892 RVA: 0x004090D9 File Offset: 0x004072D9
		[XmlElement(Order = 24)]
		public NonEmptyArrayOfAllItemsType AdjacentMeetings
		{
			get
			{
				return this.adjacentMeetingsField;
			}
			set
			{
				this.adjacentMeetingsField = value;
			}
		}

		// Token: 0x17002DBC RID: 11708
		// (get) Token: 0x060097ED RID: 38893 RVA: 0x004090E2 File Offset: 0x004072E2
		// (set) Token: 0x060097EE RID: 38894 RVA: 0x004090EA File Offset: 0x004072EA
		[XmlElement(Order = 25)]
		public string Duration
		{
			get
			{
				return this.durationField;
			}
			set
			{
				this.durationField = value;
			}
		}

		// Token: 0x17002DBD RID: 11709
		// (get) Token: 0x060097EF RID: 38895 RVA: 0x004090F3 File Offset: 0x004072F3
		// (set) Token: 0x060097F0 RID: 38896 RVA: 0x004090FB File Offset: 0x004072FB
		[XmlElement(Order = 26)]
		public string TimeZone
		{
			get
			{
				return this.timeZoneField;
			}
			set
			{
				this.timeZoneField = value;
			}
		}

		// Token: 0x17002DBE RID: 11710
		// (get) Token: 0x060097F1 RID: 38897 RVA: 0x00409104 File Offset: 0x00407304
		// (set) Token: 0x060097F2 RID: 38898 RVA: 0x0040910C File Offset: 0x0040730C
		[XmlElement(Order = 27)]
		public DateTime AppointmentReplyTime
		{
			get
			{
				return this.appointmentReplyTimeField;
			}
			set
			{
				this.appointmentReplyTimeField = value;
			}
		}

		// Token: 0x17002DBF RID: 11711
		// (get) Token: 0x060097F3 RID: 38899 RVA: 0x00409115 File Offset: 0x00407315
		// (set) Token: 0x060097F4 RID: 38900 RVA: 0x0040911D File Offset: 0x0040731D
		[XmlIgnore]
		public bool AppointmentReplyTimeSpecified
		{
			get
			{
				return this.appointmentReplyTimeFieldSpecified;
			}
			set
			{
				this.appointmentReplyTimeFieldSpecified = value;
			}
		}

		// Token: 0x17002DC0 RID: 11712
		// (get) Token: 0x060097F5 RID: 38901 RVA: 0x00409126 File Offset: 0x00407326
		// (set) Token: 0x060097F6 RID: 38902 RVA: 0x0040912E File Offset: 0x0040732E
		[XmlElement(Order = 28)]
		public int AppointmentSequenceNumber
		{
			get
			{
				return this.appointmentSequenceNumberField;
			}
			set
			{
				this.appointmentSequenceNumberField = value;
			}
		}

		// Token: 0x17002DC1 RID: 11713
		// (get) Token: 0x060097F7 RID: 38903 RVA: 0x00409137 File Offset: 0x00407337
		// (set) Token: 0x060097F8 RID: 38904 RVA: 0x0040913F File Offset: 0x0040733F
		[XmlIgnore]
		public bool AppointmentSequenceNumberSpecified
		{
			get
			{
				return this.appointmentSequenceNumberFieldSpecified;
			}
			set
			{
				this.appointmentSequenceNumberFieldSpecified = value;
			}
		}

		// Token: 0x17002DC2 RID: 11714
		// (get) Token: 0x060097F9 RID: 38905 RVA: 0x00409148 File Offset: 0x00407348
		// (set) Token: 0x060097FA RID: 38906 RVA: 0x00409150 File Offset: 0x00407350
		[XmlElement(Order = 29)]
		public int AppointmentState
		{
			get
			{
				return this.appointmentStateField;
			}
			set
			{
				this.appointmentStateField = value;
			}
		}

		// Token: 0x17002DC3 RID: 11715
		// (get) Token: 0x060097FB RID: 38907 RVA: 0x00409159 File Offset: 0x00407359
		// (set) Token: 0x060097FC RID: 38908 RVA: 0x00409161 File Offset: 0x00407361
		[XmlIgnore]
		public bool AppointmentStateSpecified
		{
			get
			{
				return this.appointmentStateFieldSpecified;
			}
			set
			{
				this.appointmentStateFieldSpecified = value;
			}
		}

		// Token: 0x17002DC4 RID: 11716
		// (get) Token: 0x060097FD RID: 38909 RVA: 0x0040916A File Offset: 0x0040736A
		// (set) Token: 0x060097FE RID: 38910 RVA: 0x00409172 File Offset: 0x00407372
		[XmlElement(Order = 30)]
		public RecurrenceType Recurrence
		{
			get
			{
				return this.recurrenceField;
			}
			set
			{
				this.recurrenceField = value;
			}
		}

		// Token: 0x17002DC5 RID: 11717
		// (get) Token: 0x060097FF RID: 38911 RVA: 0x0040917B File Offset: 0x0040737B
		// (set) Token: 0x06009800 RID: 38912 RVA: 0x00409183 File Offset: 0x00407383
		[XmlElement(Order = 31)]
		public OccurrenceInfoType FirstOccurrence
		{
			get
			{
				return this.firstOccurrenceField;
			}
			set
			{
				this.firstOccurrenceField = value;
			}
		}

		// Token: 0x17002DC6 RID: 11718
		// (get) Token: 0x06009801 RID: 38913 RVA: 0x0040918C File Offset: 0x0040738C
		// (set) Token: 0x06009802 RID: 38914 RVA: 0x00409194 File Offset: 0x00407394
		[XmlElement(Order = 32)]
		public OccurrenceInfoType LastOccurrence
		{
			get
			{
				return this.lastOccurrenceField;
			}
			set
			{
				this.lastOccurrenceField = value;
			}
		}

		// Token: 0x17002DC7 RID: 11719
		// (get) Token: 0x06009803 RID: 38915 RVA: 0x0040919D File Offset: 0x0040739D
		// (set) Token: 0x06009804 RID: 38916 RVA: 0x004091A5 File Offset: 0x004073A5
		[XmlArray(Order = 33)]
		[XmlArrayItem("Occurrence", IsNullable = false)]
		public OccurrenceInfoType[] ModifiedOccurrences
		{
			get
			{
				return this.modifiedOccurrencesField;
			}
			set
			{
				this.modifiedOccurrencesField = value;
			}
		}

		// Token: 0x17002DC8 RID: 11720
		// (get) Token: 0x06009805 RID: 38917 RVA: 0x004091AE File Offset: 0x004073AE
		// (set) Token: 0x06009806 RID: 38918 RVA: 0x004091B6 File Offset: 0x004073B6
		[XmlArray(Order = 34)]
		[XmlArrayItem("DeletedOccurrence", IsNullable = false)]
		public DeletedOccurrenceInfoType[] DeletedOccurrences
		{
			get
			{
				return this.deletedOccurrencesField;
			}
			set
			{
				this.deletedOccurrencesField = value;
			}
		}

		// Token: 0x17002DC9 RID: 11721
		// (get) Token: 0x06009807 RID: 38919 RVA: 0x004091BF File Offset: 0x004073BF
		// (set) Token: 0x06009808 RID: 38920 RVA: 0x004091C7 File Offset: 0x004073C7
		[XmlElement(Order = 35)]
		public TimeZoneType MeetingTimeZone
		{
			get
			{
				return this.meetingTimeZoneField;
			}
			set
			{
				this.meetingTimeZoneField = value;
			}
		}

		// Token: 0x17002DCA RID: 11722
		// (get) Token: 0x06009809 RID: 38921 RVA: 0x004091D0 File Offset: 0x004073D0
		// (set) Token: 0x0600980A RID: 38922 RVA: 0x004091D8 File Offset: 0x004073D8
		[XmlElement(Order = 36)]
		public int ConferenceType
		{
			get
			{
				return this.conferenceTypeField;
			}
			set
			{
				this.conferenceTypeField = value;
			}
		}

		// Token: 0x17002DCB RID: 11723
		// (get) Token: 0x0600980B RID: 38923 RVA: 0x004091E1 File Offset: 0x004073E1
		// (set) Token: 0x0600980C RID: 38924 RVA: 0x004091E9 File Offset: 0x004073E9
		[XmlIgnore]
		public bool ConferenceTypeSpecified
		{
			get
			{
				return this.conferenceTypeFieldSpecified;
			}
			set
			{
				this.conferenceTypeFieldSpecified = value;
			}
		}

		// Token: 0x17002DCC RID: 11724
		// (get) Token: 0x0600980D RID: 38925 RVA: 0x004091F2 File Offset: 0x004073F2
		// (set) Token: 0x0600980E RID: 38926 RVA: 0x004091FA File Offset: 0x004073FA
		[XmlElement(Order = 37)]
		public bool AllowNewTimeProposal
		{
			get
			{
				return this.allowNewTimeProposalField;
			}
			set
			{
				this.allowNewTimeProposalField = value;
			}
		}

		// Token: 0x17002DCD RID: 11725
		// (get) Token: 0x0600980F RID: 38927 RVA: 0x00409203 File Offset: 0x00407403
		// (set) Token: 0x06009810 RID: 38928 RVA: 0x0040920B File Offset: 0x0040740B
		[XmlIgnore]
		public bool AllowNewTimeProposalSpecified
		{
			get
			{
				return this.allowNewTimeProposalFieldSpecified;
			}
			set
			{
				this.allowNewTimeProposalFieldSpecified = value;
			}
		}

		// Token: 0x17002DCE RID: 11726
		// (get) Token: 0x06009811 RID: 38929 RVA: 0x00409214 File Offset: 0x00407414
		// (set) Token: 0x06009812 RID: 38930 RVA: 0x0040921C File Offset: 0x0040741C
		[XmlElement(Order = 38)]
		public bool IsOnlineMeeting
		{
			get
			{
				return this.isOnlineMeetingField;
			}
			set
			{
				this.isOnlineMeetingField = value;
			}
		}

		// Token: 0x17002DCF RID: 11727
		// (get) Token: 0x06009813 RID: 38931 RVA: 0x00409225 File Offset: 0x00407425
		// (set) Token: 0x06009814 RID: 38932 RVA: 0x0040922D File Offset: 0x0040742D
		[XmlIgnore]
		public bool IsOnlineMeetingSpecified
		{
			get
			{
				return this.isOnlineMeetingFieldSpecified;
			}
			set
			{
				this.isOnlineMeetingFieldSpecified = value;
			}
		}

		// Token: 0x17002DD0 RID: 11728
		// (get) Token: 0x06009815 RID: 38933 RVA: 0x00409236 File Offset: 0x00407436
		// (set) Token: 0x06009816 RID: 38934 RVA: 0x0040923E File Offset: 0x0040743E
		[XmlElement(Order = 39)]
		public string MeetingWorkspaceUrl
		{
			get
			{
				return this.meetingWorkspaceUrlField;
			}
			set
			{
				this.meetingWorkspaceUrlField = value;
			}
		}

		// Token: 0x17002DD1 RID: 11729
		// (get) Token: 0x06009817 RID: 38935 RVA: 0x00409247 File Offset: 0x00407447
		// (set) Token: 0x06009818 RID: 38936 RVA: 0x0040924F File Offset: 0x0040744F
		[XmlElement(Order = 40)]
		public string NetShowUrl
		{
			get
			{
				return this.netShowUrlField;
			}
			set
			{
				this.netShowUrlField = value;
			}
		}

		// Token: 0x0400558B RID: 21899
		private string uIDField;

		// Token: 0x0400558C RID: 21900
		private DateTime recurrenceIdField;

		// Token: 0x0400558D RID: 21901
		private bool recurrenceIdFieldSpecified;

		// Token: 0x0400558E RID: 21902
		private DateTime dateTimeStampField;

		// Token: 0x0400558F RID: 21903
		private bool dateTimeStampFieldSpecified;

		// Token: 0x04005590 RID: 21904
		private DateTime startField;

		// Token: 0x04005591 RID: 21905
		private bool startFieldSpecified;

		// Token: 0x04005592 RID: 21906
		private DateTime endField;

		// Token: 0x04005593 RID: 21907
		private bool endFieldSpecified;

		// Token: 0x04005594 RID: 21908
		private DateTime originalStartField;

		// Token: 0x04005595 RID: 21909
		private bool originalStartFieldSpecified;

		// Token: 0x04005596 RID: 21910
		private bool isAllDayEventField;

		// Token: 0x04005597 RID: 21911
		private bool isAllDayEventFieldSpecified;

		// Token: 0x04005598 RID: 21912
		private LegacyFreeBusyType legacyFreeBusyStatusField;

		// Token: 0x04005599 RID: 21913
		private bool legacyFreeBusyStatusFieldSpecified;

		// Token: 0x0400559A RID: 21914
		private string locationField;

		// Token: 0x0400559B RID: 21915
		private string whenField;

		// Token: 0x0400559C RID: 21916
		private bool isMeetingField;

		// Token: 0x0400559D RID: 21917
		private bool isMeetingFieldSpecified;

		// Token: 0x0400559E RID: 21918
		private bool isCancelledField;

		// Token: 0x0400559F RID: 21919
		private bool isCancelledFieldSpecified;

		// Token: 0x040055A0 RID: 21920
		private bool isRecurringField;

		// Token: 0x040055A1 RID: 21921
		private bool isRecurringFieldSpecified;

		// Token: 0x040055A2 RID: 21922
		private bool meetingRequestWasSentField;

		// Token: 0x040055A3 RID: 21923
		private bool meetingRequestWasSentFieldSpecified;

		// Token: 0x040055A4 RID: 21924
		private bool isResponseRequestedField;

		// Token: 0x040055A5 RID: 21925
		private bool isResponseRequestedFieldSpecified;

		// Token: 0x040055A6 RID: 21926
		private CalendarItemTypeType calendarItemType1Field;

		// Token: 0x040055A7 RID: 21927
		private bool calendarItemType1FieldSpecified;

		// Token: 0x040055A8 RID: 21928
		private ResponseTypeType myResponseTypeField;

		// Token: 0x040055A9 RID: 21929
		private bool myResponseTypeFieldSpecified;

		// Token: 0x040055AA RID: 21930
		private SingleRecipientType organizerField;

		// Token: 0x040055AB RID: 21931
		private AttendeeType[] requiredAttendeesField;

		// Token: 0x040055AC RID: 21932
		private AttendeeType[] optionalAttendeesField;

		// Token: 0x040055AD RID: 21933
		private AttendeeType[] resourcesField;

		// Token: 0x040055AE RID: 21934
		private int conflictingMeetingCountField;

		// Token: 0x040055AF RID: 21935
		private bool conflictingMeetingCountFieldSpecified;

		// Token: 0x040055B0 RID: 21936
		private int adjacentMeetingCountField;

		// Token: 0x040055B1 RID: 21937
		private bool adjacentMeetingCountFieldSpecified;

		// Token: 0x040055B2 RID: 21938
		private NonEmptyArrayOfAllItemsType conflictingMeetingsField;

		// Token: 0x040055B3 RID: 21939
		private NonEmptyArrayOfAllItemsType adjacentMeetingsField;

		// Token: 0x040055B4 RID: 21940
		private string durationField;

		// Token: 0x040055B5 RID: 21941
		private string timeZoneField;

		// Token: 0x040055B6 RID: 21942
		private DateTime appointmentReplyTimeField;

		// Token: 0x040055B7 RID: 21943
		private bool appointmentReplyTimeFieldSpecified;

		// Token: 0x040055B8 RID: 21944
		private int appointmentSequenceNumberField;

		// Token: 0x040055B9 RID: 21945
		private bool appointmentSequenceNumberFieldSpecified;

		// Token: 0x040055BA RID: 21946
		private int appointmentStateField;

		// Token: 0x040055BB RID: 21947
		private bool appointmentStateFieldSpecified;

		// Token: 0x040055BC RID: 21948
		private RecurrenceType recurrenceField;

		// Token: 0x040055BD RID: 21949
		private OccurrenceInfoType firstOccurrenceField;

		// Token: 0x040055BE RID: 21950
		private OccurrenceInfoType lastOccurrenceField;

		// Token: 0x040055BF RID: 21951
		private OccurrenceInfoType[] modifiedOccurrencesField;

		// Token: 0x040055C0 RID: 21952
		private DeletedOccurrenceInfoType[] deletedOccurrencesField;

		// Token: 0x040055C1 RID: 21953
		private TimeZoneType meetingTimeZoneField;

		// Token: 0x040055C2 RID: 21954
		private int conferenceTypeField;

		// Token: 0x040055C3 RID: 21955
		private bool conferenceTypeFieldSpecified;

		// Token: 0x040055C4 RID: 21956
		private bool allowNewTimeProposalField;

		// Token: 0x040055C5 RID: 21957
		private bool allowNewTimeProposalFieldSpecified;

		// Token: 0x040055C6 RID: 21958
		private bool isOnlineMeetingField;

		// Token: 0x040055C7 RID: 21959
		private bool isOnlineMeetingFieldSpecified;

		// Token: 0x040055C8 RID: 21960
		private string meetingWorkspaceUrlField;

		// Token: 0x040055C9 RID: 21961
		private string netShowUrlField;
	}
}
