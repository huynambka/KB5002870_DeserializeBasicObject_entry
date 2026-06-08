using System;

namespace Microsoft.Office.Project.Server.Library;

public class Planner
{
	public enum ConstraintType
	{
		Cost,
		FTE
	}

	public enum ProjectPlannerState
	{
		Locked = 1,
		Unlocked = 0
	}

	public enum PlannerHiringType
	{
		Internal,
		External
	}

	public const int MAX_HORIZON = 48;

	public const int EFFICIENT_FRONTIER_POINTS_NO = 11;

	public static readonly Guid ConstraintUidAdditResCost = new Guid("25C2C6B3-70ED-4d3f-8324-9904DFE993B5");

	public static readonly Guid MetricUidAdditResCost = new Guid("5F4A7397-AFE7-4303-B068-4EAC0ADBC0BF");

	public static readonly Guid MetricUidAdditResFTE = new Guid("CA9F0175-4C1C-426d-9134-2089BE3F9FB8");

	public static readonly Guid MetricUidAdditionalResourcesCost = new Guid("30BE1207-2DCB-4275-B2CB-DDAF1D63A7A1");

	public static readonly Guid MetricUidAdditionalResourcesFTE = new Guid("115EABF0-966F-40A1-BE2A-7FC0B3FC3929");

	public static readonly Guid SelectedProjectsGroupUid = new Guid("576FF0BE-BB87-4f00-837A-F59E2CE6BFA9");

	public static readonly Guid UnselectedProjectsGroupUid = new Guid("BC474807-D0C1-46f8-B152-EAEEDC14C5A8");

	public static readonly Guid RolesGroupUid = new Guid("D57EB513-4D10-4416-AE7F-53CFE5E31251");

	public static readonly string RowKeyColumnName = "ROW_KEY";

	public static readonly string ParentKeyColumnName = "PARENT_KEY";

	public static readonly string RoleNameColumnName = "ROLE_NAME";

	public static readonly string StartDateColumnName = "START_DATE";

	public static readonly string OriginalStartDateColumnName = "ORIGINAL_START_DATE";

	public static readonly string FinishDateColumnName = "FINISH_DATE";

	public static readonly string EndDateColumnName = "END_DATE";

	public static readonly string ResourceCostColumnName = "RESOURCE_COST";

	public static readonly string ResourceWorkColumnName = "RESOURCE_WORK";

	public static readonly string StandardRateColumnName = "STANDARD_RATE";

	public static readonly string HasRequirementsColumnName = "PROJ_HAS_REQUIREMENTS";

	public static readonly string TotalRequirementsColumnName = "TOTAL_REQ";

	public static readonly string TotalDeficitColumnName = "TOTAL_DEFICIT";
}
