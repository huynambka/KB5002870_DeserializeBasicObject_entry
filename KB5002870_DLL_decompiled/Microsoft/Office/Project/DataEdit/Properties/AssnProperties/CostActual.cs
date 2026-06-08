using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class CostActual : Property
{
	public CostActual(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_ACT_COST", 251658263u, 3, ConversionType.Cost, Security.FieldGroupID.CostField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).costActual;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).costActual = (double)value;
	}
}
