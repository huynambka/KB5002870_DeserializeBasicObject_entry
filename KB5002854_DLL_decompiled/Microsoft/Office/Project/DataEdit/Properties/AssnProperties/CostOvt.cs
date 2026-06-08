using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class CostOvt : Property
{
	public CostOvt(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_OVT_COST", 251658260u, 3, ConversionType.Cost, Security.FieldGroupID.CostField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).costOvt;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).costOvt = (double)value;
	}
}
