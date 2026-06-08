using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class ActualStart : Property
{
	public ActualStart(string displayname)
		: base(displayname, new PropertyAttribute("TASK_ACT_START", 184549390u, 1, ConversionType.StartDate, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).dtActualStart;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).dtActualStart = (DateTime)value;
	}
}
