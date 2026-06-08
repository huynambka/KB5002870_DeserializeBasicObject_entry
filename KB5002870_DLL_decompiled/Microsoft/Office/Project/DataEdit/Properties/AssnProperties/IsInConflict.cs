using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class IsInConflict : Property
{
	public IsInConflict(string displayname)
		: base(displayname, new PropertyAttribute("WASSN_UPDATE_CONFLICT", 251658292u, 3, ConversionType.BOOL, Security.FieldGroupID.NormalField, typeof(bool)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).fIsInConflict;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).fIsInConflict = (bool)value;
	}
}
