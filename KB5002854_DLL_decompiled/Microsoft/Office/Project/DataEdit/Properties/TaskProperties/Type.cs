using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class Type : Property
{
	public Type(string displayname)
		: base(displayname, new PropertyAttribute("TASK_TYPE", 184549417u, 1, ConversionType.Invalid, Security.FieldGroupID.NormalField, typeof(short)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).type;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).type = (short)value;
	}
}
