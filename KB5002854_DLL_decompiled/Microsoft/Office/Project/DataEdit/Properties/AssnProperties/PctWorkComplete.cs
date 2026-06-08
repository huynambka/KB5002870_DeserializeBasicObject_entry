using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class PctWorkComplete : Property
{
	public PctWorkComplete(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_PCT_WORK_COMPLETE", 251658274u, 3, ConversionType.Percent, Security.FieldGroupID.NormalField, typeof(double)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).pctWrkComplete;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).pctWrkComplete = (double)value;
	}
}
