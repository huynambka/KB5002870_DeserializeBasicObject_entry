using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class CostRemaining : Property
{
	public CostRemaining(string displayname)
		: base(displayname, new PropertyAttribute("TASK_REM_COST", 184549397u, 1, ConversionType.Cost, Security.FieldGroupID.CostField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).costRemaining;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).costRemaining = (double)value;
	}
}
