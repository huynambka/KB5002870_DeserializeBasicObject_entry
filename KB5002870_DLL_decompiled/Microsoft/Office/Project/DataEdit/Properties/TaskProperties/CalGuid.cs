using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class CalGuid : Property
{
	public CalGuid(string displayname)
		: base(displayname, new PropertyAttribute("TASK_CAL_UID", 184549378u, 1, ConversionType.Guid, Security.FieldGroupID.NormalField, typeof(Guid)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).calGuid;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).calGuid = (Guid)value;
	}
}
