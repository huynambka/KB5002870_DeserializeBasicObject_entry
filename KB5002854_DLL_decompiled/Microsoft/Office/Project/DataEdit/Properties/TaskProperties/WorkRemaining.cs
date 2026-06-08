using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class WorkRemaining : Property
{
	public WorkRemaining(string displayname)
		: base(displayname, new PropertyAttribute("TASK_REM_WORK", 184549382u, 1, ConversionType.Work, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).wrkRemaining;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).wrkRemaining = (double)value;
	}
}
