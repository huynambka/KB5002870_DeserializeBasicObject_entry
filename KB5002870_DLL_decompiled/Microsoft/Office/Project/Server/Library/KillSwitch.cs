using System;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Project.Server.Library;

internal class KillSwitch
{
	private static readonly Guid AdditionalWorkflowFieldsKillSwitch = new Guid("D93CB85E-6B71-4B95-AB0A-B8EA2C04A620");

	private static readonly Guid AddOwnerUserClaimsAccountKillSwitch = new Guid("6DC9BED3-988E-4CB7-AA30-E860ABADA67E");

	private static readonly Guid AttributeBasedULSCustomerDataScrubKillSwitch = new Guid("919576F9-7FED-4A66-9EB0-7BEFC21E73DE");

	private static readonly Guid PiiScrubSqlParameterValuesKillSwitch = new Guid("7002CBC9-1B14-4A87-9D20-CA52D6A9FA9D");

	private static readonly Guid CSOMWorkflowImprovementsKillSwitch = new Guid("219064e0-6bb0-4ec8-806a-0688bddc60eb");

	private static readonly Guid WeekStartFixOnProjectCreationKillSwitch = new Guid("c77beb95-cc68-48f1-9531-69c7ebeb4c99");

	private static readonly Guid XSSSingleQuoteDoubleQuoteKillSwitch = new Guid("778f44f6-d1f5-4462-a255-ef81736b84c1");

	private static readonly Guid KeepEventServiceWarmKillswitch = new Guid("60c8af69-764a-4bf7-ab10-db8d77fe900f");

	private static readonly Guid SuspendProjectLicenseKillSwitch = new Guid("2E2F8222-285F-4A62-8DFD-EA92B0A3F618");

	private static readonly Guid SkipReprovisionPsiStaticProxyKillSwitch = new Guid("40f735c9-879d-4a33-93e0-67b608afaa5f");

	private static readonly Guid QueueStatusDataSetHashCheckKillSwitch = new Guid("c2db9385-ee4a-42a3-8602-3c65e613b179");

	private static readonly Guid RemoveUserNameLoggingKillSwitch = new Guid("52B97E07-4F83-4BD5-81A8-DD724651D4A2");

	private static readonly Guid CalendarExceptionOccurrenceCountLoggingKillSwitch = new Guid("c5f8505d-b6a8-4fe1-b269-ac218e14a7e0");

	private static readonly Guid LogProjectPublishMessagesKillSwitch = new Guid("EDFB43BC-70F7-4917-8C88-95E5BC35F95A");

	private static readonly Guid LogProjectPublishBatchRequestsKillSwitch = new Guid("8C2EC553-4A5B-445C-9607-91689C75F3F8");

	private static readonly Guid ProjectSiteUrlEncodeKillSwitch = new Guid("3F894797-9499-4D6C-9410-F876DBE6A704");

	private static readonly Guid ForceSetNonTimePhasedResourceDataKillSwitch = new Guid("e947fe58-a3ea-4f58-b859-a300acc93d9f");

	private static readonly Guid CapacityPlanningHideInactiveTasksKillSwitch = new Guid("168d1ac7-01b2-4900-86ca-55e42f9426e9");

	private static readonly Guid EngagementsKeepDeletedResourceUidKillSwitch = new Guid("4215AD02-89B6-4C3A-9015-B4313071B087");

	private static readonly Guid AssingmentActualWorkNullCheckKillSwitch = new Guid("728a6261-6c78-45cc-bded-91ef874cf6e1");

	private static readonly Guid PublishSkipDeletedSubProjectKillSwitch = new Guid("8c735477-428c-4f96-8538-5805f3d18211");

	private static readonly Guid SupressDuplicateSecurityCategoryErrorKillSwitch = new Guid("3729bfda-ad19-4ba2-8fde-48efc9e2ad5e");

	private static readonly Guid CapacityPlanningShowCompleteTSDataKillSwitch = new Guid("e4fa8c77-1278-48c2-840b-26f50117fba1");

	private static readonly Guid FixSubProjectTypeOnMasterDeleteKillSwitch = new Guid("fd7ca260-585a-4a93-a079-f7f5d99879f0");

	private static readonly Guid FixWSSReferenceInReportingSchemaKillSwitch = new Guid("9877a855-f4f2-4cad-abda-99e5ba8cfaf5");

	private static readonly Guid SkipOpenProjectTemplatePermissionCheckKillSwitch = new Guid("5093d9d8-98e1-4fb7-8626-8a189c638591");

	private static readonly Guid SubProjListPopulateCalcServiceKillSwitch = new Guid("eaabb325-ade7-4c06-876f-5d7e47d422db");

	private static readonly Guid BackfillNullOwnerWssItems = new Guid("810518f0-5a4e-4a63-9eda-223742e9e8c5");

	private static readonly Guid SetCFValueFromLocalLT = new Guid("eded5d07-12c9-44b2-b7ec-1c96fe1dd451");

	private static readonly Guid ComparisonHandleNonNumericValuesKillSwitch = new Guid("473ff237-ac68-4112-a107-5dcc8ab5466b");

	private static readonly Guid FocusResetKillSwitch = new Guid("b33aa8ed-5841-492e-b516-4def76dec2f2");

	private static readonly Guid ProjectReaderPermissionKillSwitch = new Guid("2d751ce0-a496-43b5-af0e-b0a385e204dc");

	private static readonly Guid CSOMSkipRequiredCFValidationForResources = new Guid("3abfdfcc-af72-49ef-aaa7-5596e5ea0e13");

	private static readonly Guid ImportSitesUrlEncodeKillSwitch = new Guid("af9f9a78-3beb-4361-9f10-1d0c1de70c5e");

	private static readonly Guid XSSPdpTitleKillSwitch = new Guid("209d28b2-2768-451c-ba7c-44eb9136f843");

	private static readonly Guid EnterpriseProjectTypeSiteTemplateKillSwitch = new Guid("BB2C5794-AD76-459F-9760-F52D2CC95F05");

	private static readonly Guid CustomFieldSelectiveRestoreKillSwitch = new Guid("6afed73d-3f4d-4fe9-b89b-b4f9b84e4d1c");

	private static readonly Guid PDPRoutingNoLockKillSwitch = new Guid("b63587df-720d-4232-b9d7-17574adad8b1");

	private static readonly Guid ApprovalHistoryManagerOnlyKillSwitch = new Guid("5f1a203f-3b88-46d2-af82-a8f86a4d464b");

	private static readonly Guid CompletedWorkflowErrorKillSwitch = new Guid("d5ba3c02-4edf-428b-b07b-206ab6bdd685");

	private static readonly Guid draftProjectsInCSOMKillSwitch = new Guid("093cb261-a0fb-401b-a9d1-b7741a87c5a9");

	private static readonly Guid readTemplatesFromDraftInCSOMKillSwitch = new Guid("11a12dcf-99ef-438b-af54-2421eb08659d");

	private static readonly Guid GetProjCalendarPropertiesWithEngagementKillSwitch = new Guid("A6BA988F-EE78-488D-AD46-B112510D67BD");

	private static readonly Guid BackendContainersArchiveRestore = new Guid("cc287b34-299a-4e87-a403-0bbc021dc8de");

	private static readonly Guid ProjectNeedsTaskSyncKillSwitch = new Guid("1ac059f9-7449-43ae-a3cb-3e337f4b8fab");

	public static readonly Guid DeliverableListKillSwitch = new Guid("13821ebe-d7f3-413d-8a5c-a1b9cfd4fd50");

	private static readonly Guid AuthUserByAccountStatsKillSwitch = new Guid("f4b3ccc9-0a40-416b-9c76-a7d3404f85db");

	private static readonly Guid PublishAssignmentsSubmittedDeletesKillSwitch = new Guid("e20e68c8-c6d5-4527-b34c-373be2f870a8");

	private static readonly Guid XmlReaderKillSwitch = new Guid("0d84a3c1-d755-4b67-8664-db0913c18095");

	private static readonly Guid RefactorUpdateSRAIntoSeparateQueueJobKillSwitch = new Guid("ea20103d-2f5b-4ff5-a342-4d2884c4edbb");

	internal static bool AdditionalWorkflowFieldsKillSwitch_IsActivated => SPKillSwitch.IsActivated(AdditionalWorkflowFieldsKillSwitch, "9/22/2017", "ProjectServer_AdditionalWorkflowFields");

	internal static bool AddOwnerUserClaimsAccountKillSwitch_IsActivated => SPKillSwitch.IsActivated(AddOwnerUserClaimsAccountKillSwitch, "3/19/2018", "ProjectServer_AddOwnerUserClaimsAccount");

	internal static bool AttributeBasedULSCustomerDataScrubKillSwitch_IsActivated => SPKillSwitch.IsActivated(AttributeBasedULSCustomerDataScrubKillSwitch, "3/9/2018", "ProjectServer_AttributeBasedULSCustomerDataScrub");

	internal static bool PiiScrubSqlParameterValuesKillSwitch_IsActivated => SPKillSwitch.IsActivated(PiiScrubSqlParameterValuesKillSwitch, "3/13/2018", "ProjectServer_PiiScrubSqlParameterValues");

	internal static bool CSOMWorkflowImprovementsKillSwitch_IsActivated => SPKillSwitch.IsActivated(CSOMWorkflowImprovementsKillSwitch, "9/25/2017", "ProjectServer_CSOMWorkflowImprovements");

	internal static bool WeekStartFixOnProjectCreationKillSwitch_IsActivated => SPKillSwitch.IsActivated(WeekStartFixOnProjectCreationKillSwitch, "2/05/2018", "ProjectServer_WeekStartFixOnProjectCreation");

	internal static bool XSSSingleQuoteDoubleQuoteKillSwitch_IsActivated => SPKillSwitch.IsActivated(XSSSingleQuoteDoubleQuoteKillSwitch, "1/12/2018", "ProjectServer_XSSSingleQuoteDoubleQuote");

	internal static bool PublishSkipDeletedSubProjectKillSwitch_IsActivated => SPKillSwitch.IsActivated(PublishSkipDeletedSubProjectKillSwitch, "4/9/2018", "ProjectServer_PublishSkipDeletedSubProject");

	internal static bool SkipOpenProjectTemplatePermissionCheckKillSwitch_IsActivated => SPKillSwitch.IsActivated(SkipOpenProjectTemplatePermissionCheckKillSwitch, "5/1/2018", "ProjectServer_SkipOpenProjectTemplatePermissionCheck");

	internal static bool KeepEventServiceWarmKillswitch_IsActivated => SPKillSwitch.IsActivated(KeepEventServiceWarmKillswitch, "1/23/2018", "ProjectServer_KeepEventServiceWarmKillswitch");

	internal static bool SuspendProjectLicenseKillSwitch_IsActivated => SPKillSwitch.IsActivated(SuspendProjectLicenseKillSwitch, "12/05/2017", "ProjectServer_ReactOnSuspendProjectLicense");

	internal static bool FixWSSReferenceInReportingSchemaKillSwitch_IsActivated => SPKillSwitch.IsActivated(FixWSSReferenceInReportingSchemaKillSwitch, "4/20/2018", "ProjectServer_FixWSSReferenceInReportingSchema");

	internal static bool SkipReprovisionPsiStaticProxyKillSwitch_IsActivated => SPKillSwitch.IsActivated(SkipReprovisionPsiStaticProxyKillSwitch, "03/16/2017", "ProjectServer_SkipReprovisionPsiStaticProxy");

	internal static bool QueueStatusDataSetHashCheckKillSwitch_IsActivated => SPKillSwitch.IsActivated(QueueStatusDataSetHashCheckKillSwitch, "2/8/2018", "ProjectServer_QueueStatusDataSetHashCheck");

	internal static bool RemoveUserNameLoggingKillSwitch_IsActivated => SPKillSwitch.IsActivated(RemoveUserNameLoggingKillSwitch, "2/6/2018", "ProjectServer_RemoveUserNameLogging");

	internal static bool CalendarExceptionOccurrenceCountLoggingKillSwitch_IsActivated => SPKillSwitch.IsActivated(CalendarExceptionOccurrenceCountLoggingKillSwitch, "2/1/2018", "ProjectServer_CalendarExceptionOccurrenceCountLoggingKillSwitch");

	internal static bool LogProjectPublishMessagesKillSwitch_IsActivated => SPKillSwitch.IsActivated(LogProjectPublishMessagesKillSwitch, "1/25/2018", "ProjectServer_LogProjectPublishMessages");

	internal static bool LogProjectPublishBatchRequestsKillSwitch_IsActivated => SPKillSwitch.IsActivated(LogProjectPublishBatchRequestsKillSwitch, "1/25/2018", "ProjectServer_LogProjectPublishBatchRequests");

	internal static bool UsePCSWorkerInitializeKillSwitch_IsActivated => SPKillSwitch.IsActivated(new Guid("82F88625-70DA-E711-80E1-00155DE9FA01"), "01/04/2018", "ProjectServer_UsePCSWorkerInitialize");

	internal static bool GetProjectOwnerNameAndGuidKillSwitch_IsActivated => SPKillSwitch.IsActivated(new Guid("03DA0DA6-A0DA-E711-80E1-00155DE9FA01"), "01/04/2018", "ProjectServer_GetProjectOwnerNameAndGuid");

	internal static bool ProjectSiteEncodeKillSwitch_IsActivated => SPKillSwitch.IsActivated(ProjectSiteUrlEncodeKillSwitch, "2/12/2018", "ProjectServer_ProjectSiteUrlEncode");

	internal static bool GetCapacityPlanningHideInactiveTasksKillSwitch_IsActivated => SPKillSwitch.IsActivated(CapacityPlanningHideInactiveTasksKillSwitch, "2/12/2018", "ProjectServer_GetCapacityPlanningHideInactiveTasks");

	internal static bool ForceSetNonTimePhasedResourceDataKillSwitch_IsActivated => SPKillSwitch.IsActivated(ForceSetNonTimePhasedResourceDataKillSwitch, "2/15/2018", "ProjectServer_ForceSetNonTimePhasedResourceData");

	internal static bool EngagementsKeepDeletedResourceUidKillSwitch_IsActivated => SPKillSwitch.IsActivated(EngagementsKeepDeletedResourceUidKillSwitch, "2/14/2018", "ProjectServer_EngagementsKeepDeletedResourceUid");

	internal static bool AssingmentActualWorkNullCheckKillSwitch_IsActivated => SPKillSwitch.IsActivated(AssingmentActualWorkNullCheckKillSwitch, "2/23/2018", "ProjectServer_AssingmentActualWorkNullCheck");

	internal static bool HandleSaveFailuresFromApplyStatusUpdatesWithPCSKillSwitch_IsActivated => SPKillSwitch.IsActivated(new Guid("0b9b6c6d-ee81-477e-9544-05da49a14ebb"), "02/20/2018", "ProjectServer_HandleSaveFailuresFromApplyStatusUpdatesWithPCS");

	internal static bool SupressDuplicateSecurityCategoryErrorKillSwitch_IsActivated => SPKillSwitch.IsActivated(SupressDuplicateSecurityCategoryErrorKillSwitch, "2/27/2018", "ProjectServer_SupressDuplicateSecurityCategoryError");

	internal static bool CapacityPlanningShowCompleteTSDataKillSwitch_IsActivated => SPKillSwitch.IsActivated(CapacityPlanningShowCompleteTSDataKillSwitch, "3/13/2018", "ProjectServer_CapacityPlanningShowCompleteTSData");

	internal static bool FixSubProjectTypeOnMasterDeleteKillSwitch_IsActivated => SPKillSwitch.IsActivated(FixSubProjectTypeOnMasterDeleteKillSwitch, "4/5/2018", "ProjectServer_FixSubProjectTypeOnMasterDelete");

	internal static bool SubProjListPopulateCalcServiceKillSwitch_IsActivated => SPKillSwitch.IsActivated(SubProjListPopulateCalcServiceKillSwitch, "03/07/2018", "ProjectServer_SubProjListPopulateCalcServiceKillSwitch");

	internal static bool EffectiveExceptionWorkDefinitionEnumeratorInfiniteLoopFix_IsActivated => SPKillSwitch.IsActivated(new Guid("02ab22d0-0baa-432e-9e5e-61dc12aebb78"), "3/22/2018", "ProjectServer_EffectiveExceptionWorkDefinitionEnumeratorInfiniteLoopFix");

	internal static bool BackfillNullOwnerWssItems_IsActivated => SPKillSwitch.IsActivated(BackfillNullOwnerWssItems, "3/30/2018", "ProjectServer_BackfillNullOwnerWssItems");

	internal static bool SetCFValueFromLocalLT_IsActivated => SPKillSwitch.IsActivated(SetCFValueFromLocalLT, "07/07/2018", "ProjectServer_SetCFValueFromLocalLT");

	internal static bool ComparisonHandleNonNumericValuesKillSwitch_IsActivated => SPKillSwitch.IsActivated(ComparisonHandleNonNumericValuesKillSwitch, "3/30/2018", "ProjectServer_ComparisonHandleNonNumericValues");

	internal static bool FocusResetKillSwitch_IsActivated => SPKillSwitch.IsActivated(FocusResetKillSwitch, "4/10/2018", "FocusResetToButton");

	internal static bool ProjectReaderPermissionKillSwitch_IsActivated => SPKillSwitch.IsActivated(ProjectReaderPermissionKillSwitch, "3/23/2018", "ProjectServer_ProjectReaderPermission");

	internal static bool CSOMSkipRequiredCFValidationForResources_IsActivated => SPKillSwitch.IsActivated(CSOMSkipRequiredCFValidationForResources, "07/11/2018", "ProjectServer_CSOMSkipRequiredCFValidationForResources");

	internal static bool ImportSitesUrlEncodeKillSwitch_IsActivated => SPKillSwitch.IsActivated(ImportSitesUrlEncodeKillSwitch, "4/16/2018", "ProjectServer_ImportSitesUrlEncodeKillSwitch");

	internal static bool XSSPdpTitleKillSwitch_IsActivated => SPKillSwitch.IsActivated(XSSPdpTitleKillSwitch, "4/17/2018", "ProjectServer_XSSPdpTitleKillSwitch");

	internal static bool EnterpriseProjectTypeSiteTemplateKillSwitch_IsActivated => SPKillSwitch.IsActivated(EnterpriseProjectTypeSiteTemplateKillSwitch, "11/05/2019", "EnterpriseProjectDetailsType_SiteTemplate");

	internal static bool CustomFieldSelectiveRestoreKillSwitch_IsActivated => SPKillSwitch.IsActivated(CustomFieldSelectiveRestoreKillSwitch, "06/18/2018", "ProjectServer_CustomFieldSelectiveRestore");

	internal static bool PDPRoutingNoLockKillSwitch_IsActivated => SPKillSwitch.IsActivated(PDPRoutingNoLockKillSwitch, "5/10/2017", "ProjectServer_PDPRoutingNoLockKillSwitch");

	internal static bool ApprovalHistoryManagerOnlyKillSwitch_IsActivated => SPKillSwitch.IsActivated(ApprovalHistoryManagerOnlyKillSwitch, "5/16/2018", "ProjectServer_ApprovalHistoryManagerOnly");

	internal static bool CompletedWorkflowErrorKillSwitch_IsActivated => SPKillSwitch.IsActivated(CompletedWorkflowErrorKillSwitch, "2/19/2018", "ProjectServer_CompletedWorkflowError");

	internal static bool GetProjCalendarPropertiesWithEngagementKillSwitch_IsActivated => SPKillSwitch.IsActivated(GetProjCalendarPropertiesWithEngagementKillSwitch, "7/04/2018", "ProjectServer_GetProjCalendarPropertiesWithEngagement");

	internal static bool draftProjectsInCSOMKillSwitch_IsActivated => SPKillSwitch.IsActivated(draftProjectsInCSOMKillSwitch, "7/9/2018", "ProjectServer_draftProjectsInCSOMKillSwitch");

	internal static bool ReadTemplatesFromDraftInCSOMKillSwitch_IsActivated => SPKillSwitch.IsActivated(readTemplatesFromDraftInCSOMKillSwitch, "7/17/2018", "ProjectServer_readTemplatesFromDraftInCSOMKillSwitch");

	internal static bool BackendContainersArchiveRestore_IsActivated => SPKillSwitch.IsActivated(BackendContainersArchiveRestore, "7/11/2018", "ProjectServer_BackendContainersArchiveRestore");

	internal static bool ProjectNeedsTaskSyncKillSwitch_IsActivated => SPKillSwitch.IsActivated(ProjectNeedsTaskSyncKillSwitch, "7/5/2018", "ProjectServer_ProjectNeedsTaskSyncKillSwitch");

	internal static bool DeliverableListKillSwitch_IsActivated => SPKillSwitch.IsActivated(DeliverableListKillSwitch, "07/12/2018", "ProjectServer_DeliverableList");

	internal static bool AuthUserByAccountStatsKillSwitch_IsActivated => SPKillSwitch.IsActivated(AuthUserByAccountStatsKillSwitch, "7/11/2018", "Project_AuthUserByAccountStatsKillSwitch");

	internal static bool PublishAssignmentsSubmittedDeletesKillSwitch_IsActivated => SPKillSwitch.IsActivated(PublishAssignmentsSubmittedDeletesKillSwitch, "7/10/2018", "Project_PublishAssignmentsSubmittedDeletesKillSwitch");

	internal static bool XmlReaderKillSwitch_IsActivated => SPKillSwitch.IsActivated(XmlReaderKillSwitch, "7/10/2018", "ProjectServer_XmlReaderKillSwitch");

	internal static bool RefactorUpdateSRAIntoSeparateQueueJobKillSwitch_IsActivated => SPKillSwitch.IsActivated(RefactorUpdateSRAIntoSeparateQueueJobKillSwitch, "7/17/2018", "ProjectServer_RefactorUpdateSRAIntoSeparateQueueJob");
}
