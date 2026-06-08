using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class Deadline : Property
{
	public Deadline(string displayname)
		: base(displayname, new PropertyAttribute("TASK_DEADLINE", 184549394u, 1, ConversionType.FinishDate, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).dtDeadline;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).dtDeadline = (DateTime)value;
	}
}
