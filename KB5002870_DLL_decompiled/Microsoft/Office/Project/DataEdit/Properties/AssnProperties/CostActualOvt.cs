using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class CostActualOvt : Property
{
	public CostActualOvt(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_ACT_OVT_COST", 251658264u, 3, ConversionType.Cost, Security.FieldGroupID.CostField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).costActualOvt;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).costActualOvt = (double)value;
	}
}
