using System.Data;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ApprovedStartIntrinsicField : IntrinsicFieldAccess
{
	public override string PropertyName => ProjectPropertyIntrinsicField.ApprovedStart;

	protected override DataColumn GetColumn(ProjectDataSet ds)
	{
		return ds.Project.PLANNER_START_DATEColumn;
	}
}
