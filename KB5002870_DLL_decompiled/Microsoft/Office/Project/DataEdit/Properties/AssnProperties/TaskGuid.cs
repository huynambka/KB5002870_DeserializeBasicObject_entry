using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class TaskGuid : Property
{
	public TaskGuid(string displayname)
		: base(displayname, new PropertyAttribute("TASK_UID", 251658242u, 3, ConversionType.Guid, Security.FieldGroupID.NormalField, typeof(Guid)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).taskGuid;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).taskGuid = (Guid)value;
	}
}
