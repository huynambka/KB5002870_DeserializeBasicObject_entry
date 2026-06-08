using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class WorkRemainingOvt : Property
{
	public WorkRemainingOvt(string displayname)
		: base(displayname, new PropertyAttribute("TASK_REM_OVT_WORK", 184549383u, 1, ConversionType.Work, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).wrkRemainingOvt;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).wrkRemainingOvt = (double)value;
	}
}
