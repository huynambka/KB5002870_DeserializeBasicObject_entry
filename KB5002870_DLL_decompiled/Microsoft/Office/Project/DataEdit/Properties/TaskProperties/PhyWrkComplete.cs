using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class PhyWrkComplete : Property
{
	public PhyWrkComplete(string displayname)
		: base(displayname, new PropertyAttribute("TASK_PHY_PCT_COMP", 184549412u, 1, ConversionType.Percent, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).phyPctComplete;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).phyPctComplete = (double)value;
	}
}
