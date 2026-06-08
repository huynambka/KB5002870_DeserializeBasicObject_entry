using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Xml.Serialization;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:PeopleRefinementWebPart")]
public class PeopleRefinementWebPart : RefinementWebPart, IDesignTimeHtmlProvider
{
	private const string _PeopleDefaultConfiguration = "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<FilterCategories>\r\n  <Category\r\n    Title=\"{0}\"\r\n    Description=\"{1}\"\r\n    Type=\"Microsoft.Office.Server.Search.WebControls.RankingModelFilterGenerator\"\r\n    MetadataThreshold=\"3\"\r\n    NumberOfFiltersToDisplay=\"3\"    \r\n    ShowMoreLink=\"False\"\r\n    MappedProperty=\"\"/>\r\n  <Category\r\n    Title=\"spshjobtitle\"\r\n    Description=\"{2}\"\r\n    Type=\"Microsoft.Office.Server.Search.WebControls.TaxonomyFilterGenerator\"\r\n    MetadataThreshold=\"3\"\r\n    NumberOfFiltersToDisplay=\"3\"\r\n    MaxNumberOfFilters=\"50\"    \r\n    ShowMoreLink=\"True\"\r\n    MappedProperty=\"ows_MetadataFacetInfo\"\r\n    MoreLinkText=\"{7}\"    \r\n    LessLinkText=\"{8}\"/> \r\n  <Category    \r\n    Title=\"{3}\"    \r\n    Description=\"{4}\"    \r\n    Type=\"Microsoft.Office.Server.Search.WebControls.ManagedPropertyFilterGenerator\"    \r\n    MetadataThreshold=\"5\"    \r\n    NumberOfFiltersToDisplay=\"4\"    \r\n    MaxNumberOfFilters=\"50\"    \r\n    SortBy=\"Frequency\"    \r\n    SortDirection=\"Descending\"\r\n    SortByForMoreFilters=\"Name\"\r\n    SortDirectionForMoreFilters=\"Ascending\"\r\n    ShowMoreLink=\"True\"    \r\n    MappedProperty=\"OrgNames\"    \r\n    MoreLinkText=\"{7}\"    \r\n    LessLinkText=\"{8}\"/> \r\n  <Category\r\n    Title=\"{5}\"\r\n    Description=\"{6}\"\r\n    Type=\"Microsoft.Office.Server.Search.WebControls.TaxonomyFilterGenerator\"\r\n    MetadataThreshold=\"3\"\r\n    NumberOfFiltersToDisplay=\"3\"\r\n    MaxNumberOfFilters=\"50\"    \r\n    ShowMoreLink=\"True\"\r\n    MappedProperty=\"ows_MetadataFacetInfo\"\r\n    MoreLinkText=\"{7}\"    \r\n    LessLinkText=\"{8}\"/> \r\n</FilterCategories>";

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		return WebPartPlatform.Current.GetLocResourceString(LocStringId.PeopleSearch_DesignTimeFiller_Text);
	}

	public override string GetDefaultConfiguration(Location location)
	{
		return string.Format(CultureInfo.CurrentUICulture, "<?xml version=\"1.0\" encoding=\"utf-8\"?>\r\n<FilterCategories>\r\n  <Category\r\n    Title=\"{0}\"\r\n    Description=\"{1}\"\r\n    Type=\"Microsoft.Office.Server.Search.WebControls.RankingModelFilterGenerator\"\r\n    MetadataThreshold=\"3\"\r\n    NumberOfFiltersToDisplay=\"3\"    \r\n    ShowMoreLink=\"False\"\r\n    MappedProperty=\"\"/>\r\n  <Category\r\n    Title=\"spshjobtitle\"\r\n    Description=\"{2}\"\r\n    Type=\"Microsoft.Office.Server.Search.WebControls.TaxonomyFilterGenerator\"\r\n    MetadataThreshold=\"3\"\r\n    NumberOfFiltersToDisplay=\"3\"\r\n    MaxNumberOfFilters=\"50\"    \r\n    ShowMoreLink=\"True\"\r\n    MappedProperty=\"ows_MetadataFacetInfo\"\r\n    MoreLinkText=\"{7}\"    \r\n    LessLinkText=\"{8}\"/> \r\n  <Category    \r\n    Title=\"{3}\"    \r\n    Description=\"{4}\"    \r\n    Type=\"Microsoft.Office.Server.Search.WebControls.ManagedPropertyFilterGenerator\"    \r\n    MetadataThreshold=\"5\"    \r\n    NumberOfFiltersToDisplay=\"4\"    \r\n    MaxNumberOfFilters=\"50\"    \r\n    SortBy=\"Frequency\"    \r\n    SortDirection=\"Descending\"\r\n    SortByForMoreFilters=\"Name\"\r\n    SortDirectionForMoreFilters=\"Ascending\"\r\n    ShowMoreLink=\"True\"    \r\n    MappedProperty=\"OrgNames\"    \r\n    MoreLinkText=\"{7}\"    \r\n    LessLinkText=\"{8}\"/> \r\n  <Category\r\n    Title=\"{5}\"\r\n    Description=\"{6}\"\r\n    Type=\"Microsoft.Office.Server.Search.WebControls.TaxonomyFilterGenerator\"\r\n    MetadataThreshold=\"3\"\r\n    NumberOfFiltersToDisplay=\"3\"\r\n    MaxNumberOfFilters=\"50\"    \r\n    ShowMoreLink=\"True\"\r\n    MappedProperty=\"ows_MetadataFacetInfo\"\r\n    MoreLinkText=\"{7}\"    \r\n    LessLinkText=\"{8}\"/> \r\n</FilterCategories>", SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.RefinementPanel_OOBConfig_Focus)), SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.RefinementPanel_OOBConfig_FocusDescription)), SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.RefinementPanel_OOBConfig_JobTitleDescription)), SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.RefinementPanel_OOBConfig_Organization)), SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.RefinementPanel_OOBConfig_OrganizationDescription)), SPHttpUtility.HtmlEncode("Managed Metadata Columns"), SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.RefinementPanel_OOBConfig_ManagedMetadataDescription)), SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.RefinementPanel_OOBConfig_MoreLinkLabel)), SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.RefinementPanel_OOBConfig_LessLinkLabel)));
	}
}
