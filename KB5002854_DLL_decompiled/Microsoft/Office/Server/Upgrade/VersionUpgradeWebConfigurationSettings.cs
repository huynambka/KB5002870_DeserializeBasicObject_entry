using System.Globalization;
using System.Xml;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Upgrade;

[TargetSchemaVersion("13.0.1.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.9999.0")]
internal class VersionUpgradeWebConfigurationSettings : WebConfigurationSettings
{
	private const string OfficeServerAssembly = "Microsoft.Office.Server";

	private const string OfficeServerUIAssembly = "Microsoft.Office.Server.UI";

	private const string OfficeServerFilterControlsAssembly = "Microsoft.Office.Server.FilterControls";

	private const string OfficeServerUserProfilesAssembly = "Microsoft.Office.Server.UserProfiles";

	private const string SharePointTaxonomyAssembly = "Microsoft.SharePoint.Taxonomy";

	private const string OfficeServerStateModuleName = "StateModule";

	private const string OfficeServerWebControlsNamespace = "Microsoft.Office.Server.WebControls";

	private const string OfficeServerWebControlsFieldTypesNamespace = "Microsoft.Office.Server.WebControls.FieldTypes";

	private const string OfficeServerWebNamespace = "Microsoft.Office.Server.Web";

	private const string OfficeServerAdministrationNamespace = "Microsoft.Office.Server.Administration";

	private const string SharePointPortalWebControlsNamespace = "Microsoft.SharePoint.Portal.WebControls";

	private const string OfficeServerAssemblyRedirectMergeActionId = "D318E399-6D35-49A7-9CFC-630659161272";

	private const string OfficeServerUIAssemblyRedirectMergeActionId = "BFF41E71-268C-4832-A6B1-E67B1A848646";

	private const string FilterControlsSafeControlsMergeActionId = "5EF800BC-356E-4c06-A052-DC2ED31B4796";

	private const string ExcelWebServiceMaxJsonLengthMergeActionId = "4C21F1AE-EF75-4de8-A6F8-EE2203042A26";

	private const string MetadataServiceJsonConverterMergeActionId = "00E22A78-33FF-41ac-B0FB-EE46D1636E22";

	public override string Description => "Upgrade MOSS components version and settings in Web Application's Configuration File.";

	protected string OsrvWebConfigSourceFile => SPUtility.GetCurrentGenericSetupPath("config\\webconfig.osrv.xml");

	protected string FilterControlsWebConfigSourceFile => SPUtility.GetCurrentGenericSetupPath("config\\webconfig.FilterControls.xml");

	public override void Upgrade()
	{
		((SPAction)this).Log.InfoTag(2467553u, string.Format(CultureInfo.InvariantCulture, "Web.config located at {0}", new object[1] { base.ApplicationWebConfigurationPath }));
		string oldVersion = "12.0.0.0";
		((SPAction)this).Log.InfoTag(2467554u, "Ensure Office Server Web controls are marked safe");
		XmlNode safeControlsNode = base.SafeControlsNode;
		m_WebConfigurationModified |= EnsureSafeControlNode(safeControlsNode, "Microsoft.Office.Server, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.Office.Server.WebControls", "*");
		m_WebConfigurationModified |= EnsureSafeControlNode(safeControlsNode, "Microsoft.Office.Server, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.Office.Server.WebControls.FieldTypes", "*");
		m_WebConfigurationModified |= EnsureSafeControlNode(safeControlsNode, "Microsoft.Office.Server.UI, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.Office.Server.WebControls", "*");
		m_WebConfigurationModified |= EnsureSafeControlNode(safeControlsNode, "Microsoft.Office.Server.FilterControls, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.SharePoint.Portal.WebControls", "*");
		m_WebConfigurationModified |= EnsureSafeControlNode(safeControlsNode, "Microsoft.Office.Server.UserProfiles, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", "Microsoft.Office.Server.WebControls.FieldTypes", "*");
		((SPAction)this).Log.InfoTag(2467555u, "Adding/updating runtime assembly bindings");
		m_WebConfigurationModified |= EnsureRedirectionEntry(base.RuntimeAssemblyBindingNode, "Microsoft.Office.Server", "71e9bce111e9429c", "neutral", oldVersion, "16.0.0.0");
		m_WebConfigurationModified |= EnsureRedirectionEntry(base.RuntimeAssemblyBindingNode, "Microsoft.Office.Server.UI", "71e9bce111e9429c", "neutral", oldVersion, "16.0.0.0");
		((SPAction)this).Log.InfoTag(2467584u, "Update office server site map providers version");
		m_WebConfigurationModified |= FixAssemblyVersion("configuration/system.web/siteMap/providers/add", "type", "Microsoft.Office.Server.UI", oldVersion, "16.0.0.0");
		XmlNode mergedActionsNode = base.MergedActionsNode;
		((SPAction)this).Log.InfoTag(2467585u, "Ensure Office Server Assembly bindings merge action Id exists");
		m_WebConfigurationModified |= EnsureMergedActionId(mergedActionsNode, "D318E399-6D35-49A7-9CFC-630659161272", OsrvWebConfigSourceFile, forceUpdate: true);
		((SPAction)this).Log.InfoTag(2467586u, "Ensure Office Server UI Assembly bindings merge action Id exists");
		m_WebConfigurationModified |= EnsureMergedActionId(mergedActionsNode, "BFF41E71-268C-4832-A6B1-E67B1A848646", OsrvWebConfigSourceFile, forceUpdate: true);
		((SPAction)this).Log.InfoTag(2467587u, "Ensure FilterControls SafeControls merge action Id exists");
		m_WebConfigurationModified |= EnsureMergedActionId(mergedActionsNode, "5EF800BC-356E-4c06-A052-DC2ED31B4796", FilterControlsWebConfigSourceFile, forceUpdate: true);
		if (!SearchHelper.IsSearchSKU)
		{
			((SPAction)this).Log.InfoTag(2467588u, "Adding Taxonomy JavaScript Converter");
			int maximumJsonLength = 5000000;
			m_WebConfigurationModified |= EnsureJavaScriptConverter("TermStoreGenericObjectConverter", "Microsoft.SharePoint.Taxonomy.WebServices.TermStoreGenericObjectConverter, Microsoft.SharePoint.Taxonomy, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", maximumJsonLength);
			((SPAction)this).Log.InfoTag(2467589u, "Ensure Excel Web Service setting max Json length merge action Id exists");
			m_WebConfigurationModified |= EnsureMergedActionId(mergedActionsNode, "4C21F1AE-EF75-4de8-A6F8-EE2203042A26", OsrvWebConfigSourceFile, forceUpdate: true);
			((SPAction)this).Log.InfoTag(2467590u, "Ensure Metadata Web Service Javascript Converter merge action Id exists");
			m_WebConfigurationModified |= EnsureMergedActionId(mergedActionsNode, "00E22A78-33FF-41ac-B0FB-EE46D1636E22", OsrvWebConfigSourceFile, forceUpdate: true);
		}
	}
}
