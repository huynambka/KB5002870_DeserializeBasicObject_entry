using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class OutlineNumber : Property
{
	public OutlineNumber(string displayname)
		: base(displayname, new PropertyAttribute("TASK_OUTLINE_NUM", 184549424u, 1, ConversionType.String, Security.FieldGroupID.NormalField, typeof(string)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).outlineNumber;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).outlineNumber = (string)value;
	}
}
