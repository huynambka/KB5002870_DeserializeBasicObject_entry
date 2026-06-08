using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class OptIndex : Property
{
	public OptIndex(string displayname)
		: base(displayname, new PropertyAttribute("TASK_OPTINDX", 184549404u, 1, ConversionType.Invalid, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).optindx;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).optindx = (double)value;
	}
}
