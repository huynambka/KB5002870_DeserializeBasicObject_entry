using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class CostIsValid : Property
{
	public CostIsValid(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_COST_IS_VALID", 251658268u, 3, ConversionType.BOOL, Security.FieldGroupID.NormalField, typeof(bool)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).fCostIsValid;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).fCostIsValid = (bool)value;
	}
}
