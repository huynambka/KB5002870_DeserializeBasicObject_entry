using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class WorkActual : Property
{
	public WorkActual(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_ACT_WORK", 251658250u, 3, ConversionType.Work, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).wrkActual;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).wrkActual = (double)value;
	}
}
