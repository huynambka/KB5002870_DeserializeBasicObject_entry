namespace Microsoft.Office.Project.Server.Library;

public class CapacityPlanningConsts
{
	public enum TimeScale
	{
		Days,
		Weeks,
		Months,
		Quarters,
		Years
	}

	public enum SelectedRowType
	{
		AssignmentsByResource,
		AssignmentsByProject,
		Availability,
		Work,
		CapacityEngagement
	}

	public enum WorkUnits
	{
		Hours,
		Days,
		FTEs
	}
}
