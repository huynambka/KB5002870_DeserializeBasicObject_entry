using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class DurFormat : Property
{
	public DurFormat(string displayname)
		: base(displayname, new PropertyAttribute("TASK_SCHED_DUR_FMT", 184549450u, 1, ConversionType.Invalid, Security.FieldGroupID.NormalField, typeof(short)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).durFormat;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).durFormat = (short)value;
	}
}
