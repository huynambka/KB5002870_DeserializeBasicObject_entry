using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class ScheduledFinish : Property
{
	public ScheduledFinish(string displayname)
		: base(displayname, new PropertyAttribute("TASK_SCHED_FINISH", 184549442u, 1, ConversionType.FinishDate, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).dtFinish;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).dtFinish = (DateTime)value;
	}
}
