using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class WorkRemainingOvt : Property
{
	public WorkRemainingOvt(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_REM_OVT_WORK", 251658249u, 3, ConversionType.Work, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).wrkRemainingOvt;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).wrkRemainingOvt = (double)value;
	}
}
