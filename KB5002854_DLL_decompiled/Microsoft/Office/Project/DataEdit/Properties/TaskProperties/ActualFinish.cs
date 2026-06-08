using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class ActualFinish : Property
{
	public ActualFinish(string displayname)
		: base(displayname, new PropertyAttribute("TASK_ACT_FINISH", 184549391u, 1, ConversionType.FinishDate, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).dtActualFinish;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).dtActualFinish = (DateTime)value;
	}
}
