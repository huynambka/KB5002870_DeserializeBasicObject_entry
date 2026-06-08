using System;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class ParentGuid : Property
{
	public ParentGuid(string displayname)
		: base(displayname, new PropertyAttribute("TASK_PARENT_UID", 184549420u, 1, ConversionType.Guid, Security.FieldGroupID.NormalField, typeof(Guid)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).parentGuid;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).parentGuid = (Guid)value;
	}
}
