using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class FixedCost : Property
{
	public FixedCost(string displayname)
		: base(displayname, new PropertyAttribute("TASK_FIXED_COST", 184549401u, 1, ConversionType.Cost, Security.FieldGroupID.CostField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).fixedCost;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).fixedCost = (double)value;
	}
}
