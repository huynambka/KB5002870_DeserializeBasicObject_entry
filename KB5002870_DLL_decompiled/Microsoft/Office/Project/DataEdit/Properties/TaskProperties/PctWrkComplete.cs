using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class PctWrkComplete : Property
{
	public PctWrkComplete(string displayname)
		: base(displayname, new PropertyAttribute("TASK_PCT_WORK_COMP", 184549411u, 1, ConversionType.Percent, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).pctWrkComplete;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).pctWrkComplete = (double)value;
	}
}
