using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class WinprojUniqueID : Property
{
	public WinprojUniqueID(string displayname)
		: base(displayname, new PropertyAttribute("TASK_WINPROJ_UNIQUE_ID", 184549428u, 1, ConversionType.Number, Security.FieldGroupID.NormalField, typeof(int)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).winprojUniqueId;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).winprojUniqueId = (int)value;
	}
}
