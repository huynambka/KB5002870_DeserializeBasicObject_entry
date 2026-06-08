using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class PctComplete : Property
{
	public PctComplete(string displayname)
		: base(displayname, new PropertyAttribute("TASK_PCT_COMP", 184549410u, 1, ConversionType.Percent, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).pctComplete;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).pctComplete = (double)value;
	}
}
