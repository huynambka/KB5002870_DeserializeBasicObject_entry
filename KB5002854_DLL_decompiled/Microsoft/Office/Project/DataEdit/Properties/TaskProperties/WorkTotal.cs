using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class WorkTotal : Property
{
	public WorkTotal(string displayname)
		: base(displayname, new PropertyAttribute("TASK_WORK", 184549380u, 1, ConversionType.Work, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).wrkTotal;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).wrkTotal = (double)value;
	}
}
