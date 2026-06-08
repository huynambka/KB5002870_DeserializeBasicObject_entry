using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class AssnRollup : Property
{
	public AssnRollup(string displayname)
		: base(displayname, new PropertyAttribute("TASK_IS_ROLLUP_ASSN", 184549413u, 1, ConversionType.BOOL, Security.FieldGroupID.NormalField, typeof(bool)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).fAssnRollup;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).fAssnRollup = (bool)value;
	}
}
