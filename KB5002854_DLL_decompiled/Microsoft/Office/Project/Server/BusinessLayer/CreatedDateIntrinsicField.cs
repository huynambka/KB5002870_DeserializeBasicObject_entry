using System.Data;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class CreatedDateIntrinsicField : IntrinsicFieldAccess
{
	public override string PropertyName => ProjectPropertyIntrinsicField.CreatedDate;

	protected override DataColumn GetColumn(ProjectDataSet ds)
	{
		return ds.Project.CREATED_DATEColumn;
	}
}
