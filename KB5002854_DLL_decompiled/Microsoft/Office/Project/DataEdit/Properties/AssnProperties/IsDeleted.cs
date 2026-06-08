using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class IsDeleted : Property
{
	public IsDeleted(string displayname)
		: base(displayname, new PropertyAttribute("WASSN_DELETED_IN_PROJ", 251658288u, 3, ConversionType.BOOL, Security.FieldGroupID.NormalField, typeof(bool)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).fIsDeleted;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).fIsDeleted = (bool)value;
	}
}
