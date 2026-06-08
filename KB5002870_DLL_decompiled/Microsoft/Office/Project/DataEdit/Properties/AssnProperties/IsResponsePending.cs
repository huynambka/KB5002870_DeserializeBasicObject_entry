using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class IsResponsePending : Property
{
	public IsResponsePending(string displayname)
		: base(displayname, new PropertyAttribute("ASSN_RESPONSE_PENDING", 251658298u, 3, ConversionType.BOOL, Security.FieldGroupID.NormalField, typeof(bool)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).fResponsePending;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).fResponsePending = (bool)value;
	}
}
