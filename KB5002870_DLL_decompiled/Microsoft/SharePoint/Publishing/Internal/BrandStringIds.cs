using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class BrandStringIds
{
	public const string BaseWebApplicationFeatureTitle = "BaseWebApplicationFeatureTitle";

	public const string IppConverterSettingsAssetPickerLabel = "IppConverterSettingsAssetPickerLabel";

	public const string IppConverterSettingsDescription = "IppConverterSettingsDescription";

	public const string IppConverterSettingsTitle = "IppConverterSettingsTitle";

	public const string MigErrorInvalidEmbededUrlNameDescription = "MigErrorInvalidEmbededUrlNameDescription";

	public const string MigErrorInvalidNameDescription = "MigErrorInvalidNameDescription";

	public const string MigErrorInvalidWebName = "MigErrorInvalidWebName";

	public const string MigErrorPDPlaceholderRecommendation = "MigErrorPDPlaceholderRecommendation";

	public const string MigErrorPlaceholderInvalidChar = "MigErrorPlaceholderInvalidChar";

	public const string PublishingUberSiteFeatureTitle = "PublishingUberSiteFeatureTitle";

	public const string SecurityErrorNotFarmAdmin = "SecurityErrorNotFarmAdmin";
}
