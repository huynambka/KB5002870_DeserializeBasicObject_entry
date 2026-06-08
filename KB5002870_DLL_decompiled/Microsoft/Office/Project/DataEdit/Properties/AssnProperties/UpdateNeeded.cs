using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class UpdateNeeded : Property
{
	public UpdateNeeded(string displayname)
		: base(displayname, new PropertyAttribute("WASSN_SEND_UPDATE_NEEDED", 251658286u, 3, ConversionType.BOOL, Security.FieldGroupID.NormalField, typeof(bool)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).fUpdateNeeded;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).fUpdateNeeded = (bool)value;
	}
}
