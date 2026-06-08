using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class WorkRemaining : Property
{
	public WorkRemaining(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_REM_WORK", 251658248u, 3, ConversionType.Work, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).wrkRemaining;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).wrkRemaining = (double)value;
	}
}
