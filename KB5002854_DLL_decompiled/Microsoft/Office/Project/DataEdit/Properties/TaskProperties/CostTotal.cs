using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class CostTotal : Property
{
	public CostTotal(string displayname)
		: base(displayname, new PropertyAttribute("TASK_COST", 184549395u, 1, ConversionType.Cost, Security.FieldGroupID.CostField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).costTotal;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).costTotal = (double)value;
	}
}
