using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DeployTSAppPage : LayoutsPageBase
{
	private const string s_empty = "(Empty)";

	private const string s_allManagedPaths = "ManagedPaths";

	private const string s_allSiteTemplates = "SiteTemplates";

	private const int s_maxSitesToDeploy = 1000;

	private const int PersonalSpaceTemplateId = 21;

	private const int MySiteTemplateId = 22;

	private SPTenantAppInstanceData m_tenantAppInstanceData;

	protected GroupedItemPicker ManagedPathsPicker;

	protected GroupedItemPicker SiteTemplatesPicker;

	protected TextBox SiteTextBox;

	protected Label ErrorMessageLabel;

	protected Button ButtonAddSite;

	protected Button ButtonRemoveSite;

	protected HtmlSelect SitesSelection;

	protected PlaceHolder ConfirmModeSection;

	protected PlaceHolder InputModeSection;

	protected string AppInstanceId => SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "AppId", (SPRequestParameterSource)2);

	protected string TheAppName => SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "AppTitle", (SPRequestParameterSource)2);

	protected string SourcePage => SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source", (SPRequestParameterSource)2);

	protected override bool RequireSiteAdministrator => true;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		if (SPCorporateCuratedGallerySettingsFactory.GetSettings(((UnsecuredLayoutsPageBase)this).Site).HostSiteId != ((UnsecuredLayoutsPageBase)this).Site.ID)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "TenantScopedAppNotCorporateGallerySite", new object[0]));
		}
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			SPAppInstance appInstance = GetAppInstance();
			AppRegistration val = new AppRegistration(SPServiceContext.Current);
			SPAppPrincipalWithTenantPermissions appPermissions = val.GetAppPermissions(appInstance.AppPrincipalId, (Guid?)null);
			if (appPermissions.AppInstanceId.HasValue && appPermissions.AppInstanceId.Value != appInstance.Id)
			{
				InputModeSection.Visible = false;
				ConfirmModeSection.Visible = true;
			}
			if (InputModeSection.Visible)
			{
				GetCurrentDeploymentData();
				LoadManagedPathsPicker();
				LoadSiteTemplatesPicker();
				LoadSitesSelectionBox();
			}
		}
	}

	private void GetCurrentDeploymentData()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		Guid value = SPRequestParameterUtility.GetValue<Guid>(((Page)this).Request, "AppId", (SPRequestParameterSource)2);
		m_tenantAppInstanceData = new SPTenantAppInstanceData(((UnsecuredLayoutsPageBase)this).Site, value);
	}

	private void LoadManagedPathsPicker()
	{
		IEnumerable<SPPrefix> enumerable = null;
		if (!SPGlobal.IsSPO)
		{
			SPWebApplication webApplication = ((UnsecuredLayoutsPageBase)this).Site.WebApplication;
			enumerable = (IEnumerable<SPPrefix>)webApplication.Prefixes;
		}
		SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>();
		foreach (SPPrefix item in enumerable)
		{
			string name = item.Name;
			string text = name;
			AddItemToPicker(m_tenantAppInstanceData.ManagedPaths, sortedDictionary, ManagedPathsPicker, name, text, text, "ManagedPaths");
		}
		foreach (KeyValuePair<string, string> item2 in sortedDictionary)
		{
			ManagedPathsPicker.AddSelectedItem(item2.Value, item2.Key);
		}
		ManagedPathsPicker.Comparer = new ChoiceComparerWithDefaultGroup("ManagedPaths");
	}

	private void LoadSiteTemplatesPicker()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(((UnsecuredLayoutsPageBase)this).Web.Site.CompatibilityLevel);
		uint num = Convert.ToUInt32(CultureInfo.CurrentUICulture.LCID);
		uint language = ((UnsecuredLayoutsPageBase)this).Web.Language;
		Dictionary<string, string> alreadyAddedTemplates = new Dictionary<string, string>();
		SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>();
		AddItemsForLanguage(num, sortedDictionary, alreadyAddedTemplates);
		AddItemsForLanguage(language, sortedDictionary, alreadyAddedTemplates);
		foreach (SPLanguage item in (SPBaseCollection)globalInstalledLanguages)
		{
			SPLanguage val = item;
			if (val.LCID != num && val.LCID != language)
			{
				AddItemsForLanguage(Convert.ToUInt32(val.LCID), sortedDictionary, alreadyAddedTemplates);
			}
		}
		foreach (KeyValuePair<string, string> item2 in sortedDictionary)
		{
			SiteTemplatesPicker.AddSelectedItem(item2.Value, item2.Key);
		}
		SiteTemplatesPicker.Comparer = new ChoiceComparerWithDefaultGroup("SiteTemplates");
	}

	private void AddItemsForLanguage(uint lcid, SortedDictionary<string, string> selectedItemsToAddToPicker, Dictionary<string, string> alreadyAddedTemplates)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPWebTemplateCollection webTemplates = ((UnsecuredLayoutsPageBase)this).Site.GetWebTemplates(lcid);
		foreach (SPWebTemplate item in (SPBaseCollection)webTemplates)
		{
			SPWebTemplate val = item;
			string text = SPTenantAppInstanceData.CombineWebTemplateName(val.ID, val.Configuration);
			if (!alreadyAddedTemplates.ContainsKey(text) && (!val.IsHidden || val.ID == 21 || val.ID == 22) && !(val is SPCustomWebTemplate) && !(val is SPFeatureWebTemplate))
			{
				AddItemToPicker(m_tenantAppInstanceData.SiteTemplates, selectedItemsToAddToPicker, SiteTemplatesPicker, text, val.Title, val.Description, "SiteTemplates");
				alreadyAddedTemplates[text] = text;
			}
		}
	}

	private void AddItemToPicker(List<string> selectedItems, SortedDictionary<string, string> selectedItemsToAddToPicker, GroupedItemPicker picker, string id, string name, string description, string group)
	{
		bool flag = ((selectedItems != null && selectedItems.Contains(id)) ? true : false);
		if (string.IsNullOrEmpty(id))
		{
			id = "(Empty)";
		}
		if (string.IsNullOrEmpty(name))
		{
			name = SPResource.GetString(CultureInfo.CurrentUICulture, "TenantScopedAppEmptySitePrefix", new object[0]);
		}
		picker.AddItem(id, name, description, group);
		if (flag)
		{
			selectedItemsToAddToPicker.Add(name, id);
		}
	}

	private void LoadSitesSelectionBox()
	{
		if (m_tenantAppInstanceData.SiteCollections == null)
		{
			return;
		}
		foreach (SiteCollection siteCollection in m_tenantAppInstanceData.SiteCollections)
		{
			ListItem item = new ListItem(siteCollection.Url, siteCollection.Id.ToString());
			SitesSelection.Items.Add(item);
		}
	}

	private SPAppInstance GetAppInstance()
	{
		Guid guid = new Guid(AppInstanceId);
		return SPAppCatalog.GetAppInstance(((UnsecuredLayoutsPageBase)this).Web, guid);
	}

	protected void BtnDeleteDeploymentData_Click(object sender, EventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPAppInstance appInstance = GetAppInstance();
		AppRegistrationAdmin val = new AppRegistrationAdmin(((UnsecuredLayoutsPageBase)this).Web);
		val.UpdateAppDeploymentData(appInstance.AppPrincipalId, (Guid?)null, (string)null);
		InputModeSection.Visible = true;
		ConfirmModeSection.Visible = false;
		GetCurrentDeploymentData();
		LoadManagedPathsPicker();
		LoadSiteTemplatesPicker();
		LoadSitesSelectionBox();
	}

	protected void ButtonAddSite_Click(object sender, EventArgs e)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		if (SitesSelection.Items.Count >= 1000)
		{
			ErrorMessageLabel.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "TenantScopedAppTooManySitesDeployed", new object[1] { 1000 });
			return;
		}
		bool flag = false;
		Guid guid = Guid.Empty;
		string text = SiteTextBox.Text.TrimStart(' ').TrimEnd(' ');
		try
		{
			SPSite val = new SPSite(text);
			try
			{
				SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(((UnsecuredLayoutsPageBase)this).Site);
				SPCorporateCuratedGallerySettingsBase settings2 = SPCorporateCuratedGallerySettingsFactory.GetSettings(val);
				if (settings.HostSiteId == settings2.HostSiteId)
				{
					Uri uri = new Uri(text);
					Uri uri2 = new Uri(val.Url);
					if (uri.Scheme == uri2.Scheme && uri.Port == uri2.Port && uri.Host == uri2.Host)
					{
						flag = true;
						text = val.Url;
						guid = val.ID;
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch
		{
		}
		if (flag)
		{
			ListItem item = new ListItem(text, guid.ToString());
			ListItemCollection items = SitesSelection.Items;
			int i;
			for (i = 0; i < items.Count; i++)
			{
				int num = string.Compare(items[i].Text, text, StringComparison.OrdinalIgnoreCase);
				if (num == 0)
				{
					ErrorMessageLabel.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "TenantScopedAppSiteAlreadyIncluded", new object[0]);
					return;
				}
				if (num > 0)
				{
					break;
				}
			}
			items.Insert(i, item);
			SiteTextBox.Text = "";
		}
		else
		{
			ErrorMessageLabel.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "TenantScopedAppInvalidSite", new object[0]);
		}
	}

	protected void ButtonRemoveSite_Click(object sender, EventArgs e)
	{
		ListItemCollection items = SitesSelection.Items;
		for (int num = items.Count - 1; num >= 0; num--)
		{
			if (items[num].Selected)
			{
				items.RemoveAt(num);
			}
		}
	}

	protected void Update(object o, EventArgs e)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest() || !((UnsecuredLayoutsPageBase)this).Web.UserIsSiteAdmin)
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		GetSelectedTenantAppInstanceData(out var managedPaths, out var siteTemplates, out var siteCollections);
		Guid value = SPRequestParameterUtility.GetValue<Guid>(((Page)this).Request, "AppId", (SPRequestParameterSource)2);
		SPAppInstance appInstance = GetAppInstance();
		string text = null;
		if (managedPaths.Count != 0 || siteTemplates.Count != 0 || siteCollections.Count != 0)
		{
			SPTenantAppInstanceData val = new SPTenantAppInstanceData(managedPaths, siteTemplates, siteCollections);
			val.SetWebPermission(((UnsecuredLayoutsPageBase)this).Web, appInstance);
			text = SPUtilityInternal.GetDataContractObjectAsXmlString((object)val);
		}
		SprocWrappers.SetTenantAppDataOnAppInstance(((UnsecuredLayoutsPageBase)this).Site.SqlSession, ((UnsecuredLayoutsPageBase)this).Site.ID, value, text);
		AppRegistrationAdmin val2 = new AppRegistrationAdmin(((UnsecuredLayoutsPageBase)this).Web);
		val2.UpdateAppDeploymentData(appInstance.AppPrincipalId, (Guid?)appInstance.Id, text);
		SPUtility.Redirect("viewlsts.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	private void GetSelectedTenantAppInstanceData(out List<string> managedPaths, out List<string> siteTemplates, out ListItemCollection siteCollections)
	{
		managedPaths = GetSelectedManagedPaths();
		siteTemplates = GetSelectedSiteTemplates();
		siteCollections = GetSelectedSiteCollections();
	}

	private List<string> GetSelectedManagedPaths()
	{
		return GetSelectedIdsAsListOfStrings(ManagedPathsPicker.SelectedIds);
	}

	private List<string> GetSelectedSiteTemplates()
	{
		return GetSelectedIdsAsListOfStrings(SiteTemplatesPicker.SelectedIds);
	}

	private List<string> GetSelectedIdsAsListOfStrings(ICollection selectedIds)
	{
		List<string> list = new List<string>();
		foreach (string selectedId in selectedIds)
		{
			list.Add((selectedId == "(Empty)") ? "" : selectedId);
		}
		return list;
	}

	private ListItemCollection GetSelectedSiteCollections()
	{
		return SitesSelection.Items;
	}
}
