using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ImportSearchConfiguration : SearchObjectAdminPageBase
{
	protected PageLevelError pageLevelError;

	protected Literal pageTitle;

	protected Literal pageTitleInTitleArea;

	protected HtmlInputFile inputFile;

	protected Label importMessage;

	private SearchObjectLevel level;

	private string requestedLevel;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		DataVerification.ThrowIfNull(((Control)(object)this).Page.Request, "request");
		requestedLevel = ((Control)(object)this).Page.Request["level"];
		SearchObjectAdminPageBase.GetSearchObjectLevel(requestedLevel, out level);
	}

	protected override void OnLoad(EventArgs args)
	{
		((LayoutsPageBase)this).OnLoad(args);
		if (((Page)(object)this).IsPostBack)
		{
			SPUtility.ValidateFormDigest();
		}
		string text = ((Control)(object)this).Page.Request["Status"];
		if (text != null)
		{
			importMessage.Text = SPHttpUtility.HtmlEncode(text);
		}
		pageTitle.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ImportSearchConfiguration_PageTitle_Text));
		pageTitleInTitleArea.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ImportSearchConfiguration_PageTitle_Text));
	}

	protected void ButtonImport_Click(object sender, EventArgs e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (inputFile == null)
		{
			importMessage.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.ImportSearchConfiguration_IncorrectFile));
			return;
		}
		SPLongOperation.Begin((BeginOperation)delegate(SPLongOperation longOperation)
		{
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Expected O, but got Unknown
			EnsureSearchConfigFeatureActivated();
			string text = "$Resources:Microsoft.Office.Server.Search,SearchConfigList_Name";
			string localizedString = SPUtility.GetLocalizedString(text, (string)null, SPContext.Current.Web.Language);
			SPList obj = SPContext.Current.Web.Lists.TryGetList(localizedString);
			SPList val = ((obj is SPDocumentLibrary) ? obj : null);
			if (val == null)
			{
				throw new SPException(StringResourceManager.GetString(LocStringId.ImportSearchConfiguration_ListDoesNotExist_Text));
			}
			HttpPostedFile httpPostedFile = inputFile.PostedFile;
			if (httpPostedFile == null && ((Page)(object)this).Request.Files.Count > 0)
			{
				httpPostedFile = ((Page)(object)this).Request.Files[0];
			}
			string leafName = GetLeafName(httpPostedFile.FileName);
			SPFileCollectionAddParameters val2 = new SPFileCollectionAddParameters();
			val2.Overwrite = true;
			SPFile val3 = val.RootFolder.Files.Add(leafName, httpPostedFile.InputStream, val2);
			SPListItem item = val3.Item;
			((SPItem)item)["Status"] = StringResourceManager.GetString(LocStringId.ImportSearchConfiguration_EventReceiver_Default);
			((SPItem)item)["Scope"] = level;
			((SPItem)item)["ConfigNotes"] = string.Empty;
			((SPItem)item).Update();
			longOperation.End(val.RootFolder.ServerRelativeUrl, (SPRedirectFlags)1, HttpContext.Current, "");
		});
	}

	private static string GetLeafName(string s)
	{
		int num = s.LastIndexOf('\\');
		if (num >= 0)
		{
			return s.Substring(num + 1);
		}
		return s;
	}

	private static void EnsureSearchConfigFeatureActivated()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		Guid searchConfigurationSettingsFieldsFeatureId = SearchConfigurationPortability.SearchConfigurationSettingsFieldsFeatureId;
		Guid searchConfigurationSettingsContentTypeFeatureId = SearchConfigurationPortability.SearchConfigurationSettingsContentTypeFeatureId;
		Guid searchConfigurationSettingsListTemplateFeatureId = SearchConfigurationPortability.SearchConfigurationSettingsListTemplateFeatureId;
		Guid searchConfigurationSettingsListFeatureId = SearchConfigurationPortability.SearchConfigurationSettingsListFeatureId;
		ULS.SendTraceTag(2364739u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Ensuring that SearchConfig List feature is activated..");
		SPFeatureDefinitionCollection installedFeatures = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				installedFeatures = local.FeatureDefinitions;
			}
			else
			{
				ULS.SendTraceTag(2364740u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Search config settings - SPFarm.Local returned null!");
			}
		});
		if (installedFeatures == null)
		{
			return;
		}
		if ((SPPersistedObject)(object)installedFeatures[searchConfigurationSettingsFieldsFeatureId] != (SPPersistedObject)null && (SPPersistedObject)(object)installedFeatures[searchConfigurationSettingsContentTypeFeatureId] != (SPPersistedObject)null && (SPPersistedObject)(object)installedFeatures[searchConfigurationSettingsListTemplateFeatureId] != (SPPersistedObject)null && (SPPersistedObject)(object)installedFeatures[searchConfigurationSettingsListFeatureId] != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(2364741u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search config settings features are installed. Verifying activation.");
			SPFeatureCollection features = SPContext.Current.Web.Features;
			if (features[searchConfigurationSettingsListFeatureId] != null)
			{
				ULS.SendTraceTag(2483975u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search config list already exists in the web.");
				return;
			}
			bool flag = EnableSearchConfigSettings.ActivateFeature(features, searchConfigurationSettingsFieldsFeatureId);
			if (flag)
			{
				flag = EnableSearchConfigSettings.ActivateFeature(features, searchConfigurationSettingsContentTypeFeatureId);
			}
			if (flag)
			{
				flag = EnableSearchConfigSettings.ActivateFeature(features, searchConfigurationSettingsListTemplateFeatureId);
			}
			if (flag)
			{
				flag = EnableSearchConfigSettings.ActivateFeature(features, searchConfigurationSettingsListFeatureId);
			}
		}
		else
		{
			ULS.SendTraceTag(2364742u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Search config settings features are not installed.");
		}
	}
}
