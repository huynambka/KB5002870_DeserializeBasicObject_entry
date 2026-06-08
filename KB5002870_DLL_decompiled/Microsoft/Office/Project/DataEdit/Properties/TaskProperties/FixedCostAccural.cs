using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class FixedCostAccural : Property
{
	public FixedCostAccural(string displayname)
		: base(displayname, new PropertyAttribute("TASK_FIXED_COST_ACCRUAL", 184549402u, 1, ConversionType.Accrual, Security.FieldGroupID.CostField, typeof(short)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).fixedCostAccrual;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).fixedCostAccrual = (short)value;
	}
}
