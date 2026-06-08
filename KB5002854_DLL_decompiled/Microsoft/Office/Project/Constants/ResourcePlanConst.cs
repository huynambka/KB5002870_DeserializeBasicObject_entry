using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Constants;

[StructLayout(LayoutKind.Sequential, Size = 1)]
internal struct ResourcePlanConst
{
	internal enum UtilizationType
	{
		s_utilization_from_assignments,
		s_utilization_from_resourceplan,
		s_utilization_from_both,
		s_utilization_admin_time
	}

	internal enum HeaderDataRow
	{
		ProjectUID,
		UtilizationType,
		UtilizationDate,
		StartDate,
		FinishDate
	}
}
