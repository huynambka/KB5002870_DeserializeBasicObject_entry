using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_AssignmentStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_AssignmentStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_AssignmentStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_Assignment", "MSP_EpmAssignment", context, "AssignmentUID", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_AssignmentId",
			ColumnName = "AssignmentUID"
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
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentId":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentUID", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentActualCost":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentActualCost", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentActualFinishDate":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentActualFinishDate", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentActualOvertimeCost":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentActualOvertimeCost", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentActualOvertimeWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentActualOvertimeWork", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentActualRegularCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentActualRegularCost", "AssignmentActualRegularCost", "ISNULL({0} - {1}, 0)", BuildColumnReference("AssignmentActualCost", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentActualOvertimeCost", "MSP_EpmAssignment", null));
			break;
		case "ODATA_RESOURCE_AssignmentActualRegularWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentActualRegularWork", "AssignmentActualRegularWork", "ISNULL({0} - {1}, 0)", BuildColumnReference("AssignmentActualWork", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentActualOvertimeWork", "MSP_EpmAssignment", null));
			break;
		case "ODATA_RESOURCE_AssignmentActualStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentActualStartDate", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentActualWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentActualWork", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentACWP":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentACWP", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentAllUpdatesApplied":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentAllUpdatesApplied", "MSP_EpmAssignmentsApplied_UserView", null);
			break;
		case "ODATA_RESOURCE_AssignmentBCWP":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBCWP", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentBCWS":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBCWS", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentBookingDescription":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBookingDescription", "MSP_EpmAssignmentBooking", null);
			break;
		case "ODATA_RESOURCE_AssignmentBookingId":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBookingID", "MSP_EpmAssignmentBooking", null);
			break;
		case "ODATA_RESOURCE_AssignmentBookingName":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBookingName", "MSP_EpmAssignmentBooking", null);
			break;
		case "ODATA_RESOURCE_AssignmentBudgetCost":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBudgetCost", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentBudgetMaterialWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBudgetMaterialWork", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentBudgetWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentBudgetWork", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentCost":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentCost", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentCostVariance":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentCostVariance", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentCreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentCreatedDate", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentCreatedRevisionCounter":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentCreatedRevisionCounter", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentCV":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentCV", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentDelay":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentDelay", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentFinishDate":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentFinishDate", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentFinishVariance":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentFinishVariance", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentIsOverallocated":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentIsOverallocated", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentIsPublished":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentIsPublished", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentMaterialActualWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentMaterialActualWork", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentMaterialWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentMaterialWork", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentModifiedDate", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentModifiedRevisionCounter":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentModifiedRevisionCounter", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentOvertimeCost":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentOvertimeCost", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentOvertimeWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentOvertimeWork", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentPeakUnits":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentPeakUnits", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentPercentWorkCompleted":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentPercentWorkCompleted", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentRegularCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentRegularCost", "AssignmentRegularCost", "ISNULL({0} - {1}, 0)", BuildColumnReference("AssignmentCost", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentOvertimeCost", "MSP_EpmAssignment", null));
			break;
		case "ODATA_RESOURCE_AssignmentRegularWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentRegularWork", "AssignmentRegularWork", "ISNULL({0} - {1}, 0)", BuildColumnReference("AssignmentWork", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentOvertimeWork", "MSP_EpmAssignment", null));
			break;
		case "ODATA_RESOURCE_AssignmentRemainingCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentRemainingCost", "AssignmentRemainingCost", "ISNULL({0} - {1}, 0)", BuildColumnReference("AssignmentCost", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentActualCost", "MSP_EpmAssignment", null));
			break;
		case "ODATA_RESOURCE_AssignmentRemainingOvertimeCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentRemainingOvertimeCost", "AssignmentRemainingOvertimeCost", "ISNULL({0} - {1}, 0)", BuildColumnReference("AssignmentOvertimeCost", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentActualOvertimeCost", "MSP_EpmAssignment", null));
			break;
		case "ODATA_RESOURCE_AssignmentRemainingOvertimeWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentRemainingOvertimeWork", "AssignmentRemainingOvertimeWork", "ISNULL({0} - {1}, 0)", BuildColumnReference("AssignmentOvertimeWork", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentActualOvertimeWork", "MSP_EpmAssignment", null));
			break;
		case "ODATA_RESOURCE_AssignmentRemainingRegularCost":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentRemainingRegularCost", "AssignmentRemainingRegularCost", "ISNULL(({0} - {1}) - ({2} - {3}), 0)", BuildColumnReference("AssignmentCost", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentOvertimeCost", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentActualCost", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentActualOvertimeCost", "MSP_EpmAssignment", null));
			break;
		case "ODATA_RESOURCE_AssignmentRemainingRegularWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentRemainingRegularWork", "AssignmentRemainingRegularWork", "ISNULL(({0} - {1}) - ({2} - {3}), 0)", BuildColumnReference("AssignmentWork", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentOvertimeWork", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentActualWork", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentActualOvertimeWork", "MSP_EpmAssignment", null));
			break;
		case "ODATA_RESOURCE_AssignmentRemainingWork":
			sqlColumnRef = AddFormulaPropertyReference("ODATA_RESOURCE_AssignmentRemainingWork", "AssignmentRemainingWork", "ISNULL({0} - {1}, 0)", BuildColumnReference("AssignmentWork", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentActualWork", "MSP_EpmAssignment", null));
			break;
		case "ODATA_RESOURCE_AssignmentResourcePlanWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentResourcePlanWork", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentResourceType":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentResourceType", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentStartDate", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentStartVariance":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentStartVariance", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentSV":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentSV", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentType":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentType", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentUpdatesAppliedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentUpdatesAppliedDate", "MSP_EpmAssignmentsApplied_UserView", null);
			break;
		case "ODATA_RESOURCE_AssignmentVAC":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentVAC", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentWork":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentWork", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_AssignmentWorkVariance":
			sqlColumnRef = AddPropertyReference(propertyName, "AssignmentWorkVariance", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_IsPublic":
			sqlColumnRef = AddPropertyReference(propertyName, "IsPublic", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_ResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceUID", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_ResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceName", "MSP_EpmResource", null);
			break;
		case "ODATA_RESOURCE_TaskId":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskUID", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_TaskIsActive":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskIsActive", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_TaskName":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskName", "MSP_EpmTask", null);
			break;
		case "ODATA_RESOURCE_TimesheetClassId":
			sqlColumnRef = AddPropertyReference(propertyName, "TimesheetClassUID", "MSP_EpmAssignment", null);
			break;
		case "ODATA_RESOURCE_TypeDescription":
			sqlColumnRef = AddPropertyReference(propertyName, "TypeDescription", "MSP_EpmAssignmentType", null);
			break;
		case "ODATA_RESOURCE_TypeName":
			sqlColumnRef = AddPropertyReference(propertyName, "TypeName", "MSP_EpmAssignmentType", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentActualCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentActualFinishDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentActualOvertimeCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentActualOvertimeWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentActualRegularCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentActualRegularWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentActualStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentActualWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentACWP", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentAllUpdatesApplied", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBCWP", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBCWS", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBookingDescription", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBookingId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBookingName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBudgetCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBudgetMaterialWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentBudgetWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentCostVariance", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentCreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentCreatedRevisionCounter", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentCV", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentDelay", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentFinishDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentFinishVariance", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentIsOverallocated", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentIsPublished", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentMaterialActualWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentMaterialWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentModifiedRevisionCounter", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentOvertimeCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentOvertimeWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentPeakUnits", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentPercentWorkCompleted", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentRegularCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentRegularWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentRemainingCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentRemainingOvertimeCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentRemainingOvertimeWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentRemainingRegularCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentRemainingRegularWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentRemainingWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentResourcePlanWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentResourceType", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentStartVariance", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentSV", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentType", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentUpdatesAppliedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentVAC", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AssignmentWorkVariance", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_IsPublic", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskIsActive", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TimesheetClassId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TypeDescription", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TypeName", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		if (!context.CustomFieldDataFactory.TryGetCustomFieldData(new Guid("bed1fdb9-6d08-4197-8bc2-9b6d6aa1d1ca"), out var customFieldData))
		{
			return null;
		}
		return customFieldData;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("AssignmentType", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentType", "MSP_EpmAssignmentType", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmAssignmentType", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmAssignmentType", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("AssignmentBookingID", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentBookingID", "MSP_EpmAssignmentBooking", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignmentBooking", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmAssignmentBooking", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmAssignment", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmProject", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskUID", "MSP_EpmAssignment", null), BuildColumnReference("TaskUID", "MSP_EpmTask", null));
		sqlJoinReference = BuildJoin("MSP_EpmTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmTask", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmAssignment", null), BuildColumnReference("ResourceUID", "MSP_EpmResource", null));
		sqlJoinReference = BuildJoin("MSP_EpmResource", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmResource", sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}={3}", BuildColumnReference("AssignmentUID", "MSP_EpmAssignment", null), BuildColumnReference("AssignmentUID", "MSP_EpmAssignmentsApplied_UserView", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignment", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignmentsApplied_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignmentsApplied_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmAssignmentsApplied_UserView", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("AssignmentUID", "MSP_EpmAssignmentBaseline", null), BuildColumnReference("AssignmentUID", "MSP_EpmAssignment", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmAssignment", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Baseline", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignment", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignment", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResource", null), BuildColumnReference("ResourceUID", "MSP_EpmAssignment", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignment", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Resource", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskUID", "MSP_EpmTask", null), BuildColumnReference("TaskUID", "MSP_EpmAssignment", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignment", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Task", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}={3}", BuildColumnReference("AssignmentUID", "MSP_EpmAssignmentByDay", null), BuildColumnReference("AssignmentUID", "MSP_EpmAssignment", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignmentByDay", null), BuildColumnReference("ProjectUID", "MSP_EpmAssignment", null));
		sqlJoinReference = BuildJoin("MSP_EpmAssignment", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_TimephasedData", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
