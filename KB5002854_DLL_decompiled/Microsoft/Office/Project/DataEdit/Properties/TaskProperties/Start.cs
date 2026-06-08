using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class Start : Property
{
	public Start(string displayname)
		: base(displayname, new PropertyAttribute("TASK_START_DATE", 184549386u, 1, ConversionType.StartDate, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).dtFreeformStart;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).dtFreeformStart = (DateTime)value;
	}
}
