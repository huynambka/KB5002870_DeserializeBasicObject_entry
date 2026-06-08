using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class ScheduledStart : Property
{
	public ScheduledStart(string displayname)
		: base(displayname, new PropertyAttribute("TASK_SCHED_START", 184549441u, 1, ConversionType.StartDate, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).dtStart;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).dtStart = (DateTime)value;
	}
}
