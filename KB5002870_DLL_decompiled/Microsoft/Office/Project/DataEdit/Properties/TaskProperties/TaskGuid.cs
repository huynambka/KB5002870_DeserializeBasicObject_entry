using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class TaskGuid : Property
{
	public TaskGuid(string displayname)
		: base(displayname, new PropertyAttribute("TASK_UID", 184549377u, 1, ConversionType.Guid, Security.FieldGroupID.NormalField, typeof(Guid)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).taskGuid;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).taskGuid = (Guid)value;
	}
}
