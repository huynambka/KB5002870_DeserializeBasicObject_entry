using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class IsConfirmed : Property
{
	public IsConfirmed(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_IS_CONFIRMED", 251658295u, 3, ConversionType.BOOL, Security.FieldGroupID.NormalField, typeof(bool)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).fIsConfirmed;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).fIsConfirmed = (bool)value;
	}
}
