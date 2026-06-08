using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class IsUpdated : Property
{
	public IsUpdated(string displayname)
		: base(displayname, new PropertyAttribute("WASSN_MGR_UPDATED", 251658291u, 3, ConversionType.BOOL, Security.FieldGroupID.NormalField, typeof(bool)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).fIsUpdated;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).fIsUpdated = (bool)value;
	}
}
