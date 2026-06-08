using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class Name : Property
{
	public Name(string displayname)
		: base(displayname, new PropertyAttribute("TASK_NAME", 251658273u, 3, ConversionType.String, Security.FieldGroupID.NormalField, typeof(string)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).name;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).name = (string)value;
	}
}
