using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AccessRequestsPermissionLevelField : SPFieldNumber
{
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = new AccessRequestsPermissionLevelFieldControl();
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	public AccessRequestsPermissionLevelField(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public AccessRequestsPermissionLevelField(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	public override string GetValidatedString(object value)
	{
		string value2 = value?.ToString();
		if (base.Required && string.IsNullOrEmpty(value2))
		{
			throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentCulture, "AccessRequestsPermissionLevelFieldRequired", base.Title));
		}
		if (!SPAccessRequestsUtility.TryParseValueAsInt(value, out var _))
		{
			throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentCulture, "AccessRequestsPermissionLevelFieldValueMustBeInteger", base.Title));
		}
		return base.GetValidatedString(value);
	}
}
