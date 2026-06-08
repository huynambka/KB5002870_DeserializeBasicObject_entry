using System.Data;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class FinishDateIntrinsicField : IntrinsicFieldAccess
{
	public override string PropertyName => ProjectPropertyIntrinsicField.FinishDate;

	protected override DataColumn GetColumn(ProjectDataSet ds)
	{
		return ds.Project.PROJ_INFO_FINISH_DATEColumn;
	}
}
