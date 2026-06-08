using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class WorkOvt : Property
{
	public WorkOvt(string displayname)
		: base(displayname, new PropertyAttribute("TASK_OVT_WORK", 184549381u, 1, ConversionType.Work, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).wrkOvt;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).wrkOvt = (double)value;
	}
}
