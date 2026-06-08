using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

public class ResourcePlan : TimeScaleClass
{
	public enum ResPlanStatus
	{
		Absent,
		Working,
		Published
	}

	[ClientCallableType(ServerTypeId = "8CF9E946-FC67-4475-9B3B-FEA8841760D4")]
	public enum UtilizationType
	{
		FromProjectPlan,
		FromResourcePlan,
		FromProjectPlanThenResourcePlan
	}

	public enum WorkUnits
	{
		Hours,
		Days,
		FTEs
	}

	public const int maxHoursPerDay = 2400;
}
