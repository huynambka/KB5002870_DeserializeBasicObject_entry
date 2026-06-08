using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class CostActual : Property
{
	public CostActual(string displayname)
		: base(displayname, new PropertyAttribute("TASK_ACT_COST", 184549399u, 1, ConversionType.Cost, Security.FieldGroupID.CostField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).costActual;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).costActual = (double)value;
	}
}
