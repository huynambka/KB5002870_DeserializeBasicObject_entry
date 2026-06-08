using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class DurActual : Property
{
	public DurActual(string displayname)
		: base(displayname, new PropertyAttribute("TASK_ACT_DUR", 184549406u, 1, ConversionType.Duration, Security.FieldGroupID.NormalField, typeof(RelTime)))
	{
	}

	public override object GetValue(object component)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((ITaskData)component).durActual;
	}

	public override void SetValue(object component, object value)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		((ITaskData)component).durActual = (RelTime)value;
	}
}
