using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class Units : Property
{
	public Units(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_UNITS", 251658275u, 3, ConversionType.Units, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).units;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).units = (double)value;
	}
}
