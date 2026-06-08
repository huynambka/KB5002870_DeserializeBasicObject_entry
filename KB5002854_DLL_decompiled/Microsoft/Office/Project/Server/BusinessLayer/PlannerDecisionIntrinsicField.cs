using System.Data;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class PlannerDecisionIntrinsicField : IntrinsicFieldAccess
{
	public override string PropertyName => ProjectPropertyIntrinsicField.PlannerDecision;

	protected override DataColumn GetColumn(ProjectDataSet ds)
	{
		return ds.Project.PLANNER_DECISIONColumn;
	}
}
