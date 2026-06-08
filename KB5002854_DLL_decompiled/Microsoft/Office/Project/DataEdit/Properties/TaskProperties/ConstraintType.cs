using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.TaskProperties;

internal class ConstraintType : Property
{
	public ConstraintType(string displayname)
		: base(displayname, new PropertyAttribute("TASK_CONSTRAINT_TYPE", 184549379u, 1, ConversionType.ConstraintType, Security.FieldGroupID.NormalField, typeof(short)))
	{
	}

	public override object GetValue(object component)
	{
		return ((ITaskData)component).consType;
	}

	public override void SetValue(object component, object value)
	{
		((ITaskData)component).consType = (short)value;
	}
}
