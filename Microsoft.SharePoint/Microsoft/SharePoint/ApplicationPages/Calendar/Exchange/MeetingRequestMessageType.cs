using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DF9 RID: 3577
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[Serializable]
	public class MeetingRequestMessageType : MeetingMessageType
	{
		// Token: 0x17002E58 RID: 11864
		// (get) Token: 0x06009948 RID: 39240 RVA: 0x00409C56 File Offset: 0x00407E56
		// (set) Token: 0x06009949 RID: 39241 RVA: 0x00409C5E File Offset: 0x00407E5E
		[XmlElement(Order = 0)]
		public MeetingRequestTypeType MeetingRequestType
		{
			get
			{
				return this.meetingRequestTypeField;
			}
			set
			{
				this.meetingRequestTypeField = value;
			}
		}

		// Token: 0x17002E59 RID: 11865
		// (get) Token: 0x0600994A RID: 39242 RVA: 0x00409C67 File Offset: 0x00407E67
		// (set) Token: 0x0600994B RID: 39243 RVA: 0x00409C6F File Offset: 0x00407E6F
		[XmlIgnore]
		public bool MeetingRequestTypeSpecified
		{
			get
			{
				return this.meetingRequestTypeFieldSpecified;
			}
			set
			{
				this.meetingRequestTypeFieldSpecified = value;
			}
		}

		// Token: 0x17002E5A RID: 11866
		// (get) Token: 0x0600994C RID: 39244 RVA: 0x00409C78 File Offset: 0x00407E78
		// (set) Token: 0x0600994D RID: 39245 RVA: 0x00409C80 File Offset: 0x00407E80
		[XmlElement(Order = 1)]
		public LegacyFreeBusyType IntendedFreeBusyStatus
		{
			get
			{
				return this.intendedFreeBusyStatusField;
			}
			set
			{
				this.intendedFreeBusyStatusField = value;
			}
		}

		// Token: 0x17002E5B RID: 11867
		// (get) Token: 0x0600994E RID: 39246 RVA: 0x00409C89 File Offset: 0x00407E89
		// (set) Token: 0x0600994F RID: 39247 RVA: 0x00409C91 File Offset: 0x00407E91
		[XmlIgnore]
		public bool IntendedFreeBusyStatusSpecified
		{
			get
			{
				return this.intendedFreeBusyStatusFieldSpecified;
			}
			set
			{
				this.intendedFreeBusyStatusFieldSpecified = value;
			}
		}

		// Token: 0x17002E5C RID: 11868
		// (get) Token: 0x06009950 RID: 39248 RVA: 0x00409C9A File Offset: 0x00407E9A
		// (set) Token: 0x06009951 RID: 39249 RVA: 0x00409CA2 File Offset: 0x00407EA2
		[XmlElement(Order = 2)]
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

		// Token: 0x17002E5D RID: 11869
		// (get) Token: 0x06009952 RID: 39250 RVA: 0x00409CAB File Offset: 0x00407EAB
		// (set) Token: 0x06009953 RID: 39251 RVA: 0x00409CB3 File Offset: 0x00407EB3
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

		// Token: 0x17002E5E RID: 11870
		// (get) Token: 0x06009954 RID: 39252 RVA: 0x00409CBC File Offset: 0x00407EBC
		// (set) Token: 0x06009955 RID: 39253 RVA: 0x00409CC4 File Offset: 0x00407EC4
		[XmlElement(Order = 3)]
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

		// Token: 0x17002E5F RID: 11871
		// (get) Token: 0x06009956 RID: 39254 RVA: 0x00409CCD File Offset: 0x00407ECD
		// (set) Token: 0x06009957 RID: 39255 RVA: 0x00409CD5 File Offset: 0x00407ED5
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

		// Token: 0x17002E60 RID: 11872
		// (get) Token: 0x06009958 RID: 39256 RVA: 0x00409CDE File Offset: 0x00407EDE
		// (set) Token: 0x06009959 RID: 39257 RVA: 0x00409CE6 File Offset: 0x00407EE6
		[XmlElement(Order = 4)]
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

		// Token: 0x17002E61 RID: 11873
		// (get) Token: 0x0600995A RID: 39258 RVA: 0x00409CEF File Offset: 0x00407EEF
		// (set) Token: 0x0600995B RID: 39259 RVA: 0x00409CF7 File Offset: 0x00407EF7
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

		// Token: 0x17002E62 RID: 11874
		// (get) Token: 0x0600995C RID: 39260 RVA: 0x00409D00 File Offset: 0x00407F00
		// (set) Token: 0x0600995D RID: 39261 RVA: 0x00409D08 File Offset: 0x00407F08
		[XmlElement(Order = 5)]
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

		// Token: 0x17002E63 RID: 11875
		// (get) Token: 0x0600995E RID: 39262 RVA: 0x00409D11 File Offset: 0x00407F11
		// (set) Token: 0x0600995F RID: 39263 RVA: 0x00409D19 File Offset: 0x00407F19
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

		// Token: 0x17002E64 RID: 11876
		// (get) Token: 0x06009960 RID: 39264 RVA: 0x00409D22 File Offset: 0x00407F22
		// (set) Token: 0x06009961 RID: 39265 RVA: 0x00409D2A File Offset: 0x00407F2A
		[XmlElement(Order = 6)]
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

		// Token: 0x17002E65 RID: 11877
		// (get) Token: 0x06009962 RID: 39266 RVA: 0x00409D33 File Offset: 0x00407F33
		// (set) Token: 0x06009963 RID: 39267 RVA: 0x00409D3B File Offset: 0x00407F3B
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

		// Token: 0x17002E66 RID: 11878
		// (get) Token: 0x06009964 RID: 39268 RVA: 0x00409D44 File Offset: 0x00407F44
		// (set) Token: 0x06009965 RID: 39269 RVA: 0x00409D4C File Offset: 0x00407F4C
		[XmlElement(Order = 7)]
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

		// Token: 0x17002E67 RID: 11879
		// (get) Token: 0x06009966 RID: 39270 RVA: 0x00409D55 File Offset: 0x00407F55
		// (set) Token: 0x06009967 RID: 39271 RVA: 0x00409D5D File Offset: 0x00407F5D
		[XmlElement(Order = 8)]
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

		// Token: 0x17002E68 RID: 11880
		// (get) Token: 0x06009968 RID: 39272 RVA: 0x00409D66 File Offset: 0x00407F66
		// (set) Token: 0x06009969 RID: 39273 RVA: 0x00409D6E File Offset: 0x00407F6E
		[XmlElement(Order = 9)]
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

		// Token: 0x17002E69 RID: 11881
		// (get) Token: 0x0600996A RID: 39274 RVA: 0x00409D77 File Offset: 0x00407F77
		// (set) Token: 0x0600996B RID: 39275 RVA: 0x00409D7F File Offset: 0x00407F7F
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

		// Token: 0x17002E6A RID: 11882
		// (get) Token: 0x0600996C RID: 39276 RVA: 0x00409D88 File Offset: 0x00407F88
		// (set) Token: 0x0600996D RID: 39277 RVA: 0x00409D90 File Offset: 0x00407F90
		[XmlElement(Order = 10)]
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

		// Token: 0x17002E6B RID: 11883
		// (get) Token: 0x0600996E RID: 39278 RVA: 0x00409D99 File Offset: 0x00407F99
		// (set) Token: 0x0600996F RID: 39279 RVA: 0x00409DA1 File Offset: 0x00407FA1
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

		// Token: 0x17002E6C RID: 11884
		// (get) Token: 0x06009970 RID: 39280 RVA: 0x00409DAA File Offset: 0x00407FAA
		// (set) Token: 0x06009971 RID: 39281 RVA: 0x00409DB2 File Offset: 0x00407FB2
		[XmlElement(Order = 11)]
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

		// Token: 0x17002E6D RID: 11885
		// (get) Token: 0x06009972 RID: 39282 RVA: 0x00409DBB File Offset: 0x00407FBB
		// (set) Token: 0x06009973 RID: 39283 RVA: 0x00409DC3 File Offset: 0x00407FC3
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

		// Token: 0x17002E6E RID: 11886
		// (get) Token: 0x06009974 RID: 39284 RVA: 0x00409DCC File Offset: 0x00407FCC
		// (set) Token: 0x06009975 RID: 39285 RVA: 0x00409DD4 File Offset: 0x00407FD4
		[XmlElement(Order = 12)]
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

		// Token: 0x17002E6F RID: 11887
		// (get) Token: 0x06009976 RID: 39286 RVA: 0x00409DDD File Offset: 0x00407FDD
		// (set) Token: 0x06009977 RID: 39287 RVA: 0x00409DE5 File Offset: 0x00407FE5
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

		// Token: 0x17002E70 RID: 11888
		// (get) Token: 0x06009978 RID: 39288 RVA: 0x00409DEE File Offset: 0x00407FEE
		// (set) Token: 0x06009979 RID: 39289 RVA: 0x00409DF6 File Offset: 0x00407FF6
		[XmlElement(Order = 13)]
		public CalendarItemTypeType CalendarItemType
		{
			get
			{
				return this.calendarItemTypeField;
			}
			set
			{
				this.calendarItemTypeField = value;
			}
		}

		// Token: 0x17002E71 RID: 11889
		// (get) Token: 0x0600997A RID: 39290 RVA: 0x00409DFF File Offset: 0x00407FFF
		// (set) Token: 0x0600997B RID: 39291 RVA: 0x00409E07 File Offset: 0x00408007
		[XmlIgnore]
		public bool CalendarItemTypeSpecified
		{
			get
			{
				return this.calendarItemTypeFieldSpecified;
			}
			set
			{
				this.calendarItemTypeFieldSpecified = value;
			}
		}

		// Token: 0x17002E72 RID: 11890
		// (get) Token: 0x0600997C RID: 39292 RVA: 0x00409E10 File Offset: 0x00408010
		// (set) Token: 0x0600997D RID: 39293 RVA: 0x00409E18 File Offset: 0x00408018
		[XmlElement(Order = 14)]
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

		// Token: 0x17002E73 RID: 11891
		// (get) Token: 0x0600997E RID: 39294 RVA: 0x00409E21 File Offset: 0x00408021
		// (set) Token: 0x0600997F RID: 39295 RVA: 0x00409E29 File Offset: 0x00408029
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

		// Token: 0x17002E74 RID: 11892
		// (get) Token: 0x06009980 RID: 39296 RVA: 0x00409E32 File Offset: 0x00408032
		// (set) Token: 0x06009981 RID: 39297 RVA: 0x00409E3A File Offset: 0x0040803A
		[XmlElement(Order = 15)]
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

		// Token: 0x17002E75 RID: 11893
		// (get) Token: 0x06009982 RID: 39298 RVA: 0x00409E43 File Offset: 0x00408043
		// (set) Token: 0x06009983 RID: 39299 RVA: 0x00409E4B File Offset: 0x0040804B
		[XmlArrayItem("Attendee", IsNullable = false)]
		[XmlArray(Order = 16)]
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

		// Token: 0x17002E76 RID: 11894
		// (get) Token: 0x06009984 RID: 39300 RVA: 0x00409E54 File Offset: 0x00408054
		// (set) Token: 0x06009985 RID: 39301 RVA: 0x00409E5C File Offset: 0x0040805C
		[XmlArrayItem("Attendee", IsNullable = false)]
		[XmlArray(Order = 17)]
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

		// Token: 0x17002E77 RID: 11895
		// (get) Token: 0x06009986 RID: 39302 RVA: 0x00409E65 File Offset: 0x00408065
		// (set) Token: 0x06009987 RID: 39303 RVA: 0x00409E6D File Offset: 0x0040806D
		[XmlArrayItem("Attendee", IsNullable = false)]
		[XmlArray(Order = 18)]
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

		// Token: 0x17002E78 RID: 11896
		// (get) Token: 0x06009988 RID: 39304 RVA: 0x00409E76 File Offset: 0x00408076
		// (set) Token: 0x06009989 RID: 39305 RVA: 0x00409E7E File Offset: 0x0040807E
		[XmlElement(Order = 19)]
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

		// Token: 0x17002E79 RID: 11897
		// (get) Token: 0x0600998A RID: 39306 RVA: 0x00409E87 File Offset: 0x00408087
		// (set) Token: 0x0600998B RID: 39307 RVA: 0x00409E8F File Offset: 0x0040808F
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

		// Token: 0x17002E7A RID: 11898
		// (get) Token: 0x0600998C RID: 39308 RVA: 0x00409E98 File Offset: 0x00408098
		// (set) Token: 0x0600998D RID: 39309 RVA: 0x00409EA0 File Offset: 0x004080A0
		[XmlElement(Order = 20)]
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

		// Token: 0x17002E7B RID: 11899
		// (get) Token: 0x0600998E RID: 39310 RVA: 0x00409EA9 File Offset: 0x004080A9
		// (set) Token: 0x0600998F RID: 39311 RVA: 0x00409EB1 File Offset: 0x004080B1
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

		// Token: 0x17002E7C RID: 11900
		// (get) Token: 0x06009990 RID: 39312 RVA: 0x00409EBA File Offset: 0x004080BA
		// (set) Token: 0x06009991 RID: 39313 RVA: 0x00409EC2 File Offset: 0x004080C2
		[XmlElement(Order = 21)]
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

		// Token: 0x17002E7D RID: 11901
		// (get) Token: 0x06009992 RID: 39314 RVA: 0x00409ECB File Offset: 0x004080CB
		// (set) Token: 0x06009993 RID: 39315 RVA: 0x00409ED3 File Offset: 0x004080D3
		[XmlElement(Order = 22)]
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

		// Token: 0x17002E7E RID: 11902
		// (get) Token: 0x06009994 RID: 39316 RVA: 0x00409EDC File Offset: 0x004080DC
		// (set) Token: 0x06009995 RID: 39317 RVA: 0x00409EE4 File Offset: 0x004080E4
		[XmlElement(Order = 23)]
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

		// Token: 0x17002E7F RID: 11903
		// (get) Token: 0x06009996 RID: 39318 RVA: 0x00409EED File Offset: 0x004080ED
		// (set) Token: 0x06009997 RID: 39319 RVA: 0x00409EF5 File Offset: 0x004080F5
		[XmlElement(Order = 24)]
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

		// Token: 0x17002E80 RID: 11904
		// (get) Token: 0x06009998 RID: 39320 RVA: 0x00409EFE File Offset: 0x004080FE
		// (set) Token: 0x06009999 RID: 39321 RVA: 0x00409F06 File Offset: 0x00408106
		[XmlElement(Order = 25)]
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

		// Token: 0x17002E81 RID: 11905
		// (get) Token: 0x0600999A RID: 39322 RVA: 0x00409F0F File Offset: 0x0040810F
		// (set) Token: 0x0600999B RID: 39323 RVA: 0x00409F17 File Offset: 0x00408117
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

		// Token: 0x17002E82 RID: 11906
		// (get) Token: 0x0600999C RID: 39324 RVA: 0x00409F20 File Offset: 0x00408120
		// (set) Token: 0x0600999D RID: 39325 RVA: 0x00409F28 File Offset: 0x00408128
		[XmlElement(Order = 26)]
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

		// Token: 0x17002E83 RID: 11907
		// (get) Token: 0x0600999E RID: 39326 RVA: 0x00409F31 File Offset: 0x00408131
		// (set) Token: 0x0600999F RID: 39327 RVA: 0x00409F39 File Offset: 0x00408139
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

		// Token: 0x17002E84 RID: 11908
		// (get) Token: 0x060099A0 RID: 39328 RVA: 0x00409F42 File Offset: 0x00408142
		// (set) Token: 0x060099A1 RID: 39329 RVA: 0x00409F4A File Offset: 0x0040814A
		[XmlElement(Order = 27)]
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

		// Token: 0x17002E85 RID: 11909
		// (get) Token: 0x060099A2 RID: 39330 RVA: 0x00409F53 File Offset: 0x00408153
		// (set) Token: 0x060099A3 RID: 39331 RVA: 0x00409F5B File Offset: 0x0040815B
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

		// Token: 0x17002E86 RID: 11910
		// (get) Token: 0x060099A4 RID: 39332 RVA: 0x00409F64 File Offset: 0x00408164
		// (set) Token: 0x060099A5 RID: 39333 RVA: 0x00409F6C File Offset: 0x0040816C
		[XmlElement(Order = 28)]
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

		// Token: 0x17002E87 RID: 11911
		// (get) Token: 0x060099A6 RID: 39334 RVA: 0x00409F75 File Offset: 0x00408175
		// (set) Token: 0x060099A7 RID: 39335 RVA: 0x00409F7D File Offset: 0x0040817D
		[XmlElement(Order = 29)]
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

		// Token: 0x17002E88 RID: 11912
		// (get) Token: 0x060099A8 RID: 39336 RVA: 0x00409F86 File Offset: 0x00408186
		// (set) Token: 0x060099A9 RID: 39337 RVA: 0x00409F8E File Offset: 0x0040818E
		[XmlElement(Order = 30)]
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

		// Token: 0x17002E89 RID: 11913
		// (get) Token: 0x060099AA RID: 39338 RVA: 0x00409F97 File Offset: 0x00408197
		// (set) Token: 0x060099AB RID: 39339 RVA: 0x00409F9F File Offset: 0x0040819F
		[XmlArray(Order = 31)]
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

		// Token: 0x17002E8A RID: 11914
		// (get) Token: 0x060099AC RID: 39340 RVA: 0x00409FA8 File Offset: 0x004081A8
		// (set) Token: 0x060099AD RID: 39341 RVA: 0x00409FB0 File Offset: 0x004081B0
		[XmlArrayItem("DeletedOccurrence", IsNullable = false)]
		[XmlArray(Order = 32)]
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

		// Token: 0x17002E8B RID: 11915
		// (get) Token: 0x060099AE RID: 39342 RVA: 0x00409FB9 File Offset: 0x004081B9
		// (set) Token: 0x060099AF RID: 39343 RVA: 0x00409FC1 File Offset: 0x004081C1
		[XmlElement(Order = 33)]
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

		// Token: 0x17002E8C RID: 11916
		// (get) Token: 0x060099B0 RID: 39344 RVA: 0x00409FCA File Offset: 0x004081CA
		// (set) Token: 0x060099B1 RID: 39345 RVA: 0x00409FD2 File Offset: 0x004081D2
		[XmlElement(Order = 34)]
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

		// Token: 0x17002E8D RID: 11917
		// (get) Token: 0x060099B2 RID: 39346 RVA: 0x00409FDB File Offset: 0x004081DB
		// (set) Token: 0x060099B3 RID: 39347 RVA: 0x00409FE3 File Offset: 0x004081E3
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

		// Token: 0x17002E8E RID: 11918
		// (get) Token: 0x060099B4 RID: 39348 RVA: 0x00409FEC File Offset: 0x004081EC
		// (set) Token: 0x060099B5 RID: 39349 RVA: 0x00409FF4 File Offset: 0x004081F4
		[XmlElement(Order = 35)]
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

		// Token: 0x17002E8F RID: 11919
		// (get) Token: 0x060099B6 RID: 39350 RVA: 0x00409FFD File Offset: 0x004081FD
		// (set) Token: 0x060099B7 RID: 39351 RVA: 0x0040A005 File Offset: 0x00408205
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

		// Token: 0x17002E90 RID: 11920
		// (get) Token: 0x060099B8 RID: 39352 RVA: 0x0040A00E File Offset: 0x0040820E
		// (set) Token: 0x060099B9 RID: 39353 RVA: 0x0040A016 File Offset: 0x00408216
		[XmlElement(Order = 36)]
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

		// Token: 0x17002E91 RID: 11921
		// (get) Token: 0x060099BA RID: 39354 RVA: 0x0040A01F File Offset: 0x0040821F
		// (set) Token: 0x060099BB RID: 39355 RVA: 0x0040A027 File Offset: 0x00408227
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

		// Token: 0x17002E92 RID: 11922
		// (get) Token: 0x060099BC RID: 39356 RVA: 0x0040A030 File Offset: 0x00408230
		// (set) Token: 0x060099BD RID: 39357 RVA: 0x0040A038 File Offset: 0x00408238
		[XmlElement(Order = 37)]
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

		// Token: 0x17002E93 RID: 11923
		// (get) Token: 0x060099BE RID: 39358 RVA: 0x0040A041 File Offset: 0x00408241
		// (set) Token: 0x060099BF RID: 39359 RVA: 0x0040A049 File Offset: 0x00408249
		[XmlElement(Order = 38)]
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

		// Token: 0x040056B7 RID: 22199
		private MeetingRequestTypeType meetingRequestTypeField;

		// Token: 0x040056B8 RID: 22200
		private bool meetingRequestTypeFieldSpecified;

		// Token: 0x040056B9 RID: 22201
		private LegacyFreeBusyType intendedFreeBusyStatusField;

		// Token: 0x040056BA RID: 22202
		private bool intendedFreeBusyStatusFieldSpecified;

		// Token: 0x040056BB RID: 22203
		private DateTime startField;

		// Token: 0x040056BC RID: 22204
		private bool startFieldSpecified;

		// Token: 0x040056BD RID: 22205
		private DateTime endField;

		// Token: 0x040056BE RID: 22206
		private bool endFieldSpecified;

		// Token: 0x040056BF RID: 22207
		private DateTime originalStartField;

		// Token: 0x040056C0 RID: 22208
		private bool originalStartFieldSpecified;

		// Token: 0x040056C1 RID: 22209
		private bool isAllDayEventField;

		// Token: 0x040056C2 RID: 22210
		private bool isAllDayEventFieldSpecified;

		// Token: 0x040056C3 RID: 22211
		private LegacyFreeBusyType legacyFreeBusyStatusField;

		// Token: 0x040056C4 RID: 22212
		private bool legacyFreeBusyStatusFieldSpecified;

		// Token: 0x040056C5 RID: 22213
		private string locationField;

		// Token: 0x040056C6 RID: 22214
		private string whenField;

		// Token: 0x040056C7 RID: 22215
		private bool isMeetingField;

		// Token: 0x040056C8 RID: 22216
		private bool isMeetingFieldSpecified;

		// Token: 0x040056C9 RID: 22217
		private bool isCancelledField;

		// Token: 0x040056CA RID: 22218
		private bool isCancelledFieldSpecified;

		// Token: 0x040056CB RID: 22219
		private bool isRecurringField;

		// Token: 0x040056CC RID: 22220
		private bool isRecurringFieldSpecified;

		// Token: 0x040056CD RID: 22221
		private bool meetingRequestWasSentField;

		// Token: 0x040056CE RID: 22222
		private bool meetingRequestWasSentFieldSpecified;

		// Token: 0x040056CF RID: 22223
		private CalendarItemTypeType calendarItemTypeField;

		// Token: 0x040056D0 RID: 22224
		private bool calendarItemTypeFieldSpecified;

		// Token: 0x040056D1 RID: 22225
		private ResponseTypeType myResponseTypeField;

		// Token: 0x040056D2 RID: 22226
		private bool myResponseTypeFieldSpecified;

		// Token: 0x040056D3 RID: 22227
		private SingleRecipientType organizerField;

		// Token: 0x040056D4 RID: 22228
		private AttendeeType[] requiredAttendeesField;

		// Token: 0x040056D5 RID: 22229
		private AttendeeType[] optionalAttendeesField;

		// Token: 0x040056D6 RID: 22230
		private AttendeeType[] resourcesField;

		// Token: 0x040056D7 RID: 22231
		private int conflictingMeetingCountField;

		// Token: 0x040056D8 RID: 22232
		private bool conflictingMeetingCountFieldSpecified;

		// Token: 0x040056D9 RID: 22233
		private int adjacentMeetingCountField;

		// Token: 0x040056DA RID: 22234
		private bool adjacentMeetingCountFieldSpecified;

		// Token: 0x040056DB RID: 22235
		private NonEmptyArrayOfAllItemsType conflictingMeetingsField;

		// Token: 0x040056DC RID: 22236
		private NonEmptyArrayOfAllItemsType adjacentMeetingsField;

		// Token: 0x040056DD RID: 22237
		private string durationField;

		// Token: 0x040056DE RID: 22238
		private string timeZoneField;

		// Token: 0x040056DF RID: 22239
		private DateTime appointmentReplyTimeField;

		// Token: 0x040056E0 RID: 22240
		private bool appointmentReplyTimeFieldSpecified;

		// Token: 0x040056E1 RID: 22241
		private int appointmentSequenceNumberField;

		// Token: 0x040056E2 RID: 22242
		private bool appointmentSequenceNumberFieldSpecified;

		// Token: 0x040056E3 RID: 22243
		private int appointmentStateField;

		// Token: 0x040056E4 RID: 22244
		private bool appointmentStateFieldSpecified;

		// Token: 0x040056E5 RID: 22245
		private RecurrenceType recurrenceField;

		// Token: 0x040056E6 RID: 22246
		private OccurrenceInfoType firstOccurrenceField;

		// Token: 0x040056E7 RID: 22247
		private OccurrenceInfoType lastOccurrenceField;

		// Token: 0x040056E8 RID: 22248
		private OccurrenceInfoType[] modifiedOccurrencesField;

		// Token: 0x040056E9 RID: 22249
		private DeletedOccurrenceInfoType[] deletedOccurrencesField;

		// Token: 0x040056EA RID: 22250
		private TimeZoneType meetingTimeZoneField;

		// Token: 0x040056EB RID: 22251
		private int conferenceTypeField;

		// Token: 0x040056EC RID: 22252
		private bool conferenceTypeFieldSpecified;

		// Token: 0x040056ED RID: 22253
		private bool allowNewTimeProposalField;

		// Token: 0x040056EE RID: 22254
		private bool allowNewTimeProposalFieldSpecified;

		// Token: 0x040056EF RID: 22255
		private bool isOnlineMeetingField;

		// Token: 0x040056F0 RID: 22256
		private bool isOnlineMeetingFieldSpecified;

		// Token: 0x040056F1 RID: 22257
		private string meetingWorkspaceUrlField;

		// Token: 0x040056F2 RID: 22258
		private string netShowUrlField;
	}
}
