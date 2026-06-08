using System.Data;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class OptimizerDecisionIntrinsicField : IntrinsicFieldAccess
{
	public override string PropertyName => ProjectPropertyIntrinsicField.OptimizerDecision;

	protected override DataColumn GetColumn(ProjectDataSet ds)
	{
		return ds.Project.OPTIMIZER_DECISIONColumn;
	}
}
