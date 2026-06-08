using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class WorkActualOvt : Property
{
	public WorkActualOvt(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_ACT_OVT_WORK", 251658251u, 3, ConversionType.Work, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).wrkActualOvt;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).wrkActualOvt = (double)value;
	}
}
