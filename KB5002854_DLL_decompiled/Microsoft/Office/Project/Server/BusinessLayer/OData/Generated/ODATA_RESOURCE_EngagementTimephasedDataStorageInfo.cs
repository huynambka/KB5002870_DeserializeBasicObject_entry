using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_EngagementTimephasedDataStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_EngagementTimephasedDataStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_EngagementTimephasedDataStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_EngagementTimephasedData", "MSP_EpmEngagementByDay_UserView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_EngagementId",
			ColumnName = "EngagementUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_TimeByDay",
			ColumnName = "EngagementDate"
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
			sqlColumnRef = AddPropertyReference(propertyName, "EngagementUID", "MSP_EpmEngagementByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_TimeByDay":
			sqlColumnRef = AddPropertyReference(propertyName, "EngagementDate", "MSP_EpmEngagementByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_CommittedMaxUnits":
			sqlColumnRef = AddPropertyReference(propertyName, "CommittedUnits", "MSP_EpmEngagementByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_CommittedWork":
			sqlColumnRef = AddPropertyReference(propertyName, "CommittedWork", "MSP_EpmEngagementByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_EngagementModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "EngagementModifiedDate", "MSP_EpmEngagementByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_EngagementName":
			sqlColumnRef = AddPropertyReference(propertyName, "EngagementName", "MSP_EpmEngagementByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_ProjectId":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_EpmEngagementByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ProposedMaxUnits":
			sqlColumnRef = AddPropertyReference(propertyName, "ProposedUnits", "MSP_EpmEngagementByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_ProposedWork":
			sqlColumnRef = AddPropertyReference(propertyName, "ProposedWork", "MSP_EpmEngagementByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_ResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceUID", "MSP_EpmEngagementByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_ResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceName", "MSP_EpmResource", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CommittedMaxUnits", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CommittedWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EngagementId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EngagementModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EngagementName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProposedMaxUnits", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProposedWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimeByDay", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmEngagementByDay_UserView", null), BuildColumnReference("ResourceUID", "MSP_EpmResource", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmResource", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmResource", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmEngagementByDay_UserView", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmProject", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("EGMT_UID", "MSP_EpmEngagementRollup_UserView", null), BuildColumnReference("EngagementUID", "MSP_EpmEngagementByDay_UserView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmEngagementByDay_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Engagement", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
