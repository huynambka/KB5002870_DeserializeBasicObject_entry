using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E32 RID: 3634
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public enum UnindexedFieldURIType
	{
		// Token: 0x040057C4 RID: 22468
		[XmlEnum("folder:FolderId")]
		folderFolderId,
		// Token: 0x040057C5 RID: 22469
		[XmlEnum("folder:ParentFolderId")]
		folderParentFolderId,
		// Token: 0x040057C6 RID: 22470
		[XmlEnum("folder:DisplayName")]
		folderDisplayName,
		// Token: 0x040057C7 RID: 22471
		[XmlEnum("folder:UnreadCount")]
		folderUnreadCount,
		// Token: 0x040057C8 RID: 22472
		[XmlEnum("folder:TotalCount")]
		folderTotalCount,
		// Token: 0x040057C9 RID: 22473
		[XmlEnum("folder:ChildFolderCount")]
		folderChildFolderCount,
		// Token: 0x040057CA RID: 22474
		[XmlEnum("folder:FolderClass")]
		folderFolderClass,
		// Token: 0x040057CB RID: 22475
		[XmlEnum("folder:SearchParameters")]
		folderSearchParameters,
		// Token: 0x040057CC RID: 22476
		[XmlEnum("folder:ManagedFolderInformation")]
		folderManagedFolderInformation,
		// Token: 0x040057CD RID: 22477
		[XmlEnum("folder:PermissionSet")]
		folderPermissionSet,
		// Token: 0x040057CE RID: 22478
		[XmlEnum("folder:EffectiveRights")]
		folderEffectiveRights,
		// Token: 0x040057CF RID: 22479
		[XmlEnum("item:ItemId")]
		itemItemId,
		// Token: 0x040057D0 RID: 22480
		[XmlEnum("item:ParentFolderId")]
		itemParentFolderId,
		// Token: 0x040057D1 RID: 22481
		[XmlEnum("item:ItemClass")]
		itemItemClass,
		// Token: 0x040057D2 RID: 22482
		[XmlEnum("item:MimeContent")]
		itemMimeContent,
		// Token: 0x040057D3 RID: 22483
		[XmlEnum("item:Attachments")]
		itemAttachments,
		// Token: 0x040057D4 RID: 22484
		[XmlEnum("item:Subject")]
		itemSubject,
		// Token: 0x040057D5 RID: 22485
		[XmlEnum("item:DateTimeReceived")]
		itemDateTimeReceived,
		// Token: 0x040057D6 RID: 22486
		[XmlEnum("item:Size")]
		itemSize,
		// Token: 0x040057D7 RID: 22487
		[XmlEnum("item:Categories")]
		itemCategories,
		// Token: 0x040057D8 RID: 22488
		[XmlEnum("item:HasAttachments")]
		itemHasAttachments,
		// Token: 0x040057D9 RID: 22489
		[XmlEnum("item:Importance")]
		itemImportance,
		// Token: 0x040057DA RID: 22490
		[XmlEnum("item:InReplyTo")]
		itemInReplyTo,
		// Token: 0x040057DB RID: 22491
		[XmlEnum("item:InternetMessageHeaders")]
		itemInternetMessageHeaders,
		// Token: 0x040057DC RID: 22492
		[XmlEnum("item:IsDraft")]
		itemIsDraft,
		// Token: 0x040057DD RID: 22493
		[XmlEnum("item:IsFromMe")]
		itemIsFromMe,
		// Token: 0x040057DE RID: 22494
		[XmlEnum("item:IsResend")]
		itemIsResend,
		// Token: 0x040057DF RID: 22495
		[XmlEnum("item:IsSubmitted")]
		itemIsSubmitted,
		// Token: 0x040057E0 RID: 22496
		[XmlEnum("item:IsUnmodified")]
		itemIsUnmodified,
		// Token: 0x040057E1 RID: 22497
		[XmlEnum("item:DateTimeSent")]
		itemDateTimeSent,
		// Token: 0x040057E2 RID: 22498
		[XmlEnum("item:DateTimeCreated")]
		itemDateTimeCreated,
		// Token: 0x040057E3 RID: 22499
		[XmlEnum("item:Body")]
		itemBody,
		// Token: 0x040057E4 RID: 22500
		[XmlEnum("item:ResponseObjects")]
		itemResponseObjects,
		// Token: 0x040057E5 RID: 22501
		[XmlEnum("item:Sensitivity")]
		itemSensitivity,
		// Token: 0x040057E6 RID: 22502
		[XmlEnum("item:ReminderDueBy")]
		itemReminderDueBy,
		// Token: 0x040057E7 RID: 22503
		[XmlEnum("item:ReminderIsSet")]
		itemReminderIsSet,
		// Token: 0x040057E8 RID: 22504
		[XmlEnum("item:ReminderMinutesBeforeStart")]
		itemReminderMinutesBeforeStart,
		// Token: 0x040057E9 RID: 22505
		[XmlEnum("item:DisplayTo")]
		itemDisplayTo,
		// Token: 0x040057EA RID: 22506
		[XmlEnum("item:DisplayCc")]
		itemDisplayCc,
		// Token: 0x040057EB RID: 22507
		[XmlEnum("item:Culture")]
		itemCulture,
		// Token: 0x040057EC RID: 22508
		[XmlEnum("item:EffectiveRights")]
		itemEffectiveRights,
		// Token: 0x040057ED RID: 22509
		[XmlEnum("item:LastModifiedName")]
		itemLastModifiedName,
		// Token: 0x040057EE RID: 22510
		[XmlEnum("item:LastModifiedTime")]
		itemLastModifiedTime,
		// Token: 0x040057EF RID: 22511
		[XmlEnum("message:ConversationIndex")]
		messageConversationIndex,
		// Token: 0x040057F0 RID: 22512
		[XmlEnum("message:ConversationTopic")]
		messageConversationTopic,
		// Token: 0x040057F1 RID: 22513
		[XmlEnum("message:InternetMessageId")]
		messageInternetMessageId,
		// Token: 0x040057F2 RID: 22514
		[XmlEnum("message:IsRead")]
		messageIsRead,
		// Token: 0x040057F3 RID: 22515
		[XmlEnum("message:IsResponseRequested")]
		messageIsResponseRequested,
		// Token: 0x040057F4 RID: 22516
		[XmlEnum("message:IsReadReceiptRequested")]
		messageIsReadReceiptRequested,
		// Token: 0x040057F5 RID: 22517
		[XmlEnum("message:IsDeliveryReceiptRequested")]
		messageIsDeliveryReceiptRequested,
		// Token: 0x040057F6 RID: 22518
		[XmlEnum("message:ReceivedBy")]
		messageReceivedBy,
		// Token: 0x040057F7 RID: 22519
		[XmlEnum("message:ReceivedRepresenting")]
		messageReceivedRepresenting,
		// Token: 0x040057F8 RID: 22520
		[XmlEnum("message:References")]
		messageReferences,
		// Token: 0x040057F9 RID: 22521
		[XmlEnum("message:ReplyTo")]
		messageReplyTo,
		// Token: 0x040057FA RID: 22522
		[XmlEnum("message:From")]
		messageFrom,
		// Token: 0x040057FB RID: 22523
		[XmlEnum("message:Sender")]
		messageSender,
		// Token: 0x040057FC RID: 22524
		[XmlEnum("message:ToRecipients")]
		messageToRecipients,
		// Token: 0x040057FD RID: 22525
		[XmlEnum("message:CcRecipients")]
		messageCcRecipients,
		// Token: 0x040057FE RID: 22526
		[XmlEnum("message:BccRecipients")]
		messageBccRecipients,
		// Token: 0x040057FF RID: 22527
		[XmlEnum("meeting:AssociatedCalendarItemId")]
		meetingAssociatedCalendarItemId,
		// Token: 0x04005800 RID: 22528
		[XmlEnum("meeting:IsDelegated")]
		meetingIsDelegated,
		// Token: 0x04005801 RID: 22529
		[XmlEnum("meeting:IsOutOfDate")]
		meetingIsOutOfDate,
		// Token: 0x04005802 RID: 22530
		[XmlEnum("meeting:HasBeenProcessed")]
		meetingHasBeenProcessed,
		// Token: 0x04005803 RID: 22531
		[XmlEnum("meeting:ResponseType")]
		meetingResponseType,
		// Token: 0x04005804 RID: 22532
		[XmlEnum("meetingRequest:MeetingRequestType")]
		meetingRequestMeetingRequestType,
		// Token: 0x04005805 RID: 22533
		[XmlEnum("meetingRequest:IntendedFreeBusyStatus")]
		meetingRequestIntendedFreeBusyStatus,
		// Token: 0x04005806 RID: 22534
		[XmlEnum("calendar:Start")]
		calendarStart,
		// Token: 0x04005807 RID: 22535
		[XmlEnum("calendar:End")]
		calendarEnd,
		// Token: 0x04005808 RID: 22536
		[XmlEnum("calendar:OriginalStart")]
		calendarOriginalStart,
		// Token: 0x04005809 RID: 22537
		[XmlEnum("calendar:IsAllDayEvent")]
		calendarIsAllDayEvent,
		// Token: 0x0400580A RID: 22538
		[XmlEnum("calendar:LegacyFreeBusyStatus")]
		calendarLegacyFreeBusyStatus,
		// Token: 0x0400580B RID: 22539
		[XmlEnum("calendar:Location")]
		calendarLocation,
		// Token: 0x0400580C RID: 22540
		[XmlEnum("calendar:When")]
		calendarWhen,
		// Token: 0x0400580D RID: 22541
		[XmlEnum("calendar:IsMeeting")]
		calendarIsMeeting,
		// Token: 0x0400580E RID: 22542
		[XmlEnum("calendar:IsCancelled")]
		calendarIsCancelled,
		// Token: 0x0400580F RID: 22543
		[XmlEnum("calendar:IsRecurring")]
		calendarIsRecurring,
		// Token: 0x04005810 RID: 22544
		[XmlEnum("calendar:MeetingRequestWasSent")]
		calendarMeetingRequestWasSent,
		// Token: 0x04005811 RID: 22545
		[XmlEnum("calendar:IsResponseRequested")]
		calendarIsResponseRequested,
		// Token: 0x04005812 RID: 22546
		[XmlEnum("calendar:CalendarItemType")]
		calendarCalendarItemType,
		// Token: 0x04005813 RID: 22547
		[XmlEnum("calendar:MyResponseType")]
		calendarMyResponseType,
		// Token: 0x04005814 RID: 22548
		[XmlEnum("calendar:Organizer")]
		calendarOrganizer,
		// Token: 0x04005815 RID: 22549
		[XmlEnum("calendar:RequiredAttendees")]
		calendarRequiredAttendees,
		// Token: 0x04005816 RID: 22550
		[XmlEnum("calendar:OptionalAttendees")]
		calendarOptionalAttendees,
		// Token: 0x04005817 RID: 22551
		[XmlEnum("calendar:Resources")]
		calendarResources,
		// Token: 0x04005818 RID: 22552
		[XmlEnum("calendar:ConflictingMeetingCount")]
		calendarConflictingMeetingCount,
		// Token: 0x04005819 RID: 22553
		[XmlEnum("calendar:AdjacentMeetingCount")]
		calendarAdjacentMeetingCount,
		// Token: 0x0400581A RID: 22554
		[XmlEnum("calendar:ConflictingMeetings")]
		calendarConflictingMeetings,
		// Token: 0x0400581B RID: 22555
		[XmlEnum("calendar:AdjacentMeetings")]
		calendarAdjacentMeetings,
		// Token: 0x0400581C RID: 22556
		[XmlEnum("calendar:Duration")]
		calendarDuration,
		// Token: 0x0400581D RID: 22557
		[XmlEnum("calendar:TimeZone")]
		calendarTimeZone,
		// Token: 0x0400581E RID: 22558
		[XmlEnum("calendar:AppointmentReplyTime")]
		calendarAppointmentReplyTime,
		// Token: 0x0400581F RID: 22559
		[XmlEnum("calendar:AppointmentSequenceNumber")]
		calendarAppointmentSequenceNumber,
		// Token: 0x04005820 RID: 22560
		[XmlEnum("calendar:AppointmentState")]
		calendarAppointmentState,
		// Token: 0x04005821 RID: 22561
		[XmlEnum("calendar:Recurrence")]
		calendarRecurrence,
		// Token: 0x04005822 RID: 22562
		[XmlEnum("calendar:FirstOccurrence")]
		calendarFirstOccurrence,
		// Token: 0x04005823 RID: 22563
		[XmlEnum("calendar:LastOccurrence")]
		calendarLastOccurrence,
		// Token: 0x04005824 RID: 22564
		[XmlEnum("calendar:ModifiedOccurrences")]
		calendarModifiedOccurrences,
		// Token: 0x04005825 RID: 22565
		[XmlEnum("calendar:DeletedOccurrences")]
		calendarDeletedOccurrences,
		// Token: 0x04005826 RID: 22566
		[XmlEnum("calendar:MeetingTimeZone")]
		calendarMeetingTimeZone,
		// Token: 0x04005827 RID: 22567
		[XmlEnum("calendar:ConferenceType")]
		calendarConferenceType,
		// Token: 0x04005828 RID: 22568
		[XmlEnum("calendar:AllowNewTimeProposal")]
		calendarAllowNewTimeProposal,
		// Token: 0x04005829 RID: 22569
		[XmlEnum("calendar:IsOnlineMeeting")]
		calendarIsOnlineMeeting,
		// Token: 0x0400582A RID: 22570
		[XmlEnum("calendar:MeetingWorkspaceUrl")]
		calendarMeetingWorkspaceUrl,
		// Token: 0x0400582B RID: 22571
		[XmlEnum("calendar:NetShowUrl")]
		calendarNetShowUrl,
		// Token: 0x0400582C RID: 22572
		[XmlEnum("calendar:UID")]
		calendarUID,
		// Token: 0x0400582D RID: 22573
		[XmlEnum("calendar:RecurrenceId")]
		calendarRecurrenceId,
		// Token: 0x0400582E RID: 22574
		[XmlEnum("calendar:DateTimeStamp")]
		calendarDateTimeStamp,
		// Token: 0x0400582F RID: 22575
		[XmlEnum("task:ActualWork")]
		taskActualWork,
		// Token: 0x04005830 RID: 22576
		[XmlEnum("task:AssignedTime")]
		taskAssignedTime,
		// Token: 0x04005831 RID: 22577
		[XmlEnum("task:BillingInformation")]
		taskBillingInformation,
		// Token: 0x04005832 RID: 22578
		[XmlEnum("task:ChangeCount")]
		taskChangeCount,
		// Token: 0x04005833 RID: 22579
		[XmlEnum("task:Companies")]
		taskCompanies,
		// Token: 0x04005834 RID: 22580
		[XmlEnum("task:CompleteDate")]
		taskCompleteDate,
		// Token: 0x04005835 RID: 22581
		[XmlEnum("task:Contacts")]
		taskContacts,
		// Token: 0x04005836 RID: 22582
		[XmlEnum("task:DelegationState")]
		taskDelegationState,
		// Token: 0x04005837 RID: 22583
		[XmlEnum("task:Delegator")]
		taskDelegator,
		// Token: 0x04005838 RID: 22584
		[XmlEnum("task:DueDate")]
		taskDueDate,
		// Token: 0x04005839 RID: 22585
		[XmlEnum("task:IsAssignmentEditable")]
		taskIsAssignmentEditable,
		// Token: 0x0400583A RID: 22586
		[XmlEnum("task:IsComplete")]
		taskIsComplete,
		// Token: 0x0400583B RID: 22587
		[XmlEnum("task:IsRecurring")]
		taskIsRecurring,
		// Token: 0x0400583C RID: 22588
		[XmlEnum("task:IsTeamTask")]
		taskIsTeamTask,
		// Token: 0x0400583D RID: 22589
		[XmlEnum("task:Mileage")]
		taskMileage,
		// Token: 0x0400583E RID: 22590
		[XmlEnum("task:Owner")]
		taskOwner,
		// Token: 0x0400583F RID: 22591
		[XmlEnum("task:PercentComplete")]
		taskPercentComplete,
		// Token: 0x04005840 RID: 22592
		[XmlEnum("task:Recurrence")]
		taskRecurrence,
		// Token: 0x04005841 RID: 22593
		[XmlEnum("task:StartDate")]
		taskStartDate,
		// Token: 0x04005842 RID: 22594
		[XmlEnum("task:Status")]
		taskStatus,
		// Token: 0x04005843 RID: 22595
		[XmlEnum("task:StatusDescription")]
		taskStatusDescription,
		// Token: 0x04005844 RID: 22596
		[XmlEnum("task:TotalWork")]
		taskTotalWork,
		// Token: 0x04005845 RID: 22597
		[XmlEnum("contacts:AssistantName")]
		contactsAssistantName,
		// Token: 0x04005846 RID: 22598
		[XmlEnum("contacts:Birthday")]
		contactsBirthday,
		// Token: 0x04005847 RID: 22599
		[XmlEnum("contacts:BusinessHomePage")]
		contactsBusinessHomePage,
		// Token: 0x04005848 RID: 22600
		[XmlEnum("contacts:Children")]
		contactsChildren,
		// Token: 0x04005849 RID: 22601
		[XmlEnum("contacts:Companies")]
		contactsCompanies,
		// Token: 0x0400584A RID: 22602
		[XmlEnum("contacts:CompanyName")]
		contactsCompanyName,
		// Token: 0x0400584B RID: 22603
		[XmlEnum("contacts:CompleteName")]
		contactsCompleteName,
		// Token: 0x0400584C RID: 22604
		[XmlEnum("contacts:ContactSource")]
		contactsContactSource,
		// Token: 0x0400584D RID: 22605
		[XmlEnum("contacts:Culture")]
		contactsCulture,
		// Token: 0x0400584E RID: 22606
		[XmlEnum("contacts:Department")]
		contactsDepartment,
		// Token: 0x0400584F RID: 22607
		[XmlEnum("contacts:DisplayName")]
		contactsDisplayName,
		// Token: 0x04005850 RID: 22608
		[XmlEnum("contacts:EmailAddresses")]
		contactsEmailAddresses,
		// Token: 0x04005851 RID: 22609
		[XmlEnum("contacts:FileAs")]
		contactsFileAs,
		// Token: 0x04005852 RID: 22610
		[XmlEnum("contacts:FileAsMapping")]
		contactsFileAsMapping,
		// Token: 0x04005853 RID: 22611
		[XmlEnum("contacts:Generation")]
		contactsGeneration,
		// Token: 0x04005854 RID: 22612
		[XmlEnum("contacts:GivenName")]
		contactsGivenName,
		// Token: 0x04005855 RID: 22613
		[XmlEnum("contacts:ImAddresses")]
		contactsImAddresses,
		// Token: 0x04005856 RID: 22614
		[XmlEnum("contacts:Initials")]
		contactsInitials,
		// Token: 0x04005857 RID: 22615
		[XmlEnum("contacts:JobTitle")]
		contactsJobTitle,
		// Token: 0x04005858 RID: 22616
		[XmlEnum("contacts:Manager")]
		contactsManager,
		// Token: 0x04005859 RID: 22617
		[XmlEnum("contacts:MiddleName")]
		contactsMiddleName,
		// Token: 0x0400585A RID: 22618
		[XmlEnum("contacts:Mileage")]
		contactsMileage,
		// Token: 0x0400585B RID: 22619
		[XmlEnum("contacts:Nickname")]
		contactsNickname,
		// Token: 0x0400585C RID: 22620
		[XmlEnum("contacts:OfficeLocation")]
		contactsOfficeLocation,
		// Token: 0x0400585D RID: 22621
		[XmlEnum("contacts:PhoneNumbers")]
		contactsPhoneNumbers,
		// Token: 0x0400585E RID: 22622
		[XmlEnum("contacts:PhysicalAddresses")]
		contactsPhysicalAddresses,
		// Token: 0x0400585F RID: 22623
		[XmlEnum("contacts:PostalAddressIndex")]
		contactsPostalAddressIndex,
		// Token: 0x04005860 RID: 22624
		[XmlEnum("contacts:Profession")]
		contactsProfession,
		// Token: 0x04005861 RID: 22625
		[XmlEnum("contacts:SpouseName")]
		contactsSpouseName,
		// Token: 0x04005862 RID: 22626
		[XmlEnum("contacts:Surname")]
		contactsSurname,
		// Token: 0x04005863 RID: 22627
		[XmlEnum("contacts:WeddingAnniversary")]
		contactsWeddingAnniversary,
		// Token: 0x04005864 RID: 22628
		[XmlEnum("postitem:PostedTime")]
		postitemPostedTime
	}
}
