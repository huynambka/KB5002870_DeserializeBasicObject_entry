using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Properties.AssnProperties;

internal class ApprovalStatus : Property
{
	public ApprovalStatus(string displayname)
		: base(displayname, new PropertyAttribute("WASSN_ACTUALS_PENDING", 251658290u, 3, ConversionType.Invalid, Security.FieldGroupID.NormalField, typeof(int)))
	{
	}

	public override object GetValue(object component)
	{
		return ((IAssnData)component).approvalStatus;
	}

	public override void SetValue(object component, object value)
	{
		((IAssnData)component).approvalStatus = (int)value;
	}
}
