using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class RemovedByRes : Property
{
	public RemovedByRes(string displayname)
		: base(displayname, new PropertyAttribute("WASSN_REMOVED_BY_RES", 251658293u, 3, ConversionType.BOOL, Security.FieldGroupID.NormalField, typeof(bool)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).fRemovedByRes;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).fRemovedByRes = (bool)value;
	}
}
