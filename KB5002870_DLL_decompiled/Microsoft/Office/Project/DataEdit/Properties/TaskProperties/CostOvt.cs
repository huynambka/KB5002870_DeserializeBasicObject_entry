using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class CostOvt : Property
{
	public CostOvt(string displayname)
		: base(displayname, new PropertyAttribute("TASK_OVT_COST", 184549396u, 1, ConversionType.Cost, Security.FieldGroupID.CostField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).costOvt;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).costOvt = (double)value;
	}
}
