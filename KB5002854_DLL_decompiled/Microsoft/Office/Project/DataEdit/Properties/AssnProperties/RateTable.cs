using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class RateTable : Property
{
	public RateTable(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_COST_RATE_TABLE", 251658272u, 3, ConversionType.RateTable, Security.FieldGroupID.CostField, typeof(short)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).rateTable;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).rateTable = (short)value;
	}
}
