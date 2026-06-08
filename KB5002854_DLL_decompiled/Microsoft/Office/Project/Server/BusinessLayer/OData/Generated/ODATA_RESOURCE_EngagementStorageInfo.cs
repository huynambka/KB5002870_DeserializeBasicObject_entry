using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_EngagementStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_EngagementStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_EngagementStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_Engagement", "MSP_EpmEngagementRollup_UserView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_EngagementId",
			ColumnName = "EGMT_UID"
		}));
	}

	public override bool TryGetColumnRef(string propertyName, out SqlColumnReferenceBase sqlColumnRef)
	{
		if (base.TryGetColumnRef(propertyName, out sqlColumnRef))
		{
			return true;
		}
		IOdataResourceManager instance = OdataResourceManager.Instance;
		switch (instance.GetResourceIdForString(propertyName, context.LanguageCulture))
		{
		case "ODATA_RESOURCE_EngagementId":
			sqlColumnRef = AddPropertyReference(propertyName, "EGMT_UID", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_CommittedFinishDate":
			sqlColumnRef = AddPropertyReference(propertyName, "COMMITTED_FINISH_DATE", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_CommittedMaxUnits":
			sqlColumnRef = AddPropertyReference(propertyName, "CommittedUnits", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_CommittedStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "COMMITTED_START_DATE", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_CommittedWork":
			sqlColumnRef = AddPropertyReference(propertyName, "CommittedWork", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_EngagementCreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "CREATED_DATE", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_EngagementModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ENGAGEMENT_MOD_DATE", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_EngagementName":
			sqlColumnRef = AddPropertyReference(propertyName, "EGMT_NAME", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_EngagementReviewedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "REVIEWED_DATE", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_EngagementStatus":
			sqlColumnRef = AddPropertyReference(propertyName, "Status", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_EngagementSubmittedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "SUBMITTED_DATE", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_ModifiedByResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "LAST_MODIFIED_BY_RES_UID", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_ModifiedByResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "LAST_MODIFIED_BY_RES_NAME", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_ProjectId":
			sqlColumnRef = AddPropertyReference(propertyName, "PROJ_UID", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "PROJ_NAME", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_ProposedFinishDate":
			sqlColumnRef = AddPropertyReference(propertyName, "PROPOSED_FINISH_DATE", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_ProposedMaxUnits":
			sqlColumnRef = AddPropertyReference(propertyName, "ProposedUnits", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_ProposedStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "PROPOSED_START_DATE", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_ProposedWork":
			sqlColumnRef = AddPropertyReference(propertyName, "ProposedWork", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_ResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "RES_UID", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_ResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "RES_NAME", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_ReviewedByResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "REVIEWER_RES_UID", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_ReviewedByResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "REVIEWER_RES_NAME", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_SubmittedByResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "SUBMITTER_RES_UID", "MSP_EpmEngagementRollup_UserView", null);
			break;
		case "ODATA_RESOURCE_SubmittedByResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "SUBMITTER_RES_NAME", "MSP_EpmEngagementRollup_UserView", null);
			break;
		default:
			sqlColumnRef = null;
			return false;
		}
		return true;
	}

	public override void ExecuteForEachProperty(Action<string, SqlColumnReferenceBase> methodToExecuteForEachProperty)
	{
		IOdataResourceManager instance = OdataResourceManager.Instance;
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CommittedFinishDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CommittedMaxUnits", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CommittedStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CommittedWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EngagementCreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EngagementId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EngagementModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EngagementName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EngagementReviewedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EngagementStatus", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EngagementSubmittedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedByResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedByResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProposedFinishDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProposedMaxUnits", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProposedStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProposedWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ReviewedByResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ReviewedByResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_SubmittedByResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_SubmittedByResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected override JoinProvider GetJoinProvider()
	{
		return JoinProvider.GetInstance();
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("EngagementUID", "MSP_EpmEngagementByDay_UserView", null), BuildColumnReference("EGMT_UID", "MSP_EpmEngagementRollup_UserView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmEngagementRollup_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_TimephasedInfo", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("EngagementUID", "MSP_EpmEngagementComments_UserView", null), BuildColumnReference("EGMT_UID", "MSP_EpmEngagementRollup_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmEngagementRollup_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Comment", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
