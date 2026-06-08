using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class WorkTotal : Property
{
	public WorkTotal(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_WORK", 251658246u, 3, ConversionType.Work, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).wrkTotal;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).wrkTotal = (double)value;
	}
}
