using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class IsNew : Property
{
	public IsNew(string displayname)
		: base(displayname, new PropertyAttribute("WASSN_IS_NEW_ASSN", 251658289u, 3, ConversionType.BOOL, Security.FieldGroupID.NormalField, typeof(bool)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).fIsNew;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).fIsNew = (bool)value;
	}
}
