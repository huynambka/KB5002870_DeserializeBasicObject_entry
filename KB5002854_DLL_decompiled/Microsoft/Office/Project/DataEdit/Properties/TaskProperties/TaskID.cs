using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class TaskID : Property
{
	public TaskID(string displayname)
		: base(displayname, new PropertyAttribute("TASK_ID", 184549425u, 1, ConversionType.Number, Security.FieldGroupID.NormalField, typeof(int)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).displayId;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).displayId = (int)value;
	}
}
