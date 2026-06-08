using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class NewAssn : Property
{
	public NewAssn(string displayname)
		: base(displayname, new PropertyAttribute("WASSN_IS_NEW_ASSN", 251658297u, 3, ConversionType.BOOL, Security.FieldGroupID.NormalField, typeof(bool)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).fNewAssn;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).fNewAssn = (bool)value;
	}
}
