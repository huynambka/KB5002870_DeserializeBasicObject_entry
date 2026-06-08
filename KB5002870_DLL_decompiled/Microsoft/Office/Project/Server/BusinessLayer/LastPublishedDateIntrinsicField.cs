using System.Data;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class LastPublishedDateIntrinsicField : IntrinsicFieldAccess
{
	public override string PropertyName => ProjectPropertyIntrinsicField.LastPublishedDate;

	protected override DataColumn GetColumn(ProjectDataSet ds)
	{
		return ds.Project.WPROJ_LAST_PUBColumn;
	}
}
