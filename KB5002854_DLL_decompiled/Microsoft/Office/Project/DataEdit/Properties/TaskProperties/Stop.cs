using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class Stop : Property
{
	public Stop(string displayname)
		: base(displayname, new PropertyAttribute("TASK_STOP_DATE", 184549388u, 1, ConversionType.FinishDate, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).dtStop;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).dtStop = (DateTime)value;
	}
}
