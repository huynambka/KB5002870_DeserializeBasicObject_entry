using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class WorkRegular : Property
{
	public WorkRegular(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_REG_WORK", 251658282u, 3, ConversionType.Work, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).wrkRegular;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).wrkRegular = (double)value;
	}
}
