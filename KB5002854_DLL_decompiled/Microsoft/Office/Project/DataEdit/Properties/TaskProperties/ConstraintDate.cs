using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class ConstraintDate : Property
{
	public ConstraintDate(string displayname)
		: base(displayname, new PropertyAttribute("TASK_CONSTRAINT_DATE", 184549393u, 1, ConversionType.Date, Security.FieldGroupID.NormalField, typeof(DateTime)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).dtConstraint;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).dtConstraint = (DateTime)value;
	}
}
