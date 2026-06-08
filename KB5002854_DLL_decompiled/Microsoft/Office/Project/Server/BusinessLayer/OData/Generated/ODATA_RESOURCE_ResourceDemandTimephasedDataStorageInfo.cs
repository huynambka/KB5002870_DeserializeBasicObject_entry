using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_ResourceDemandTimephasedDataStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_ResourceDemandTimephasedDataStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_ResourceDemandTimephasedDataStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_ResourceDemandTimephasedData", "MSP_EpmResourceDemandByDay_UserView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ResourceId",
			ColumnName = "ResourceUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_TimeByDay",
			ColumnName = "TimeByDay"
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
		case "ODATA_RESOURCE_ProjectId":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_EpmResourceDemandByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_ResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceUID", "MSP_EpmResourceDemandByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_TimeByDay":
			sqlColumnRef = AddPropertyReference(propertyName, "TimeByDay", "MSP_EpmResourceDemandByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_FiscalPeriodId":
			sqlColumnRef = AddPropertyReference(propertyName, "FiscalPeriodUID", "MSP_TimeByDay", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmResourceDemandByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_ResourceDemand":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceDemand", "MSP_EpmResourceDemandByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_ResourceDemandModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceDemandModifiedDate", "MSP_EpmResourceDemandByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_ResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceName", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_ResourcePlanUtilizationDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUtilizationDate", "MSP_EpmResourceDemandByDay_UserView", null);
			break;
		case "ODATA_RESOURCE_ResourcePlanUtilizationType":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUtilizationSetting", "MSP_EpmResourceDemandByDay_UserView", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceDemand", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceDemandModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourcePlanUtilizationDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourcePlanUtilizationType", context.LanguageCulture), methodToExecuteForEachProperty);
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
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResourceDemandByDay_UserView", null), BuildColumnReference("ResourceUID", "MSP_EpmResource", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmResource", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmResource", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TimeByDay", "MSP_EpmResourceDemandByDay_UserView", null), BuildColumnReference("TimeByDay", "MSP_TimeByDay", null));
		sqlJoinReference = BuildJoin("MSP_TimeByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimeByDay", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResource", null), BuildColumnReference("ResourceUID", "MSP_EpmResourceDemandByDay_UserView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmResourceDemandByDay_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Resource", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectUID", "MSP_EpmResourceDemandByDay_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmResourceDemandByDay_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0} = {1}", BuildColumnReference("TimeByDay", "MSP_EpmResourceDemandByDay_UserView", null), BuildColumnReference("TimeByDay", "MSP_TimeByDay", null));
		sqlJoinReference = BuildJoin("MSP_EpmResourceDemandByDay_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Time", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
