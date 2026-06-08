using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class CostRemainingOvt : Property
{
	public CostRemainingOvt(string displayname)
		: base(displayname, new PropertyAttribute("TASK_REM_OVT_COST", 184549398u, 1, ConversionType.Cost, Security.FieldGroupID.CostField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).costRemainingOvt;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).costRemainingOvt = (double)value;
	}
}
