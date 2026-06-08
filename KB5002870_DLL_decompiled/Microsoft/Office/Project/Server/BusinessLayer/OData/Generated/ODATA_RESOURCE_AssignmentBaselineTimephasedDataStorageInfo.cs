using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_AssignmentBaselineTimephasedDataStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_AssignmentBaselineTimephasedDataStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_AssignmentBaselineTimephasedDataStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_AssignmentBaselineTimephasedData", "MSP_EpmAssignmentBaselineByDay", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_AssignmentId",
			ColumnName = "AssignmentUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_TimeByDay",
			ColumnName = "TimeByDay"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_BaselineNumber",
			ColumnName = "BaselineNumber"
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
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_EpmAssignmentBaselineByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentId":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentUID", "MSP_EpmAssignmentBaselineByDay", null);
			break;
		case "ODATA_RESOURCE_TimeByDay":
			sqlColumnRef = AddPropertyReference(propertyName, "TimeByDay", "MSP_EpmAssignmentBaselineByDay", null);
			break;
		case "ODATA_RESOURCE_BaselineNumber":
			sqlColumnRef = AddPropertyReference(propertyName, "BaselineNumber", "MSP_EpmAssignmentBaselineByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineBudgetCost":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBaselineBudgetCost", "MSP_EpmAssignmentBaselineByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineBudgetMaterialWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBaselineBudgetMaterialWork", "MSP_EpmAssignmentBaselineByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineBudgetWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBaselineBudgetWork", "MSP_EpmAssignmentBaselineByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineCost":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBaselineCost", "MSP_EpmAssignmentBaselineByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineMaterialWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBaselineMaterialWork", "MSP_EpmAssignmentBaselineByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBaselineModifiedDate", "MSP_EpmAssignmentBaselineByDay", null);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBaselineWork", "MSP_EpmAssignmentBaselineByDay", null);
			break;
		case "ODATA_RESOURCE_FiscalPeriodId":
			sqlColumnRef = AddPropertyReference(propertyName, "FiscalPeriodUID", "MSP_EpmAssignmentBaselineByDay", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceUID", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_TaskId":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskUID", "MSP_EpmAssignmentBaselineByDay", null);
			break;
		case "ODATA_RESOURCE_TaskName":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskName", "MSP_EpmTask", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBaselineBudgetCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBaselineBudgetMaterialWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBaselineBudgetWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBaselineCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBaselineMaterialWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBaselineModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBaselineWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BaselineNumber", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_FiscalPeriodId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskName", context.LanguageCulture), methodToExecuteForEachProperty);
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
		SqlConditionPart onClause = BuildOnClause("{0}={1} AND {2}={3}", BuildColumnReference("ProjectUID", "MSP_EpmAssignmentBaselineByDay", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentUID", "MSP_EpmAssignmentBaselineByDay", null), BuildColumnReference("AssignmentUID", "MSP_EpmAssignment", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmAssignment", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmAssignment", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmAssignmentBaselineByDay", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmProject", sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}={3}", BuildColumnReference("ProjectUID", "MSP_EpmAssignmentBaselineByDay", null), BuildColumnReference("ProjectUID", "MSP_EpmTask", null), BuildColumnReference("TaskUID", "MSP_EpmAssignmentBaselineByDay", null), BuildColumnReference("TaskUID", "MSP_EpmTask", null));
		sqlJoinReference = BuildJoin("MSP_EpmTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmTask", sqlJoinReference);
		onClause = BuildOnClause("{0} = {1}", BuildColumnReference("TimeByDay", "MSP_EpmAssignmentBaselineByDay", null), BuildColumnReference("TimeByDay", "MSP_TimeByDay", null));
		sqlJoinReference = BuildJoin("MSP_TimeByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_TimeByDay", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1} AND {2}={3} AND {4}={5}", BuildColumnReference("AssignmentUID", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentUID", "MSP_EpmAssignmentBaselineByDay", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignment", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignmentBaselineByDay", null), BuildColumnReference("TaskUID", "MSP_EpmAssignment", null), BuildColumnReference("TaskUID", "MSP_EpmAssignmentBaselineByDay", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmAssignmentBaselineByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Assignment", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}={3} AND {4}={5}", BuildColumnReference("AssignmentUID", "MSP_EpmAssignmentBaseline", null), BuildColumnReference("AssignmentUID", "MSP_EpmAssignmentBaselineByDay", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignmentBaseline", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignmentBaselineByDay", null), BuildColumnReference("TaskUID", "MSP_EpmAssignmentBaseline", null), BuildColumnReference("TaskUID", "MSP_EpmAssignmentBaselineByDay", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignmentBaselineByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Baseline", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignmentBaselineByDay", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignmentBaselineByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskUID", "MSP_EpmTask", null), BuildColumnReference("TaskUID", "MSP_EpmAssignmentBaselineByDay", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignmentBaselineByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Tasks", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0} = {1}", BuildColumnReference("TimeByDay", "MSP_EpmAssignmentBaselineByDay", null), BuildColumnReference("TimeByDay", "MSP_TimeByDay", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignmentBaselineByDay", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Time", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
