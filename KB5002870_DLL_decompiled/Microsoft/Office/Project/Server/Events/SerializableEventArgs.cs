using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.Events;

[Serializable]
[XmlInclude(typeof(ActivityUpgradedEventArgs))]
[XmlInclude(typeof(ActivityUpgradingEventArgs))]
[XmlInclude(typeof(AdSyncERPSynchronizedEventArgs))]
[XmlInclude(typeof(AdSyncERPSynchronizingEventArgs))]
[XmlInclude(typeof(AdSyncGroupSynchronizedEventArgs))]
[XmlInclude(typeof(AdSyncGroupSynchronizingEventArgs))]
[XmlInclude(typeof(AdSyncGroupsSynchronizedEventArgs))]
[XmlInclude(typeof(AdSyncGroupsSynchronizingEventArgs))]
[XmlInclude(typeof(AdminDeletePostEventArgs))]
[XmlInclude(typeof(AdminDeletePreEventArgs))]
[XmlInclude(typeof(AdminPostEventArgs))]
[XmlInclude(typeof(AssignmentWorkDataSetPostEventArgs))]
[XmlInclude(typeof(AssignmentWorkDataSetPreEventArgs))]
[XmlInclude(typeof(CalendarCheckInPostEventArgs))]
[XmlInclude(typeof(CalendarCheckInPreEventArgs))]
[XmlInclude(typeof(CalendarCheckOutPostEventArgs))]
[XmlInclude(typeof(CalendarCheckOutPreEventArgs))]
[XmlInclude(typeof(CalendarDeletePostEventArgs))]
[XmlInclude(typeof(CalendarDeletePreEventArgs))]
[XmlInclude(typeof(CalendarPostEventArgs))]
[XmlInclude(typeof(CalendarPreEventArgs))]
[XmlInclude(typeof(CategoryCreatePostEventArgs))]
[XmlInclude(typeof(CategoryCreatePreEventArgs))]
[XmlInclude(typeof(CategoryDeletePostEventArgs))]
[XmlInclude(typeof(CategoryDeletePreEventArgs))]
[XmlInclude(typeof(CategorySetPostEventArgs))]
[XmlInclude(typeof(CategorySetPreEventArgs))]
[XmlInclude(typeof(CompletedPostEventArgs))]
[XmlInclude(typeof(CubeAdminPostCubeBuildEventArgs))]
[XmlInclude(typeof(CubeAdminPostCubeProcessEventArgs))]
[XmlInclude(typeof(CubeAdminPreCubeBuildEventArgs))]
[XmlInclude(typeof(CustomFieldsCheckInPostEventArgs))]
[XmlInclude(typeof(CustomFieldsCheckInPreEventArgs))]
[XmlInclude(typeof(CustomFieldsCheckOutPostEventArgs))]
[XmlInclude(typeof(CustomFieldsCheckOutPreEventArgs))]
[XmlInclude(typeof(CustomFieldsDeletePostEventArgs))]
[XmlInclude(typeof(CustomFieldsDeletePreEventArgs))]
[XmlInclude(typeof(CustomFieldsPostEventArgs))]
[XmlInclude(typeof(CustomFieldsPreEventArgs))]
[XmlInclude(typeof(GroupCreatePostEventArgs))]
[XmlInclude(typeof(GroupCreatePreEventArgs))]
[XmlInclude(typeof(GroupDeletePostEventArgs))]
[XmlInclude(typeof(GroupDeletePreEventArgs))]
[XmlInclude(typeof(GroupSetPostEventArgs))]
[XmlInclude(typeof(GroupSetPreEventArgs))]
[XmlInclude(typeof(LineClassPostUpdateEventArgs))]
[XmlInclude(typeof(LineClassPreUpdateEventArgs))]
[XmlInclude(typeof(LookupTableCheckInPostEventArgs))]
[XmlInclude(typeof(LookupTableCheckInPreEventArgs))]
[XmlInclude(typeof(LookupTableCheckOutPostEventArgs))]
[XmlInclude(typeof(LookupTableCheckOutPreEventArgs))]
[XmlInclude(typeof(LookupTableDeletePostEventArgs))]
[XmlInclude(typeof(LookupTableDeletePreEventArgs))]
[XmlInclude(typeof(LookupTablePostEventArgs))]
[XmlInclude(typeof(LookupTablePreEventArgs))]
[XmlInclude(typeof(NotificationsPostSendEventArgs))]
[XmlInclude(typeof(NotificationsPreSendEventArgs))]
[XmlInclude(typeof(OptimizerSolutionCommittedArgs))]
[XmlInclude(typeof(OrganizationalPermissionsPostUpdateEventArgs))]
[XmlInclude(typeof(OrganizationalPermissionsPreUpdateEventArgs))]
[XmlInclude(typeof(PostEventArgs))]
[XmlInclude(typeof(PreEventArgs))]
[XmlInclude(typeof(ProjectCategoryCreatePostEventArgs))]
[XmlInclude(typeof(ProjectCategoryCreatePreEventArgs))]
[XmlInclude(typeof(ProjectCategoryDeletePostEventArgs))]
[XmlInclude(typeof(ProjectCategoryDeletePreEventArgs))]
[XmlInclude(typeof(ProjectCategorySetPostEventArgs))]
[XmlInclude(typeof(ProjectCategorySetPreEventArgs))]
[XmlInclude(typeof(ProjectPostEntitiesDeletedEventArgs))]
[XmlInclude(typeof(ProjectPostEventArgs))]
[XmlInclude(typeof(ProjectPostPublishEventArgs))]
[XmlInclude(typeof(ProjectPostSummaryPublishEventArgs))]
[XmlInclude(typeof(ProjectPostUpdatedEventArgs))]
[XmlInclude(typeof(ProjectPreEntitiesDeletingEventArgs))]
[XmlInclude(typeof(ProjectPreEventArgs))]
[XmlInclude(typeof(ProjectPrePublishEventArgs))]
[XmlInclude(typeof(ProjectPreSummaryPublishEventArgs))]
[XmlInclude(typeof(ProjectTypeChangedPostEventArgs))]
[XmlInclude(typeof(ProjectTypeChangingEventArgs))]
[XmlInclude(typeof(ReportingPeriodPostUpdateEventArgs))]
[XmlInclude(typeof(ReportingPeriodPreUpdateEventArgs))]
[XmlInclude(typeof(ReportingPostCommittedSolutionDecisionChangedEventArgs))]
[XmlInclude(typeof(ReportingPostCustomFieldChangedEventArgs))]
[XmlInclude(typeof(ReportingPostCustomFieldCreatedEventArgs))]
[XmlInclude(typeof(ReportingPostCustomFieldDeletedEventArgs))]
[XmlInclude(typeof(ReportingPostEnterpriseProjectTypeChangedEventArgs))]
[XmlInclude(typeof(ReportingPostFiscalPeriodChangedEventArgs))]
[XmlInclude(typeof(ReportingPostFiscalPeriodDeletedEventArgs))]
[XmlInclude(typeof(ReportingPostLookupTableChangedEventArgs))]
[XmlInclude(typeof(ReportingPostLookupTableCreatedEventArgs))]
[XmlInclude(typeof(ReportingPostLookupTableDeletedEventArgs))]
[XmlInclude(typeof(ReportingPostProjectChangedEventArgs))]
[XmlInclude(typeof(ReportingPostProjectCreatedEventArgs))]
[XmlInclude(typeof(ReportingPostProjectDeletedEventArgs))]
[XmlInclude(typeof(ReportingPostProjectWorkflowInformationChangedEventArgs))]
[XmlInclude(typeof(ReportingPostProjectWorkspaceChangedEventArgs))]
[XmlInclude(typeof(ReportingPostProjectWorkspaceCreatedEventArgs))]
[XmlInclude(typeof(ReportingPostProjectWorkspaceDeletedEventArgs))]
[XmlInclude(typeof(ReportingPostResourceCapacitiesChangedEventArgs))]
[XmlInclude(typeof(ReportingPostResourceCapacityTimeRangeChangedEventArgs))]
[XmlInclude(typeof(ReportingPostResourceChangedEventArgs))]
[XmlInclude(typeof(ReportingPostResourceCreatedEventArgs))]
[XmlInclude(typeof(ReportingPostResourceDeletedEventArgs))]
[XmlInclude(typeof(ReportingPostTimesheetAdjustedEventArgs))]
[XmlInclude(typeof(ReportingPostTimesheetClassChangedEventArgs))]
[XmlInclude(typeof(ReportingPostTimesheetDeletedEventArgs))]
[XmlInclude(typeof(ReportingPostTimesheetPeriodChangedEventArgs))]
[XmlInclude(typeof(ReportingPostTimesheetPeriodCreatedEventArgs))]
[XmlInclude(typeof(ReportingPostTimesheetPeriodDeletedEventArgs))]
[XmlInclude(typeof(ReportingPostTimesheetProjectAggregatedEventArgs))]
[XmlInclude(typeof(ReportingPostTimesheetSavedEventArgs))]
[XmlInclude(typeof(ReportingPostTimesheetStatusChangedEventArgs))]
[XmlInclude(typeof(ReportingPostUserViewChangedEventArgs))]
[XmlInclude(typeof(ReportingPostWorkflowPhaseChangedEventArgs))]
[XmlInclude(typeof(ReportingPostWorkflowStageChangedEventArgs))]
[XmlInclude(typeof(ResUIDToDistinguishedNamePostEventArgs))]
[XmlInclude(typeof(ResourceActivatePostEventArgs))]
[XmlInclude(typeof(ResourceActivatePreEventArgs))]
[XmlInclude(typeof(ResourceAuthorizationPostEventArgs))]
[XmlInclude(typeof(ResourceAuthorizationPreEventArgs))]
[XmlInclude(typeof(ResourceCheckInPostEventArgs))]
[XmlInclude(typeof(ResourceCheckInPreEventArgs))]
[XmlInclude(typeof(ResourceCheckOutPostEventArgs))]
[XmlInclude(typeof(ResourceCheckOutPreEventArgs))]
[XmlInclude(typeof(ResourceCreatePostEventArgs))]
[XmlInclude(typeof(ResourceCreatePreEventArgs))]
[XmlInclude(typeof(ResourceDeactivatePostEventArgs))]
[XmlInclude(typeof(ResourceDeactivatePreEventArgs))]
[XmlInclude(typeof(ResourceDeletePostEventArgs))]
[XmlInclude(typeof(ResourceDeletePreEventArgs))]
[XmlInclude(typeof(ResourcePlanPublishedEventArgs))]
[XmlInclude(typeof(ResourcePlanPublishingEventArgs))]
[XmlInclude(typeof(ResourceUpdatePostEventArgs))]
[XmlInclude(typeof(ResourceUpdatePreEventArgs))]
[XmlInclude(typeof(RulesPostCopyEventArgs))]
[XmlInclude(typeof(RulesPostCreateEventArgs))]
[XmlInclude(typeof(RulesPostDeleteEventArgs))]
[XmlInclude(typeof(RulesPostProcessEventArgs))]
[XmlInclude(typeof(RulesPreCopyEventArgs))]
[XmlInclude(typeof(RulesPreCreateEventArgs))]
[XmlInclude(typeof(RulesPreDeleteEventArgs))]
[XmlInclude(typeof(RulesPreProcessEventArgs))]
[XmlInclude(typeof(StageEnteredPostEventArgs))]
[XmlInclude(typeof(StartedPostEventArgs))]
[XmlInclude(typeof(StatusCreateTaskPostEventArgs))]
[XmlInclude(typeof(StatusCreateTaskPreEventArgs))]
[XmlInclude(typeof(StatusDelegateTaskPostEventArgs))]
[XmlInclude(typeof(StatusDelegateTaskPreEventArgs))]
[XmlInclude(typeof(StatusDeleteHistoryPostEventArgs))]
[XmlInclude(typeof(StatusDeleteHistoryPreEventArgs))]
[XmlInclude(typeof(StatusDeleteTaskPostEventArgs))]
[XmlInclude(typeof(StatusDeleteTaskPreEventArgs))]
[XmlInclude(typeof(StatusReportPostDeleteEventArgs))]
[XmlInclude(typeof(StatusReportPreDeleteEventArgs))]
[XmlInclude(typeof(StatusReportsPostRequestCreateEventArgs))]
[XmlInclude(typeof(StatusReportsPostRequestUpdateEventArgs))]
[XmlInclude(typeof(StatusReportsPostResponseCreateEventArgs))]
[XmlInclude(typeof(StatusReportsPostResponseUpdateEventArgs))]
[XmlInclude(typeof(StatusReportsPreRequestCreateEventArgs))]
[XmlInclude(typeof(StatusReportsPreRequestUpdateEventArgs))]
[XmlInclude(typeof(StatusReportsPreResponseCreateEventArgs))]
[XmlInclude(typeof(StatusReportsPreResponseUpdateEventArgs))]
[XmlInclude(typeof(StatusSubmitPostEventArgs))]
[XmlInclude(typeof(StatusSubmitPreEventArgs))]
[XmlInclude(typeof(StatusUpdateApprovalsPostEventArgs))]
[XmlInclude(typeof(StatusUpdateApprovalsPreEventArgs))]
[XmlInclude(typeof(StatusUpdatePostEventArgs))]
[XmlInclude(typeof(StatusUpdatePreEventArgs))]
[XmlInclude(typeof(StatusingPostApplyEventArgs))]
[XmlInclude(typeof(StatusingPostEventArgs))]
[XmlInclude(typeof(StatusingPreApplyEventArgs))]
[XmlInclude(typeof(StatusingPreEventArgs))]
[XmlInclude(typeof(SyncedProjectEnterpriseEntitiesEventArgs))]
[XmlInclude(typeof(SyncingProjectEnterpriseEntitiesEventArgs))]
[XmlInclude(typeof(TemplateCreatePostEventArgs))]
[XmlInclude(typeof(TemplateCreatePreEventArgs))]
[XmlInclude(typeof(TemplateDeletePostEventArgs))]
[XmlInclude(typeof(TemplateDeletePreEventArgs))]
[XmlInclude(typeof(TemplateSetPostEventArgs))]
[XmlInclude(typeof(TemplateSetPreEventArgs))]
[XmlInclude(typeof(TimesheetLinePostApproveEventArgs))]
[XmlInclude(typeof(TimesheetLinePreApproveEventArgs))]
[XmlInclude(typeof(TimesheetPostEventArgs))]
[XmlInclude(typeof(TimesheetPreCreateEventArgs))]
[XmlInclude(typeof(TimesheetPreDeleteEventArgs))]
[XmlInclude(typeof(TimesheetPreRecallEventArgs))]
[XmlInclude(typeof(TimesheetPreReviewEventArgs))]
[XmlInclude(typeof(TimesheetPreSubmitEventArgs))]
[XmlInclude(typeof(TimesheetPreUpdateEventArgs))]
[XmlInclude(typeof(UpdatedPwaProjectEventArgs))]
[XmlInclude(typeof(UpdatedScheduledProjectEventArgs))]
[XmlInclude(typeof(UpdatingPwaProjectEventArgs))]
[XmlInclude(typeof(UpdatingScheduledProjectEventArgs))]
[XmlInclude(typeof(UserDelegationActivatePostEventArgs))]
[XmlInclude(typeof(UserDelegationActivatePreEventArgs))]
[XmlInclude(typeof(UserDelegationCreatePostEventArgs))]
[XmlInclude(typeof(UserDelegationCreatePreEventArgs))]
[XmlInclude(typeof(UserDelegationDeactivatePostEventArgs))]
[XmlInclude(typeof(UserDelegationDeactivatePreEventArgs))]
[XmlInclude(typeof(UserDelegationDeletePostEventArgs))]
[XmlInclude(typeof(UserDelegationDeletePreEventArgs))]
[XmlInclude(typeof(UserDelegationUpdatePostEventArgs))]
[XmlInclude(typeof(UserDelegationUpdatePreEventArgs))]
[XmlInclude(typeof(UserEventArgs))]
[XmlInclude(typeof(UserPreEventArgs))]
[XmlInclude(typeof(WorkflowRunningEventArgs))]
[XmlInclude(typeof(WssWorkspaceAddressDeletedEventArgs))]
[XmlInclude(typeof(WssWorkspaceAddressDeletingEventArgs))]
[XmlInclude(typeof(WssWorkspaceAddressUpdatedEventArgs))]
[XmlInclude(typeof(WssWorkspaceAddressUpdatingEventArgs))]
[XmlInclude(typeof(WssWorkspaceCreatedEventArgs))]
[XmlInclude(typeof(WssWorkspaceCreatingEventArgs))]
public abstract class SerializableEventArgs : EventArgs
{
	internal static Type[] ExpectedTypes = new Type[255]
	{
		typeof(int),
		typeof(object[]),
		typeof(Guid),
		typeof(string),
		typeof(Guid[]),
		typeof(bool),
		typeof(DataSet),
		typeof(System.Version),
		typeof(int[]),
		typeof(DateTime),
		typeof(bool),
		typeof(Dictionary<Guid, string>),
		typeof(Enum),
		typeof(EqualityComparer<Guid>).Assembly.GetType("System.Collections.Generic.GenericEqualityComparer`1[[System.Guid]]"),
		typeof(KeyValuePair<Guid, string>),
		typeof(ActivityUpgradedEventArgs),
		typeof(ActivityUpgradingEventArgs),
		typeof(AdminDeletePostEventArgs),
		typeof(AdminDeletePreEventArgs),
		typeof(AdminPostEventArgs),
		typeof(AdSyncERPSynchronizedEventArgs),
		typeof(AdSyncERPSynchronizingEventArgs),
		typeof(AdSyncGroupsSynchronizedEventArgs),
		typeof(AdSyncGroupsSynchronizingEventArgs),
		typeof(AdSyncGroupSynchronizedEventArgs),
		typeof(AdSyncGroupSynchronizingEventArgs),
		typeof(AssignmentWorkDataSetPostEventArgs),
		typeof(AssignmentWorkDataSetPreEventArgs),
		typeof(CalendarCheckInPostEventArgs),
		typeof(CalendarCheckInPreEventArgs),
		typeof(CalendarCheckOutPostEventArgs),
		typeof(CalendarCheckOutPreEventArgs),
		typeof(CalendarDeletePostEventArgs),
		typeof(CalendarDeletePreEventArgs),
		typeof(CalendarPostEventArgs),
		typeof(CalendarPreEventArgs),
		typeof(CategoryCreatePostEventArgs),
		typeof(CategoryCreatePreEventArgs),
		typeof(CategoryDeletePostEventArgs),
		typeof(CategoryDeletePreEventArgs),
		typeof(CategorySetPostEventArgs),
		typeof(CategorySetPreEventArgs),
		typeof(CompletedPostEventArgs),
		typeof(CubeAdminPostCubeBuildEventArgs),
		typeof(CubeAdminPostCubeProcessEventArgs),
		typeof(CubeAdminPreCubeBuildEventArgs),
		typeof(CustomFieldsCheckInPostEventArgs),
		typeof(CustomFieldsCheckInPreEventArgs),
		typeof(CustomFieldsCheckOutPostEventArgs),
		typeof(CustomFieldsCheckOutPreEventArgs),
		typeof(CustomFieldsDeletePostEventArgs),
		typeof(CustomFieldsDeletePreEventArgs),
		typeof(CustomFieldsPostEventArgs),
		typeof(CustomFieldsPreEventArgs),
		typeof(GroupCreatePreEventArgs),
		typeof(GroupCreatePostEventArgs),
		typeof(GroupDeletePostEventArgs),
		typeof(GroupDeletePreEventArgs),
		typeof(GroupSetPostEventArgs),
		typeof(GroupSetPreEventArgs),
		typeof(LineClassPostUpdateEventArgs),
		typeof(LineClassPreUpdateEventArgs),
		typeof(LookupTableCheckInPostEventArgs),
		typeof(LookupTableCheckInPreEventArgs),
		typeof(LookupTableCheckOutPostEventArgs),
		typeof(LookupTableCheckOutPreEventArgs),
		typeof(LookupTableDeletePostEventArgs),
		typeof(LookupTableDeletePreEventArgs),
		typeof(LookupTablePostEventArgs),
		typeof(LookupTablePreEventArgs),
		typeof(NotificationsPostSendEventArgs),
		typeof(NotificationsPreSendEventArgs),
		typeof(OptimizerSolutionCommittedArgs),
		typeof(PostEventArgs),
		typeof(PreEventArgs),
		typeof(ProjectCategoryCreatePostEventArgs),
		typeof(ProjectCategoryCreatePreEventArgs),
		typeof(ProjectCategoryDeletePostEventArgs),
		typeof(ProjectCategoryDeletePreEventArgs),
		typeof(ProjectCategorySetPostEventArgs),
		typeof(ProjectCategorySetPreEventArgs),
		typeof(ProjectPostEntitiesDeletedEventArgs),
		typeof(ProjectPostEventArgs),
		typeof(ProjectPostPublishEventArgs),
		typeof(ProjectPostSummaryPublishEventArgs),
		typeof(ProjectPostUpdatedEventArgs),
		typeof(ProjectPreEntitiesDeletingEventArgs),
		typeof(ProjectPreEventArgs),
		typeof(ProjectPrePublishEventArgs),
		typeof(ProjectPreSummaryPublishEventArgs),
		typeof(ProjectTypeChangedPostEventArgs),
		typeof(ProjectTypeChangingEventArgs),
		typeof(ReportingPeriodPostUpdateEventArgs),
		typeof(ReportingPeriodPreUpdateEventArgs),
		typeof(ReportingPostCommittedSolutionDecisionChangedEventArgs),
		typeof(ReportingPostCustomFieldChangedEventArgs),
		typeof(ReportingPostCustomFieldCreatedEventArgs),
		typeof(ReportingPostCustomFieldDeletedEventArgs),
		typeof(ReportingPostEnterpriseProjectTypeChangedEventArgs),
		typeof(ReportingPostFiscalPeriodChangedEventArgs),
		typeof(ReportingPostFiscalPeriodDeletedEventArgs),
		typeof(ReportingPostLookupTableChangedEventArgs),
		typeof(ReportingPostLookupTableCreatedEventArgs),
		typeof(ReportingPostLookupTableDeletedEventArgs),
		typeof(ReportingPostProjectChangedEventArgs),
		typeof(ReportingPostProjectCreatedEventArgs),
		typeof(ReportingPostProjectDeletedEventArgs),
		typeof(ReportingPostProjectWorkflowInformationChangedEventArgs),
		typeof(ReportingPostProjectWorkspaceChangedEventArgs),
		typeof(ReportingPostProjectWorkspaceCreatedEventArgs),
		typeof(ReportingPostProjectWorkspaceDeletedEventArgs),
		typeof(ReportingPostResourceCapacitiesChangedEventArgs),
		typeof(ReportingPostResourceCapacityTimeRangeChangedEventArgs),
		typeof(ReportingPostResourceChangedEventArgs),
		typeof(ReportingPostResourceCreatedEventArgs),
		typeof(ReportingPostResourceDeletedEventArgs),
		typeof(ReportingPostTimesheetAdjustedEventArgs),
		typeof(ReportingPostTimesheetClassChangedEventArgs),
		typeof(ReportingPostTimesheetDeletedEventArgs),
		typeof(ReportingPostTimesheetPeriodChangedEventArgs),
		typeof(ReportingPostTimesheetPeriodCreatedEventArgs),
		typeof(ReportingPostTimesheetPeriodDeletedEventArgs),
		typeof(ReportingPostTimesheetProjectAggregatedEventArgs),
		typeof(ReportingPostTimesheetSavedEventArgs),
		typeof(ReportingPostTimesheetStatusChangedEventArgs),
		typeof(ReportingPostUserViewChangedEventArgs),
		typeof(ReportingPostWorkflowPhaseChangedEventArgs),
		typeof(ReportingPostWorkflowStageChangedEventArgs),
		typeof(ResourceActivatePostEventArgs),
		typeof(ResourceActivatePreEventArgs),
		typeof(ResourceAuthorizationPostEventArgs),
		typeof(ResourceAuthorizationPreEventArgs),
		typeof(ResourceCheckInPostEventArgs),
		typeof(ResourceCheckInPreEventArgs),
		typeof(ResourceCheckOutPostEventArgs),
		typeof(ResourceCheckOutPreEventArgs),
		typeof(ResourceCreatePostEventArgs),
		typeof(ResourceCreatePreEventArgs),
		typeof(ResourceDeactivatePostEventArgs),
		typeof(ResourceDeactivatePreEventArgs),
		typeof(ResourceDeletePostEventArgs),
		typeof(ResourceDeletePreEventArgs),
		typeof(ResourcePlanPublishedEventArgs),
		typeof(ResourcePlanPublishingEventArgs),
		typeof(ResourceUpdatePostEventArgs),
		typeof(ResourceUpdatePreEventArgs),
		typeof(ResUIDToDistinguishedNamePostEventArgs),
		typeof(RulesPostCopyEventArgs),
		typeof(RulesPostCreateEventArgs),
		typeof(RulesPostDeleteEventArgs),
		typeof(RulesPostProcessEventArgs),
		typeof(RulesPreCopyEventArgs),
		typeof(RulesPreCreateEventArgs),
		typeof(RulesPreDeleteEventArgs),
		typeof(RulesPreProcessEventArgs),
		typeof(StageEnteredPostEventArgs),
		typeof(StartedPostEventArgs),
		typeof(StatusCreateTaskPostEventArgs),
		typeof(StatusCreateTaskPreEventArgs),
		typeof(StatusDelegateTaskPostEventArgs),
		typeof(StatusDelegateTaskPreEventArgs),
		typeof(StatusDeleteHistoryPostEventArgs),
		typeof(StatusDeleteHistoryPreEventArgs),
		typeof(StatusDeleteTaskPostEventArgs),
		typeof(StatusDeleteTaskPreEventArgs),
		typeof(StatusingPostApplyEventArgs),
		typeof(StatusingPostEventArgs),
		typeof(StatusingPreApplyEventArgs),
		typeof(StatusingPreEventArgs),
		typeof(StatusReportPostDeleteEventArgs),
		typeof(StatusReportPreDeleteEventArgs),
		typeof(StatusReportsPostRequestCreateEventArgs),
		typeof(StatusReportsPostRequestUpdateEventArgs),
		typeof(StatusReportsPostResponseCreateEventArgs),
		typeof(StatusReportsPostResponseUpdateEventArgs),
		typeof(StatusReportsPreRequestCreateEventArgs),
		typeof(StatusReportsPreRequestUpdateEventArgs),
		typeof(StatusReportsPreResponseCreateEventArgs),
		typeof(StatusReportsPreResponseUpdateEventArgs),
		typeof(StatusSubmitPostEventArgs),
		typeof(StatusSubmitPreEventArgs),
		typeof(StatusUpdateApprovalsPostEventArgs),
		typeof(StatusUpdateApprovalsPreEventArgs),
		typeof(StatusUpdatePostEventArgs),
		typeof(StatusUpdatePreEventArgs),
		typeof(SyncedProjectEnterpriseEntitiesEventArgs),
		typeof(SyncingProjectEnterpriseEntitiesEventArgs),
		typeof(TemplateCreatePostEventArgs),
		typeof(TemplateCreatePreEventArgs),
		typeof(TemplateDeletePostEventArgs),
		typeof(TemplateDeletePreEventArgs),
		typeof(TemplateSetPostEventArgs),
		typeof(TemplateSetPreEventArgs),
		typeof(TimesheetLinePostApproveEventArgs),
		typeof(TimesheetLinePreApproveEventArgs),
		typeof(TimesheetPostEventArgs),
		typeof(TimesheetPreCreateEventArgs),
		typeof(TimesheetPreDeleteEventArgs),
		typeof(TimesheetPreRecallEventArgs),
		typeof(TimesheetPreReviewEventArgs),
		typeof(TimesheetPreSubmitEventArgs),
		typeof(TimesheetPreUpdateEventArgs),
		typeof(UpdatedPwaProjectEventArgs),
		typeof(UpdatedScheduledProjectEventArgs),
		typeof(UpdatingPwaProjectEventArgs),
		typeof(UpdatingScheduledProjectEventArgs),
		typeof(UserDelegationActivatePostEventArgs),
		typeof(UserDelegationActivatePreEventArgs),
		typeof(UserDelegationCreatePostEventArgs),
		typeof(UserDelegationCreatePreEventArgs),
		typeof(UserDelegationDeactivatePostEventArgs),
		typeof(UserDelegationDeactivatePreEventArgs),
		typeof(UserDelegationDeletePostEventArgs),
		typeof(UserDelegationDeletePreEventArgs),
		typeof(UserDelegationUpdatePostEventArgs),
		typeof(UserDelegationUpdatePreEventArgs),
		typeof(UserEventArgs),
		typeof(UserPreEventArgs),
		typeof(WorkflowRunningEventArgs),
		typeof(WssWorkspaceAddressDeletedEventArgs),
		typeof(WssWorkspaceAddressDeletingEventArgs),
		typeof(WssWorkspaceAddressUpdatedEventArgs),
		typeof(WssWorkspaceAddressUpdatingEventArgs),
		typeof(WssWorkspaceCreatedEventArgs),
		typeof(WssWorkspaceCreatingEventArgs),
		typeof(UserDelegationDataSet),
		typeof(Collection<UserDelegationInfo>),
		typeof(List<UserDelegationInfo>),
		typeof(UserDelegationInfo),
		typeof(ProjectUpdatesDataSet[]),
		typeof(ProjectUpdatesDataSet),
		typeof(SWPUpdateDataSet),
		typeof(TimesheetEnum.PreloadType),
		typeof(TimesheetDataSet),
		typeof(SecurityCategoriesDataSet),
		typeof(CustomFieldDataSet),
		typeof(ResourceDataSet),
		typeof(SecurityGroupsDataSet),
		typeof(TimesheetLineClassDataSet),
		typeof(LookupTableMultiLangDataSet),
		typeof(SecurityProjectCategoriesDataSet),
		typeof(ProjectDataSet),
		typeof(TimePeriodDataSet),
		typeof(ReportingCustomFieldMetadataDataSet),
		typeof(TimesheetEnum.LineClassType),
		typeof(TimesheetEnum.PeriodState),
		typeof(TimesheetEnum.Status),
		typeof(RulesDataSet),
		typeof(DelegationDataSet),
		typeof(StatusReportsDataSet),
		typeof(StatusApprovalDataSet),
		typeof(SecurityTemplatesDataSet),
		typeof(TimesheetEnum.Action),
		typeof(SecurityOrganizationalPermissionsDataSet),
		typeof(ResourceAuthorizationDataSet)
	};

	internal byte[] SerializedEventData
	{
		get
		{
			FieldInfo[] array = FieldsToBeSerialized();
			if (array != null && array.Length > 0)
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					binaryFormatter.Serialize(memoryStream, array.Select((FieldInfo info) => info.GetValue(this)).ToArray());
					memoryStream.Flush();
					return memoryStream.GetBuffer();
				}
			}
			return null;
		}
		set
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Expected O, but got Unknown
			if (value == null || value.Length <= 0)
			{
				return;
			}
			using MemoryStream serializationStream = new MemoryStream(value);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			string text = "Class: SerializableEventArgs Method: SerializedEventData";
			SPValidatingBinder binder = new SPValidatingBinder((IEnumerable<Type>)ExpectedTypes, true, true, text);
			binaryFormatter.Binder = (SerializationBinder)(object)binder;
			if (binaryFormatter.SurrogateSelector != null)
			{
				string text2 = "Found unexpected surogate selector for binary deserialization";
				ULS.SendTraceTag(540160928u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Unexpected, text2);
				throw new InvalidOperationException(text2);
			}
			binaryFormatter.SurrogateSelector = (ISurrogateSelector)new DataSetSurrogateSelector(XmlValidator.Default);
			object[] array = binaryFormatter.Deserialize(serializationStream) as object[];
			FieldInfo[] array2 = FieldsToBeSerialized();
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].SetValue(this, array[i]);
			}
		}
	}

	private FieldInfo[] FieldsToBeSerialized()
	{
		return (from info in AllPrivateInstanceEventArgFields()
			where !IsCustomAttributePresent(info, typeof(XmlSerializedFieldAttribute))
			orderby info.Name
			select info).Distinct().ToArray();
	}

	private bool IsCustomAttributePresent(FieldInfo info, Type attributeType)
	{
		object[] customAttributes = info.GetCustomAttributes(attributeType, inherit: true);
		if (customAttributes != null)
		{
			return customAttributes.Length > 0;
		}
		return false;
	}

	private IEnumerable<FieldInfo> AllPrivateInstanceEventArgFields()
	{
		Type current = GetType();
		while (current != null && current != typeof(SerializableEventArgs))
		{
			try
			{
				FieldInfo[] fields = current.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.NonPublic);
				for (int i = 0; i < fields.Length; i++)
				{
					yield return fields[i];
				}
			}
			finally
			{
			}
			current = current.BaseType;
		}
	}

	internal byte[] BinarySerialize()
	{
		using MemoryStream memoryStream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(memoryStream, this);
		memoryStream.Flush();
		return memoryStream.GetBuffer();
	}

	internal static SerializableEventArgs BinaryDeserialize(byte[] serialized)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		using MemoryStream serializationStream = new MemoryStream(serialized);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		string text = "Class: SerializableEventArgs Method: BinaryDeserialize";
		SPValidatingBinder binder = new SPValidatingBinder((IEnumerable<Type>)ExpectedTypes, true, true, text);
		binaryFormatter.Binder = (SerializationBinder)(object)binder;
		if (binaryFormatter.SurrogateSelector != null)
		{
			string text2 = "Found unexpected surogate selector for binary deserialization";
			ULS.SendTraceTag(540148888u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Unexpected, text2);
			throw new InvalidOperationException(text2);
		}
		binaryFormatter.SurrogateSelector = (ISurrogateSelector)new DataSetSurrogateSelector(XmlValidator.Default);
		return binaryFormatter.Deserialize(serializationStream) as SerializableEventArgs;
	}
}
