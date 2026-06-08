using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class TrackingMode : Property
{
	public TrackingMode(string displayname)
		: base(displayname, new PropertyAttribute("WASSN_UPDATE_TRACKING_MODE", 251658280u, 3, ConversionType.Invalid, Security.FieldGroupID.NormalField, typeof(int)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).trackingMode;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).trackingMode = (int)value;
	}
}
