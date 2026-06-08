using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class CostTotal : Property
{
	public CostTotal(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_COST", 251658259u, 3, ConversionType.Cost, Security.FieldGroupID.CostField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).costTotal;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).costTotal = (double)value;
	}
}
