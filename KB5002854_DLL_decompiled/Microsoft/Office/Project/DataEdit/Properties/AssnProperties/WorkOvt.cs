using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class WorkOvt : Property
{
	public WorkOvt(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_OVT_WORK", 251658247u, 3, ConversionType.Work, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).wrkOvt;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).wrkOvt = (double)value;
	}
}
