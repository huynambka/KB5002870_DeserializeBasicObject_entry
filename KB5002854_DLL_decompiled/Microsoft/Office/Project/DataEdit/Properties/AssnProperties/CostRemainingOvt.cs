using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class CostRemainingOvt : Property
{
	public CostRemainingOvt(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_REM_OVT_COST", 251658262u, 3, ConversionType.Cost, Security.FieldGroupID.CostField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).costRemainingOvt;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).costRemainingOvt = (double)value;
	}
}
