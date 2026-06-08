using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RatingCountField : SPFieldNumber
{
	public override BaseFieldControl FieldRenderingControl => (BaseFieldControl)(object)new RatingCountFieldControl();

	public RatingCountField(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public RatingCountField(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	public override string GetValidatedString(object value)
	{
		return Convert.ToString(value, CultureInfo.InvariantCulture);
	}
}
