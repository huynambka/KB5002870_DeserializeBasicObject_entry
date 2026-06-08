using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class WorkRegular : Property
{
	public WorkRegular(string displayname)
		: base(displayname, new PropertyAttribute("TASK_REG_WORK", 184549415u, 1, ConversionType.Work, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).wrkRegular;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).wrkRegular = (double)value;
	}
}
