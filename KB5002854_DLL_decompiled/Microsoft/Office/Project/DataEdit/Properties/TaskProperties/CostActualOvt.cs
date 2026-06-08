using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class CostActualOvt : Property
{
	public CostActualOvt(string displayname)
		: base(displayname, new PropertyAttribute("TASK_ACT_OVT_COST", 184549400u, 1, ConversionType.Cost, Security.FieldGroupID.CostField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).costActualOvt;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).costActualOvt = (double)value;
	}
}
