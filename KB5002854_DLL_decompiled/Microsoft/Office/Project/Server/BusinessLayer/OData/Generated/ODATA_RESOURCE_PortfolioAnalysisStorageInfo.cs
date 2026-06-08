using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_PortfolioAnalysisStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_PortfolioAnalysisStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_PortfolioAnalysisStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_PortfolioAnalysis", "MSP_EpmPortfolioAnalysis_UserView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_AnalysisId",
			ColumnName = "AnalysisUID"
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
		case "ODATA_RESOURCE_AnalysisId":
			sqlColumnRef = AddPropertyReference(propertyName, "AnalysisUID", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_AlternateProjectEndDateCustomFieldId":
			sqlColumnRef = AddPropertyReference(propertyName, "AlternateProjectEndDateCustomFieldUID", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_AlternateProjectEndDateCustomFieldName":
			sqlColumnRef = AddPropertyReference(propertyName, "AlternateProjectEndDateCustomFieldName", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_AlternateProjectStartDateCustomFieldId":
			sqlColumnRef = AddPropertyReference(propertyName, "AlternateProjectStartDateCustomFieldUID", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_AlternateProjectStartDateCustomFieldName":
			sqlColumnRef = AddPropertyReference(propertyName, "AlternateProjectStartDateCustomFieldName", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_AnalysisDescription":
			sqlColumnRef = AddPropertyReference(propertyName, "AnalysisDescription", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_AnalysisName":
			sqlColumnRef = AddPropertyReference(propertyName, "AnalysisName", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_AnalysisType":
			sqlColumnRef = AddPropertyReference(propertyName, "AnalysisType", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_BookingType":
			sqlColumnRef = AddPropertyReference(propertyName, "BookingType", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_CreatedByResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedByResourceUID", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_CreatedByResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedByResourceName", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_CreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedDate", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_DepartmentId":
			sqlColumnRef = AddPropertyReference(propertyName, "DepartmentUID", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_DepartmentName":
			sqlColumnRef = AddPropertyReference(propertyName, "DepartmentName", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_FilterResourcesByDepartment":
			sqlColumnRef = AddPropertyReference(propertyName, "FilterResourcesByDepartment", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_FilterResourcesByRBS":
			sqlColumnRef = AddPropertyReference(propertyName, "FilterResourcesByRBS", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_FilterResourcesByRBSValueId":
			sqlColumnRef = AddPropertyReference(propertyName, "FilterResourcesByRBSValueUID", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_FilterResourcesByRBSValueText":
			sqlColumnRef = AddPropertyReference(propertyName, "FilterResourcesByRBSValueText", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_ForcedInAliasLookupTableId":
			sqlColumnRef = AddPropertyReference(propertyName, "ForcedInAliasLookupTableUID", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_ForcedInAliasLookupTableName":
			sqlColumnRef = AddPropertyReference(propertyName, "ForcedInAliasLookupTableName", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_ForcedOutAliasLookupTableId":
			sqlColumnRef = AddPropertyReference(propertyName, "ForcedOutAliasLookupTableUID", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_ForcedOutAliasLookupTableName":
			sqlColumnRef = AddPropertyReference(propertyName, "ForcedOutAliasLookupTableName", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_HardConstraintCustomFieldId":
			sqlColumnRef = AddPropertyReference(propertyName, "HardConstraintCustomFieldUID", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_HardConstraintCustomFieldName":
			sqlColumnRef = AddPropertyReference(propertyName, "HardConstraintCustomFieldName", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_ModifiedByResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedByResourceUID", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_ModifiedByResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedByResourceName", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_ModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedDate", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_PlanningHorizonEndDate":
			sqlColumnRef = AddPropertyReference(propertyName, "PlanningHorizonEndDate", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_PlanningHorizonStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "PlanningHorizonStartDate", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_PrioritizationId":
			sqlColumnRef = AddPropertyReference(propertyName, "PrioritizationUID", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_PrioritizationName":
			sqlColumnRef = AddPropertyReference(propertyName, "PrioritizationName", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_PrioritizationType":
			sqlColumnRef = AddPropertyReference(propertyName, "PrioritizationType", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_RoleCustomFieldId":
			sqlColumnRef = AddPropertyReference(propertyName, "RoleCustomFieldUID", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_RoleCustomFieldName":
			sqlColumnRef = AddPropertyReference(propertyName, "RoleCustomFieldName", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_TimeScale":
			sqlColumnRef = AddPropertyReference(propertyName, "TimeScale", "MSP_EpmPortfolioAnalysis_UserView", null);
			break;
		case "ODATA_RESOURCE_UseAlternateProjectDatesForResourcePlans":
			sqlColumnRef = AddPropertyReference(propertyName, "UseAlternateProjectDatesForResourcePlans", "MSP_EpmPortfolioAnalysis_UserView", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AlternateProjectEndDateCustomFieldId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AlternateProjectEndDateCustomFieldName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AlternateProjectStartDateCustomFieldId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AlternateProjectStartDateCustomFieldName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AnalysisDescription", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AnalysisId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AnalysisName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AnalysisType", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BookingType", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedByResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedByResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_DepartmentId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_DepartmentName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FilterResourcesByDepartment", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FilterResourcesByRBS", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FilterResourcesByRBSValueId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FilterResourcesByRBSValueText", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ForcedInAliasLookupTableId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ForcedInAliasLookupTableName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ForcedOutAliasLookupTableId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ForcedOutAliasLookupTableName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_HardConstraintCustomFieldId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_HardConstraintCustomFieldName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedByResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedByResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PlanningHorizonEndDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PlanningHorizonStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PrioritizationId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PrioritizationName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_PrioritizationType", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_RoleCustomFieldId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_RoleCustomFieldName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimeScale", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_UseAlternateProjectDatesForResourcePlans", context.LanguageCulture), methodToExecuteForEachProperty);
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
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResource", null), BuildColumnReference("CreatedByResourceUID", "MSP_EpmPortfolioAnalysis_UserView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmPortfolioAnalysis_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_CreatedByResource", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResource", null), BuildColumnReference("ModifiedByResourceUID", "MSP_EpmPortfolioAnalysis_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioAnalysis_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_ModifiedByResource", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("PrioritizationUID", "MSP_EpmPrioritization_UserView", null), BuildColumnReference("PrioritizationUID", "MSP_EpmPortfolioAnalysis_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioAnalysis_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Prioritization", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("AnalysisUID", "MSP_EpmPortfolioAnalysisProject_UserView", null), BuildColumnReference("AnalysisUID", "MSP_EpmPortfolioAnalysis_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioAnalysis_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_AnalysisProjects", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("AnalysisUID", "MSP_EpmPortfolioCostConstraintScenario_UserView", null), BuildColumnReference("AnalysisUID", "MSP_EpmPortfolioAnalysis_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioAnalysis_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_CostConstraintScenarios", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("AnalysisUID", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null), BuildColumnReference("AnalysisUID", "MSP_EpmPortfolioAnalysis_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioAnalysis_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_ResourceConstraintScenarios", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
