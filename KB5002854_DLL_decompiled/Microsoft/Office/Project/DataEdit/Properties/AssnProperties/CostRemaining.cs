using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class CostRemaining : Property
{
	public CostRemaining(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_REM_COST", 251658261u, 3, ConversionType.Cost, Security.FieldGroupID.CostField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).costRemaining;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).costRemaining = (double)value;
	}
}
