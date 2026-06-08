using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class Finish : Property
{
	public Finish(string displayname)
		: base(displayname, new PropertyAttribute("TASK_FINISH_DATE", 184549387u, 1, ConversionType.FinishDate, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).dtFreeformFinish;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).dtFreeformFinish = (DateTime)value;
	}
}
