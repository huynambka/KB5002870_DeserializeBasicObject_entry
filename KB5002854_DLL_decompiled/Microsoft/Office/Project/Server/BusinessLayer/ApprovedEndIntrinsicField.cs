using System.Data;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ApprovedEndIntrinsicField : IntrinsicFieldAccess
{
	public override string PropertyName => ProjectPropertyIntrinsicField.ApprovedEnd;

	protected override DataColumn GetColumn(ProjectDataSet ds)
	{
		return ds.Project.PLANNER_END_DATEColumn;
	}
}
