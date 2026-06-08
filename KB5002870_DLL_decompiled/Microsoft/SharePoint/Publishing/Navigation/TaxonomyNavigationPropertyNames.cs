namespace Microsoft.SharePoint.Publishing.Navigation;

internal static class TaxonomyNavigationPropertyNames
{
	public const string Title = "_Sys_Nav_Title";

	public const string HoverText = "_Sys_Nav_HoverText";

	public const string ExcludedProviders = "_Sys_Nav_ExcludedProviders";

	public const string SimpleLinkUrl = "_Sys_Nav_SimpleLinkUrl";

	public const string SimpleLinkUrlDisabled = "_Sys_Nav_SimpleLinkUrlDisabled";

	public const string AssociatedFolderUrl = "_Sys_Nav_AssociatedFolderUrl";

	public const string FriendlyUrlSegment = "_Sys_Nav_FriendlyUrlSegment";

	public const string TargetUrl = "_Sys_Nav_TargetUrl";

	public const string TargetUrlForChildTerms = "_Sys_Nav_TargetUrlForChildTerms";

	public const string CategoryImageUrl = "_Sys_Nav_CategoryImageUrl";

	public const string CatalogTargetUrl = "_Sys_Nav_CatalogTargetUrl";

	public const string CatalogTargetUrlForChildTerms = "_Sys_Nav_CatalogTargetUrlForChildTerms";

	public const string IsNavigationTermSet = "_Sys_Nav_IsNavigationTermSet";

	public const string AttachedWebPrefix = "_Sys_Nav_AttachedWeb_";

	public const string AttachedWebTimestamp = "_Sys_Nav_AttachedWeb_Timestamp";

	public const string AttachedWebSiteId = "_Sys_Nav_AttachedWeb_SiteId";

	public const string AttachedWebWebId = "_Sys_Nav_AttachedWeb_WebId";

	public const string AttachedWebOriginalUrl = "_Sys_Nav_AttachedWeb_OriginalUrl";

	public const string AttachedWebHistory = "_Sys_Nav_AttachedWebHistory";

	public const string PropertyNamePrefix = "_Sys_Nav_";

	internal static readonly string[] PropertiesSupportingAbsoluteUrls = new string[3] { "_Sys_Nav_SimpleLinkUrl", "_Sys_Nav_SimpleLinkUrlDisabled", "_Sys_Nav_CategoryImageUrl" };
}
