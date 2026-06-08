using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class Resume : Property
{
	public Resume(string displayname)
		: base(displayname, new PropertyAttribute("TASK_RESUME_DATE", 184549389u, 1, ConversionType.StartDate, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).dtResume;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).dtResume = (DateTime)value;
	}
}
