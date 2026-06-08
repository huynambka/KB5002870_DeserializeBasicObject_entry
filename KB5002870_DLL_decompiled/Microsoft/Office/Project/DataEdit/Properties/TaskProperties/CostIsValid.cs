using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class CostIsValid : Property
{
	public CostIsValid(string displayname)
		: base(displayname, new PropertyAttribute("TASK_COST_IS_VALID", 184549409u, 1, ConversionType.BOOL, Security.FieldGroupID.NormalField, typeof(bool)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).fCostIsValid;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).fCostIsValid = (bool)value;
	}
}
