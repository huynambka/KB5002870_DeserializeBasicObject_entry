using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class PickerSettingsPropertyNames
{
	public const string AllowEmailAddresses = "AllowEmailAddresses";

	public const string AllowOnlyEmailAddresses = "AllowOnlyEmailAddresses";

	public const string PrincipalAccountType = "PrincipalAccountType";

	public const string PrincipalSource = "PrincipalSource";

	public const string QuerySettings = "QuerySettings";

	public const string VisibleSuggestions = "VisibleSuggestions";
}
