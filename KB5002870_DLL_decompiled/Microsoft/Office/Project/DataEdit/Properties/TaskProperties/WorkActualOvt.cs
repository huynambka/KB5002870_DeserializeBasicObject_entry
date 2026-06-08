using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class WorkActualOvt : Property
{
	public WorkActualOvt(string displayname)
		: base(displayname, new PropertyAttribute("TASK_ACT_OVT_WORK", 184549385u, 1, ConversionType.Work, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).wrkActualOvt;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).wrkActualOvt = (double)value;
	}
}
