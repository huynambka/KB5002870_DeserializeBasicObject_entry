using System;

namespace Microsoft.SharePoint.AutoHostedAppLicensing;

internal class AutoHostedAppLicensingConstants
{
	internal const string AutohostedAppLincensesAssignedName = "AutohostedAppLicensingField";

	internal const string AutohostedAppLicensingListHeaderControlId = "AutohostedLicensingListHeaderControl";

	internal static readonly Guid AutoHostedAppLicensesAssignedFieldID = new Guid("{80bde541-f55e-4fcb-8ab9-3909a09b54a2}");

	internal static readonly Guid AutoHostedAppLicensesFeatureID = new Guid("{fa7cefd8-5595-4d68-84fa-fe2d9e693de7}");
}
