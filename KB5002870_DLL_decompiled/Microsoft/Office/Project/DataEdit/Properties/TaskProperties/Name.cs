using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class Name : Property
{
	public Name(string displayname)
		: base(displayname, new PropertyAttribute("TASK_NAME", 184549403u, 1, ConversionType.String, Security.FieldGroupID.NormalField, typeof(string)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).name;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).name = (string)value;
	}
}
