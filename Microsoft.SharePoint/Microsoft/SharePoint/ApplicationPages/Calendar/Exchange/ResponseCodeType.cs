using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DAF RID: 3503
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public enum ResponseCodeType
	{
		// Token: 0x040053DF RID: 21471
		NoError,
		// Token: 0x040053E0 RID: 21472
		ErrorAccessDenied,
		// Token: 0x040053E1 RID: 21473
		ErrorAccountDisabled,
		// Token: 0x040053E2 RID: 21474
		ErrorAddDelegatesFailed,
		// Token: 0x040053E3 RID: 21475
		ErrorAddressSpaceNotFound,
		// Token: 0x040053E4 RID: 21476
		ErrorADOperation,
		// Token: 0x040053E5 RID: 21477
		ErrorADSessionFilter,
		// Token: 0x040053E6 RID: 21478
		ErrorADUnavailable,
		// Token: 0x040053E7 RID: 21479
		ErrorAutoDiscoverFailed,
		// Token: 0x040053E8 RID: 21480
		ErrorAffectedTaskOccurrencesRequired,
		// Token: 0x040053E9 RID: 21481
		ErrorAttachmentSizeLimitExceeded,
		// Token: 0x040053EA RID: 21482
		ErrorAvailabilityConfigNotFound,
		// Token: 0x040053EB RID: 21483
		ErrorBatchProcessingStopped,
		// Token: 0x040053EC RID: 21484
		ErrorCalendarCannotMoveOrCopyOccurrence,
		// Token: 0x040053ED RID: 21485
		ErrorCalendarCannotUpdateDeletedItem,
		// Token: 0x040053EE RID: 21486
		ErrorCalendarCannotUseIdForOccurrenceId,
		// Token: 0x040053EF RID: 21487
		ErrorCalendarCannotUseIdForRecurringMasterId,
		// Token: 0x040053F0 RID: 21488
		ErrorCalendarDurationIsTooLong,
		// Token: 0x040053F1 RID: 21489
		ErrorCalendarEndDateIsEarlierThanStartDate,
		// Token: 0x040053F2 RID: 21490
		ErrorCalendarFolderIsInvalidForCalendarView,
		// Token: 0x040053F3 RID: 21491
		ErrorCalendarInvalidAttributeValue,
		// Token: 0x040053F4 RID: 21492
		ErrorCalendarInvalidDayForTimeChangePattern,
		// Token: 0x040053F5 RID: 21493
		ErrorCalendarInvalidDayForWeeklyRecurrence,
		// Token: 0x040053F6 RID: 21494
		ErrorCalendarInvalidPropertyState,
		// Token: 0x040053F7 RID: 21495
		ErrorCalendarInvalidPropertyValue,
		// Token: 0x040053F8 RID: 21496
		ErrorCalendarInvalidRecurrence,
		// Token: 0x040053F9 RID: 21497
		ErrorCalendarInvalidTimeZone,
		// Token: 0x040053FA RID: 21498
		ErrorCalendarIsDelegatedForAccept,
		// Token: 0x040053FB RID: 21499
		ErrorCalendarIsDelegatedForDecline,
		// Token: 0x040053FC RID: 21500
		ErrorCalendarIsDelegatedForRemove,
		// Token: 0x040053FD RID: 21501
		ErrorCalendarIsDelegatedForTentative,
		// Token: 0x040053FE RID: 21502
		ErrorCalendarIsNotOrganizer,
		// Token: 0x040053FF RID: 21503
		ErrorCalendarIsOrganizerForAccept,
		// Token: 0x04005400 RID: 21504
		ErrorCalendarIsOrganizerForDecline,
		// Token: 0x04005401 RID: 21505
		ErrorCalendarIsOrganizerForRemove,
		// Token: 0x04005402 RID: 21506
		ErrorCalendarIsOrganizerForTentative,
		// Token: 0x04005403 RID: 21507
		ErrorCalendarOccurrenceIndexIsOutOfRecurrenceRange,
		// Token: 0x04005404 RID: 21508
		ErrorCalendarOccurrenceIsDeletedFromRecurrence,
		// Token: 0x04005405 RID: 21509
		ErrorCalendarOutOfRange,
		// Token: 0x04005406 RID: 21510
		ErrorCalendarMeetingRequestIsOutOfDate,
		// Token: 0x04005407 RID: 21511
		ErrorCalendarViewRangeTooBig,
		// Token: 0x04005408 RID: 21512
		ErrorCannotCreateCalendarItemInNonCalendarFolder,
		// Token: 0x04005409 RID: 21513
		ErrorCannotCreateContactInNonContactFolder,
		// Token: 0x0400540A RID: 21514
		ErrorCannotCreatePostItemInNonMailFolder,
		// Token: 0x0400540B RID: 21515
		ErrorCannotCreateTaskInNonTaskFolder,
		// Token: 0x0400540C RID: 21516
		ErrorCannotDeleteObject,
		// Token: 0x0400540D RID: 21517
		ErrorCannotOpenFileAttachment,
		// Token: 0x0400540E RID: 21518
		ErrorCannotDeleteTaskOccurrence,
		// Token: 0x0400540F RID: 21519
		ErrorCannotSetCalendarPermissionOnNonCalendarFolder,
		// Token: 0x04005410 RID: 21520
		ErrorCannotSetNonCalendarPermissionOnCalendarFolder,
		// Token: 0x04005411 RID: 21521
		ErrorCannotSetPermissionUnknownEntries,
		// Token: 0x04005412 RID: 21522
		ErrorCannotUseFolderIdForItemId,
		// Token: 0x04005413 RID: 21523
		ErrorCannotUseItemIdForFolderId,
		// Token: 0x04005414 RID: 21524
		ErrorChangeKeyRequired,
		// Token: 0x04005415 RID: 21525
		ErrorChangeKeyRequiredForWriteOperations,
		// Token: 0x04005416 RID: 21526
		ErrorConnectionFailed,
		// Token: 0x04005417 RID: 21527
		ErrorContentConversionFailed,
		// Token: 0x04005418 RID: 21528
		ErrorCorruptData,
		// Token: 0x04005419 RID: 21529
		ErrorCreateItemAccessDenied,
		// Token: 0x0400541A RID: 21530
		ErrorCreateManagedFolderPartialCompletion,
		// Token: 0x0400541B RID: 21531
		ErrorCreateSubfolderAccessDenied,
		// Token: 0x0400541C RID: 21532
		ErrorCrossMailboxMoveCopy,
		// Token: 0x0400541D RID: 21533
		ErrorDataSizeLimitExceeded,
		// Token: 0x0400541E RID: 21534
		ErrorDataSourceOperation,
		// Token: 0x0400541F RID: 21535
		ErrorDelegateAlreadyExists,
		// Token: 0x04005420 RID: 21536
		ErrorDelegateCannotAddOwner,
		// Token: 0x04005421 RID: 21537
		ErrorDelegateMissingConfiguration,
		// Token: 0x04005422 RID: 21538
		ErrorDelegateNoUser,
		// Token: 0x04005423 RID: 21539
		ErrorDelegateValidationFailed,
		// Token: 0x04005424 RID: 21540
		ErrorDeleteDistinguishedFolder,
		// Token: 0x04005425 RID: 21541
		ErrorDeleteItemsFailed,
		// Token: 0x04005426 RID: 21542
		ErrorDistinguishedUserNotSupported,
		// Token: 0x04005427 RID: 21543
		ErrorDuplicateInputFolderNames,
		// Token: 0x04005428 RID: 21544
		ErrorDuplicateUserIdsSpecified,
		// Token: 0x04005429 RID: 21545
		ErrorEmailAddressMismatch,
		// Token: 0x0400542A RID: 21546
		ErrorEventNotFound,
		// Token: 0x0400542B RID: 21547
		ErrorExpiredSubscription,
		// Token: 0x0400542C RID: 21548
		ErrorFolderCorrupt,
		// Token: 0x0400542D RID: 21549
		ErrorFolderNotFound,
		// Token: 0x0400542E RID: 21550
		ErrorFolderPropertRequestFailed,
		// Token: 0x0400542F RID: 21551
		ErrorFolderSave,
		// Token: 0x04005430 RID: 21552
		ErrorFolderSaveFailed,
		// Token: 0x04005431 RID: 21553
		ErrorFolderSavePropertyError,
		// Token: 0x04005432 RID: 21554
		ErrorFolderExists,
		// Token: 0x04005433 RID: 21555
		ErrorFreeBusyGenerationFailed,
		// Token: 0x04005434 RID: 21556
		ErrorGetServerSecurityDescriptorFailed,
		// Token: 0x04005435 RID: 21557
		ErrorImpersonateUserDenied,
		// Token: 0x04005436 RID: 21558
		ErrorImpersonationDenied,
		// Token: 0x04005437 RID: 21559
		ErrorImpersonationFailed,
		// Token: 0x04005438 RID: 21560
		ErrorIncorrectSchemaVersion,
		// Token: 0x04005439 RID: 21561
		ErrorIncorrectUpdatePropertyCount,
		// Token: 0x0400543A RID: 21562
		ErrorIndividualMailboxLimitReached,
		// Token: 0x0400543B RID: 21563
		ErrorInsufficientResources,
		// Token: 0x0400543C RID: 21564
		ErrorInternalServerError,
		// Token: 0x0400543D RID: 21565
		ErrorInternalServerTransientError,
		// Token: 0x0400543E RID: 21566
		ErrorInvalidAccessLevel,
		// Token: 0x0400543F RID: 21567
		ErrorInvalidAttachmentId,
		// Token: 0x04005440 RID: 21568
		ErrorInvalidAttachmentSubfilter,
		// Token: 0x04005441 RID: 21569
		ErrorInvalidAttachmentSubfilterTextFilter,
		// Token: 0x04005442 RID: 21570
		ErrorInvalidAuthorizationContext,
		// Token: 0x04005443 RID: 21571
		ErrorInvalidChangeKey,
		// Token: 0x04005444 RID: 21572
		ErrorInvalidClientSecurityContext,
		// Token: 0x04005445 RID: 21573
		ErrorInvalidCompleteDate,
		// Token: 0x04005446 RID: 21574
		ErrorInvalidCrossForestCredentials,
		// Token: 0x04005447 RID: 21575
		ErrorInvalidDelegatePermission,
		// Token: 0x04005448 RID: 21576
		ErrorInvalidDelegateUserId,
		// Token: 0x04005449 RID: 21577
		ErrorInvalidExcludesRestriction,
		// Token: 0x0400544A RID: 21578
		ErrorInvalidExpressionTypeForSubFilter,
		// Token: 0x0400544B RID: 21579
		ErrorInvalidExtendedProperty,
		// Token: 0x0400544C RID: 21580
		ErrorInvalidExtendedPropertyValue,
		// Token: 0x0400544D RID: 21581
		ErrorInvalidFolderId,
		// Token: 0x0400544E RID: 21582
		ErrorInvalidFolderTypeForOperation,
		// Token: 0x0400544F RID: 21583
		ErrorInvalidFractionalPagingParameters,
		// Token: 0x04005450 RID: 21584
		ErrorInvalidFreeBusyViewType,
		// Token: 0x04005451 RID: 21585
		ErrorInvalidId,
		// Token: 0x04005452 RID: 21586
		ErrorInvalidIdEmpty,
		// Token: 0x04005453 RID: 21587
		ErrorInvalidIdMalformed,
		// Token: 0x04005454 RID: 21588
		ErrorInvalidIdMalformedEwsLegacyIdFormat,
		// Token: 0x04005455 RID: 21589
		ErrorInvalidIdMonikerTooLong,
		// Token: 0x04005456 RID: 21590
		ErrorInvalidIdNotAnItemAttachmentId,
		// Token: 0x04005457 RID: 21591
		ErrorInvalidIdReturnedByResolveNames,
		// Token: 0x04005458 RID: 21592
		ErrorInvalidIdStoreObjectIdTooLong,
		// Token: 0x04005459 RID: 21593
		ErrorInvalidIdTooManyAttachmentLevels,
		// Token: 0x0400545A RID: 21594
		ErrorInvalidIdXml,
		// Token: 0x0400545B RID: 21595
		ErrorInvalidIndexedPagingParameters,
		// Token: 0x0400545C RID: 21596
		ErrorInvalidInternetHeaderChildNodes,
		// Token: 0x0400545D RID: 21597
		ErrorInvalidItemForOperationCreateItemAttachment,
		// Token: 0x0400545E RID: 21598
		ErrorInvalidItemForOperationCreateItem,
		// Token: 0x0400545F RID: 21599
		ErrorInvalidItemForOperationAcceptItem,
		// Token: 0x04005460 RID: 21600
		ErrorInvalidItemForOperationDeclineItem,
		// Token: 0x04005461 RID: 21601
		ErrorInvalidItemForOperationCancelItem,
		// Token: 0x04005462 RID: 21602
		ErrorInvalidItemForOperationExpandDL,
		// Token: 0x04005463 RID: 21603
		ErrorInvalidItemForOperationRemoveItem,
		// Token: 0x04005464 RID: 21604
		ErrorInvalidItemForOperationSendItem,
		// Token: 0x04005465 RID: 21605
		ErrorInvalidItemForOperationTentative,
		// Token: 0x04005466 RID: 21606
		ErrorInvalidManagedFolderProperty,
		// Token: 0x04005467 RID: 21607
		ErrorInvalidManagedFolderQuota,
		// Token: 0x04005468 RID: 21608
		ErrorInvalidManagedFolderSize,
		// Token: 0x04005469 RID: 21609
		ErrorInvalidMergedFreeBusyInterval,
		// Token: 0x0400546A RID: 21610
		ErrorInvalidNameForNameResolution,
		// Token: 0x0400546B RID: 21611
		ErrorInvalidOperation,
		// Token: 0x0400546C RID: 21612
		ErrorInvalidNetworkServiceContext,
		// Token: 0x0400546D RID: 21613
		ErrorInvalidOofParameter,
		// Token: 0x0400546E RID: 21614
		ErrorInvalidPagingMaxRows,
		// Token: 0x0400546F RID: 21615
		ErrorInvalidParentFolder,
		// Token: 0x04005470 RID: 21616
		ErrorInvalidPercentCompleteValue,
		// Token: 0x04005471 RID: 21617
		ErrorInvalidPermissionSettings,
		// Token: 0x04005472 RID: 21618
		ErrorInvalidUserInfo,
		// Token: 0x04005473 RID: 21619
		ErrorInvalidPropertyAppend,
		// Token: 0x04005474 RID: 21620
		ErrorInvalidPropertyDelete,
		// Token: 0x04005475 RID: 21621
		ErrorInvalidPropertyForExists,
		// Token: 0x04005476 RID: 21622
		ErrorInvalidPropertyForOperation,
		// Token: 0x04005477 RID: 21623
		ErrorInvalidPropertyRequest,
		// Token: 0x04005478 RID: 21624
		ErrorInvalidPropertySet,
		// Token: 0x04005479 RID: 21625
		ErrorInvalidPropertyUpdateSentMessage,
		// Token: 0x0400547A RID: 21626
		ErrorInvalidProxySecurityContext,
		// Token: 0x0400547B RID: 21627
		ErrorInvalidPullSubscriptionId,
		// Token: 0x0400547C RID: 21628
		ErrorInvalidPushSubscriptionUrl,
		// Token: 0x0400547D RID: 21629
		ErrorInvalidRecipients,
		// Token: 0x0400547E RID: 21630
		ErrorInvalidRecipientSubfilter,
		// Token: 0x0400547F RID: 21631
		ErrorInvalidRecipientSubfilterComparison,
		// Token: 0x04005480 RID: 21632
		ErrorInvalidRecipientSubfilterOrder,
		// Token: 0x04005481 RID: 21633
		ErrorInvalidRecipientSubfilterTextFilter,
		// Token: 0x04005482 RID: 21634
		ErrorInvalidReferenceItem,
		// Token: 0x04005483 RID: 21635
		ErrorInvalidRequest,
		// Token: 0x04005484 RID: 21636
		ErrorInvalidRestriction,
		// Token: 0x04005485 RID: 21637
		ErrorInvalidRoutingType,
		// Token: 0x04005486 RID: 21638
		ErrorInvalidScheduledOofDuration,
		// Token: 0x04005487 RID: 21639
		ErrorInvalidSecurityDescriptor,
		// Token: 0x04005488 RID: 21640
		ErrorInvalidSendItemSaveSettings,
		// Token: 0x04005489 RID: 21641
		ErrorInvalidSerializedAccessToken,
		// Token: 0x0400548A RID: 21642
		ErrorInvalidServerVersion,
		// Token: 0x0400548B RID: 21643
		ErrorInvalidSid,
		// Token: 0x0400548C RID: 21644
		ErrorInvalidSmtpAddress,
		// Token: 0x0400548D RID: 21645
		ErrorInvalidSubfilterType,
		// Token: 0x0400548E RID: 21646
		ErrorInvalidSubfilterTypeNotAttendeeType,
		// Token: 0x0400548F RID: 21647
		ErrorInvalidSubfilterTypeNotRecipientType,
		// Token: 0x04005490 RID: 21648
		ErrorInvalidSubscription,
		// Token: 0x04005491 RID: 21649
		ErrorInvalidSubscriptionRequest,
		// Token: 0x04005492 RID: 21650
		ErrorInvalidSyncStateData,
		// Token: 0x04005493 RID: 21651
		ErrorInvalidTimeInterval,
		// Token: 0x04005494 RID: 21652
		ErrorInvalidUserOofSettings,
		// Token: 0x04005495 RID: 21653
		ErrorInvalidUserPrincipalName,
		// Token: 0x04005496 RID: 21654
		ErrorInvalidUserSid,
		// Token: 0x04005497 RID: 21655
		ErrorInvalidUserSidMissingUPN,
		// Token: 0x04005498 RID: 21656
		ErrorInvalidValueForProperty,
		// Token: 0x04005499 RID: 21657
		ErrorInvalidWatermark,
		// Token: 0x0400549A RID: 21658
		ErrorIrresolvableConflict,
		// Token: 0x0400549B RID: 21659
		ErrorItemCorrupt,
		// Token: 0x0400549C RID: 21660
		ErrorItemNotFound,
		// Token: 0x0400549D RID: 21661
		ErrorItemPropertyRequestFailed,
		// Token: 0x0400549E RID: 21662
		ErrorItemSave,
		// Token: 0x0400549F RID: 21663
		ErrorItemSavePropertyError,
		// Token: 0x040054A0 RID: 21664
		ErrorLegacyMailboxFreeBusyViewTypeNotMerged,
		// Token: 0x040054A1 RID: 21665
		ErrorLocalServerObjectNotFound,
		// Token: 0x040054A2 RID: 21666
		ErrorLogonAsNetworkServiceFailed,
		// Token: 0x040054A3 RID: 21667
		ErrorMailboxConfiguration,
		// Token: 0x040054A4 RID: 21668
		ErrorMailboxDataArrayEmpty,
		// Token: 0x040054A5 RID: 21669
		ErrorMailboxDataArrayTooBig,
		// Token: 0x040054A6 RID: 21670
		ErrorMailboxLogonFailed,
		// Token: 0x040054A7 RID: 21671
		ErrorMailboxMoveInProgress,
		// Token: 0x040054A8 RID: 21672
		ErrorMailboxStoreUnavailable,
		// Token: 0x040054A9 RID: 21673
		ErrorMailRecipientNotFound,
		// Token: 0x040054AA RID: 21674
		ErrorManagedFolderAlreadyExists,
		// Token: 0x040054AB RID: 21675
		ErrorManagedFolderNotFound,
		// Token: 0x040054AC RID: 21676
		ErrorManagedFoldersRootFailure,
		// Token: 0x040054AD RID: 21677
		ErrorMeetingSuggestionGenerationFailed,
		// Token: 0x040054AE RID: 21678
		ErrorMessageDispositionRequired,
		// Token: 0x040054AF RID: 21679
		ErrorMessageSizeExceeded,
		// Token: 0x040054B0 RID: 21680
		ErrorMimeContentConversionFailed,
		// Token: 0x040054B1 RID: 21681
		ErrorMimeContentInvalid,
		// Token: 0x040054B2 RID: 21682
		ErrorMimeContentInvalidBase64String,
		// Token: 0x040054B3 RID: 21683
		ErrorMissingArgument,
		// Token: 0x040054B4 RID: 21684
		ErrorMissingEmailAddress,
		// Token: 0x040054B5 RID: 21685
		ErrorMissingEmailAddressForManagedFolder,
		// Token: 0x040054B6 RID: 21686
		ErrorMissingInformationEmailAddress,
		// Token: 0x040054B7 RID: 21687
		ErrorMissingInformationReferenceItemId,
		// Token: 0x040054B8 RID: 21688
		ErrorMissingItemForCreateItemAttachment,
		// Token: 0x040054B9 RID: 21689
		ErrorMissingManagedFolderId,
		// Token: 0x040054BA RID: 21690
		ErrorMissingRecipients,
		// Token: 0x040054BB RID: 21691
		ErrorMissingUserIdInformation,
		// Token: 0x040054BC RID: 21692
		ErrorMoreThanOneAccessModeSpecified,
		// Token: 0x040054BD RID: 21693
		ErrorMoveCopyFailed,
		// Token: 0x040054BE RID: 21694
		ErrorMoveDistinguishedFolder,
		// Token: 0x040054BF RID: 21695
		ErrorNameResolutionMultipleResults,
		// Token: 0x040054C0 RID: 21696
		ErrorNameResolutionNoMailbox,
		// Token: 0x040054C1 RID: 21697
		ErrorNameResolutionNoResults,
		// Token: 0x040054C2 RID: 21698
		ErrorNoCalendar,
		// Token: 0x040054C3 RID: 21699
		ErrorNoDestinationCASDueToKerberosRequirements,
		// Token: 0x040054C4 RID: 21700
		ErrorNoDestinationCASDueToSSLRequirements,
		// Token: 0x040054C5 RID: 21701
		ErrorNoDestinationCASDueToVersionMismatch,
		// Token: 0x040054C6 RID: 21702
		ErrorNoFolderClassOverride,
		// Token: 0x040054C7 RID: 21703
		ErrorNoFreeBusyAccess,
		// Token: 0x040054C8 RID: 21704
		ErrorNonExistentMailbox,
		// Token: 0x040054C9 RID: 21705
		ErrorNonPrimarySmtpAddress,
		// Token: 0x040054CA RID: 21706
		ErrorNoPropertyTagForCustomProperties,
		// Token: 0x040054CB RID: 21707
		ErrorNoPublicFolderReplicaAvailable,
		// Token: 0x040054CC RID: 21708
		ErrorNoRespondingCASInDestinationSite,
		// Token: 0x040054CD RID: 21709
		ErrorNotDelegate,
		// Token: 0x040054CE RID: 21710
		ErrorNotEnoughMemory,
		// Token: 0x040054CF RID: 21711
		ErrorObjectTypeChanged,
		// Token: 0x040054D0 RID: 21712
		ErrorOccurrenceCrossingBoundary,
		// Token: 0x040054D1 RID: 21713
		ErrorOccurrenceTimeSpanTooBig,
		// Token: 0x040054D2 RID: 21714
		ErrorOperationNotAllowedWithPublicFolderRoot,
		// Token: 0x040054D3 RID: 21715
		ErrorParentFolderIdRequired,
		// Token: 0x040054D4 RID: 21716
		ErrorParentFolderNotFound,
		// Token: 0x040054D5 RID: 21717
		ErrorPasswordChangeRequired,
		// Token: 0x040054D6 RID: 21718
		ErrorPasswordExpired,
		// Token: 0x040054D7 RID: 21719
		ErrorPropertyUpdate,
		// Token: 0x040054D8 RID: 21720
		ErrorPropertyValidationFailure,
		// Token: 0x040054D9 RID: 21721
		ErrorProxiedSubscriptionCallFailure,
		// Token: 0x040054DA RID: 21722
		ErrorProxyCallFailed,
		// Token: 0x040054DB RID: 21723
		ErrorProxyGroupSidLimitExceeded,
		// Token: 0x040054DC RID: 21724
		ErrorProxyRequestNotAllowed,
		// Token: 0x040054DD RID: 21725
		ErrorProxyRequestProcessingFailed,
		// Token: 0x040054DE RID: 21726
		ErrorProxyTokenExpired,
		// Token: 0x040054DF RID: 21727
		ErrorPublicFolderRequestProcessingFailed,
		// Token: 0x040054E0 RID: 21728
		ErrorPublicFolderServerNotFound,
		// Token: 0x040054E1 RID: 21729
		ErrorQueryFilterTooLong,
		// Token: 0x040054E2 RID: 21730
		ErrorQuotaExceeded,
		// Token: 0x040054E3 RID: 21731
		ErrorReadEventsFailed,
		// Token: 0x040054E4 RID: 21732
		ErrorReadReceiptNotPending,
		// Token: 0x040054E5 RID: 21733
		ErrorRecurrenceEndDateTooBig,
		// Token: 0x040054E6 RID: 21734
		ErrorRecurrenceHasNoOccurrence,
		// Token: 0x040054E7 RID: 21735
		ErrorRemoveDelegatesFailed,
		// Token: 0x040054E8 RID: 21736
		ErrorRequestAborted,
		// Token: 0x040054E9 RID: 21737
		ErrorRequestStreamTooBig,
		// Token: 0x040054EA RID: 21738
		ErrorRequiredPropertyMissing,
		// Token: 0x040054EB RID: 21739
		ErrorResolveNamesInvalidFolderType,
		// Token: 0x040054EC RID: 21740
		ErrorResolveNamesOnlyOneContactsFolderAllowed,
		// Token: 0x040054ED RID: 21741
		ErrorResponseSchemaValidation,
		// Token: 0x040054EE RID: 21742
		ErrorRestrictionTooLong,
		// Token: 0x040054EF RID: 21743
		ErrorRestrictionTooComplex,
		// Token: 0x040054F0 RID: 21744
		ErrorResultSetTooBig,
		// Token: 0x040054F1 RID: 21745
		ErrorInvalidExchangeImpersonationHeaderData,
		// Token: 0x040054F2 RID: 21746
		ErrorSavedItemFolderNotFound,
		// Token: 0x040054F3 RID: 21747
		ErrorSchemaValidation,
		// Token: 0x040054F4 RID: 21748
		ErrorSearchFolderNotInitialized,
		// Token: 0x040054F5 RID: 21749
		ErrorSendAsDenied,
		// Token: 0x040054F6 RID: 21750
		ErrorSendMeetingCancellationsRequired,
		// Token: 0x040054F7 RID: 21751
		ErrorSendMeetingInvitationsOrCancellationsRequired,
		// Token: 0x040054F8 RID: 21752
		ErrorSendMeetingInvitationsRequired,
		// Token: 0x040054F9 RID: 21753
		ErrorSentMeetingRequestUpdate,
		// Token: 0x040054FA RID: 21754
		ErrorSentTaskRequestUpdate,
		// Token: 0x040054FB RID: 21755
		ErrorServerBusy,
		// Token: 0x040054FC RID: 21756
		ErrorServiceDiscoveryFailed,
		// Token: 0x040054FD RID: 21757
		ErrorStaleObject,
		// Token: 0x040054FE RID: 21758
		ErrorSubscriptionAccessDenied,
		// Token: 0x040054FF RID: 21759
		ErrorSubscriptionDelegateAccessNotSupported,
		// Token: 0x04005500 RID: 21760
		ErrorSubscriptionNotFound,
		// Token: 0x04005501 RID: 21761
		ErrorSyncFolderNotFound,
		// Token: 0x04005502 RID: 21762
		ErrorTimeIntervalTooBig,
		// Token: 0x04005503 RID: 21763
		ErrorTimeoutExpired,
		// Token: 0x04005504 RID: 21764
		ErrorToFolderNotFound,
		// Token: 0x04005505 RID: 21765
		ErrorTokenSerializationDenied,
		// Token: 0x04005506 RID: 21766
		ErrorUpdatePropertyMismatch,
		// Token: 0x04005507 RID: 21767
		ErrorUnableToGetUserOofSettings,
		// Token: 0x04005508 RID: 21768
		ErrorUnsupportedSubFilter,
		// Token: 0x04005509 RID: 21769
		ErrorUnsupportedCulture,
		// Token: 0x0400550A RID: 21770
		ErrorUnsupportedMapiPropertyType,
		// Token: 0x0400550B RID: 21771
		ErrorUnsupportedMimeConversion,
		// Token: 0x0400550C RID: 21772
		ErrorUnsupportedPathForQuery,
		// Token: 0x0400550D RID: 21773
		ErrorUnsupportedPathForSortGroup,
		// Token: 0x0400550E RID: 21774
		ErrorUnsupportedPropertyDefinition,
		// Token: 0x0400550F RID: 21775
		ErrorUnsupportedQueryFilter,
		// Token: 0x04005510 RID: 21776
		ErrorUnsupportedRecurrence,
		// Token: 0x04005511 RID: 21777
		ErrorUnsupportedTypeForConversion,
		// Token: 0x04005512 RID: 21778
		ErrorUpdateDelegatesFailed,
		// Token: 0x04005513 RID: 21779
		ErrorVoiceMailNotImplemented,
		// Token: 0x04005514 RID: 21780
		ErrorVirusDetected,
		// Token: 0x04005515 RID: 21781
		ErrorVirusMessageDeleted,
		// Token: 0x04005516 RID: 21782
		ErrorWebRequestInInvalidState,
		// Token: 0x04005517 RID: 21783
		ErrorWin32InteropError,
		// Token: 0x04005518 RID: 21784
		ErrorWorkingHoursSaveFailed,
		// Token: 0x04005519 RID: 21785
		ErrorWorkingHoursXmlMalformed
	}
}
