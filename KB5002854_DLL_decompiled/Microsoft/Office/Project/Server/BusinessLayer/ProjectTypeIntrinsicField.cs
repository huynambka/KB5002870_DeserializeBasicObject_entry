using System.Data;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectTypeIntrinsicField : IntrinsicFieldAccess
{
	public override string PropertyName => ProjectPropertyIntrinsicField.ProjectType;

	protected override DataColumn GetColumn(ProjectDataSet ds)
	{
		return ds.Project.PROJ_TYPEColumn;
	}
}
