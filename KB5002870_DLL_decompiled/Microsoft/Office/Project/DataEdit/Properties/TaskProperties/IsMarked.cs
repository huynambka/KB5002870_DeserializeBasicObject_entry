using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class IsMarked : Property
{
	public IsMarked(string displayname)
		: base(displayname, new PropertyAttribute("TASK_IS_MARKED", 184549421u, 1, ConversionType.BOOL, Security.FieldGroupID.NormalField, typeof(bool)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).fIsMarked;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).fIsMarked = (bool)value;
	}
}
