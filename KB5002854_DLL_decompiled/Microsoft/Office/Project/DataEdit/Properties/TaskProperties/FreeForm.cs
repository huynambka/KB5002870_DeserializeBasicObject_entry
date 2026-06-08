using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class FreeForm : Property
{
	public FreeForm(string displayname)
		: base(displayname, new PropertyAttribute("TASK_IS_MANUAL", 184549440u, 1, ConversionType.YesNo, Security.FieldGroupID.NormalField, typeof(bool)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).fFreeform;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).fFreeform = (bool)value;
	}
}
