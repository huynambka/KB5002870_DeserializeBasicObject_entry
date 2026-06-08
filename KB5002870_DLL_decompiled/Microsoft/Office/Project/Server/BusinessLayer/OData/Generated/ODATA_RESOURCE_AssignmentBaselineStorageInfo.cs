using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_AssignmentBaselineStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_AssignmentBaselineStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_AssignmentBaselineStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_AssignmentBaseline", "MSP_EpmAssignmentBaseline", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_AssignmentId",
			ColumnName = "AssignmentUID"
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
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_EpmAssignmentBaseline", null);
			break;
		case "ODATA_RESOURCE_AssignmentId":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentUID", "MSP_EpmAssignmentBaseline", null);
			break;
		case "ODATA_RESOURCE_BaselineNumber":
			sqlColumnRef = AddPropertyReference(propertyName, "BaselineNumber", "MSP_EpmAssignmentBaseline", null);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineBudgetCost":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBaselineBudgetCost", "MSP_EpmAssignmentBaseline", null);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineBudgetMaterialWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBaselineBudgetMaterialWork", "MSP_EpmAssignmentBaseline", null);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineBudgetWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBaselineBudgetWork", "MSP_EpmAssignmentBaseline", null);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineCost":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBaselineCost", "MSP_EpmAssignmentBaseline", null);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineFinishDate":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBaselineFinishDate", "MSP_EpmAssignmentBaseline", null);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineMaterialWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBaselineMaterialWork", "MSP_EpmAssignmentBaseline", null);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBaselineModifiedDate", "MSP_EpmAssignmentBaseline", null);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBaselineStartDate", "MSP_EpmAssignmentBaseline", null);
			break;
		case "ODATA_RESOURCE_AssignmentBaselineWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBaselineWork", "MSP_EpmAssignmentBaseline", null);
			break;
		case "ODATA_RESOURCE_AssignmentType":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentType", "MSP_EpmAssignmentBaseline", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_TaskId":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskUID", "MSP_EpmAssignmentBaseline", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBaselineFinishDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBaselineMaterialWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBaselineModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBaselineStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBaselineWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentType", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BaselineNumber", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskName", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmAssignmentBaseline", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmProject", sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}={3}", BuildColumnReference("TaskUID", "MSP_EpmAssignmentBaseline", null), BuildColumnReference("TaskUID", "MSP_EpmTask", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignmentBaseline", null), BuildColumnReference("ProjectUID", "MSP_EpmTask", null));
		sqlJoinReference = BuildJoin("MSP_EpmTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmTask", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1} AND {2}={3} AND {4}={5}", BuildColumnReference("AssignmentUID", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentUID", "MSP_EpmAssignmentBaseline", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignment", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignmentBaseline", null), BuildColumnReference("TaskUID", "MSP_EpmAssignment", null), BuildColumnReference("TaskUID", "MSP_EpmAssignmentBaseline", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmAssignmentBaseline", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Assignment", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}={3} AND {4}={5}", BuildColumnReference("AssignmentUID", "MSP_EpmAssignmentBaselineByDay", null), BuildColumnReference("AssignmentUID", "MSP_EpmAssignmentBaseline", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignmentBaselineByDay", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignmentBaseline", null), BuildColumnReference("TaskUID", "MSP_EpmAssignmentBaselineByDay", null), BuildColumnReference("TaskUID", "MSP_EpmAssignmentBaseline", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignmentBaseline", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_AssignmentBaselineTimephasedDataSet", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignmentBaseline", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignmentBaseline", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskUID", "MSP_EpmTask", null), BuildColumnReference("TaskUID", "MSP_EpmAssignmentBaseline", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignmentBaseline", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Task", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
