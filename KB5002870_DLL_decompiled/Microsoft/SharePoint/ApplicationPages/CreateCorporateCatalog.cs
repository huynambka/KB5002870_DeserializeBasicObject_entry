using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class CreateCorporateCatalog : CreateSitePage
{
	private const string ManageCorporateCatalogPageUrl = "/_admin/ManageCorporateCatalog.aspx";

	private SPCorporateCuratedGalleryManagerBase galleryManager;

	protected PeopleEditor PickerUser;

	protected InputFormSection LanguageSection;

	protected InputFormControl DDLanguageFormControl;

	protected HtmlSelect DdLanguageWebTemplate;

	private int DefaultSiteCreationCompatibilityLevel => InputFormTemplatePickerControl.CompatibilityRange.DefaultCompatibilityLevel;

	private SPCorporateCuratedGalleryManagerBase GalleryManager
	{
		get
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected O, but got Unknown
			if (galleryManager == null && (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null)
			{
				galleryManager = (SPCorporateCuratedGalleryManagerBase)new SPCorporateCuratedGalleryManager(((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem);
			}
			return galleryManager;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Page.IsPostBack)
		{
			PopulateWebTemplateLanguageList();
		}
		((Control)(object)idSecondaryAdministratorSection).Visible = false;
		((Control)(object)InputFormTemplatePickerControl).Visible = false;
	}

	public new void OnContextChange(object sender, EventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
		if ((SPPersistedObject)(object)currentItem != (SPPersistedObject)null)
		{
			galleryManager = (SPCorporateCuratedGalleryManagerBase)new SPCorporateCuratedGalleryManager(currentItem);
			if (GalleryManager.HostSiteUrl != null)
			{
				SPUtility.Redirect("/_admin/ManageCorporateCatalog.aspx", (SPRedirectFlags)0, HttpContext.Current);
				return;
			}
			PickerUser.WebApplicationId = ((SPPersistedObject)currentItem).Id;
		}
		base.OnContextChange(sender, e);
	}

	protected new void BtnCreateSite_Click(object sender, EventArgs e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		if (GalleryManager != null && GalleryManager.CorporateCatalogUrl == null && base.IsValid)
		{
			SPLongOperation.Begin(new BeginOperation(CreateCorporateCatalogSite));
		}
	}

	protected new void BtnCancel_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect(base.PageToRedirectOnCancel, (SPRedirectFlags)0, HttpContext.Current);
	}

	private uint GetSelectedLanguage()
	{
		string text = DdLanguageWebTemplate.Value.Trim();
		if (string.IsNullOrEmpty(text))
		{
			return SPContext.Current.Web.Language;
		}
		return uint.Parse(text, CultureInfo.InvariantCulture);
	}

	private void GetUserGroupInfoFromResolvedEntities(out List<string> userList, out List<string> groupList, out List<SPUserInfo> userInfoList)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		userList = new List<string>();
		groupList = new List<string>();
		userInfoList = new List<SPUserInfo>();
		foreach (PickerEntity resolvedEntity in ((EntityEditor)PickerUser).ResolvedEntities)
		{
			PickerEntity val = resolvedEntity;
			if (val.EntityData.ContainsKey(PeopleInfo.SPGroupId))
			{
				groupList.Add(val.Key);
				continue;
			}
			if (val.EntityData.ContainsKey(PeopleInfo.SPUserId))
			{
				userList.Add(val.Key);
				continue;
			}
			SPUserInfo item = new SPUserInfo
			{
				LoginName = val.Key,
				Email = (string)val.EntityData[PeopleInfo.Email],
				Name = val.DisplayText,
				Notes = string.Empty
			};
			userInfoList.Add(item);
		}
	}

	private void PopulateWebTemplateLanguageList()
	{
		if (base.IsPostBack)
		{
			return;
		}
		SPWeb web = SPContext.Current.Web;
		SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(DefaultSiteCreationCompatibilityLevel);
		if (globalInstalledLanguages != null)
		{
			SortedList sortedList = new SortedList();
			int count = ((SPBaseCollection)globalInstalledLanguages).Count;
			for (int i = 0; i < count; i++)
			{
				int lCID = globalInstalledLanguages[i].LCID;
				string displayName = globalInstalledLanguages[i].DisplayName;
				ListItem listItem = new ListItem(displayName, lCID.ToString(CultureInfo.InvariantCulture));
				listItem.Selected = lCID == web.Language;
				sortedList.Add(displayName, listItem);
			}
			for (int j = 0; j < sortedList.Count; j++)
			{
				DdLanguageWebTemplate.Items.Add((ListItem)sortedList.GetByIndex(j));
			}
			if (count == 1)
			{
				DdLanguageWebTemplate.Visible = false;
				((Control)(object)DDLanguageFormControl).Visible = false;
				((Control)(object)LanguageSection).Visible = false;
			}
		}
	}

	private void CreateCorporateCatalogSite(SPLongOperation longOperation)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected O, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		string text = TxtCreateSiteTitle.Text.Trim();
		string text2 = ((TxtCreateSiteDescription.Text == null) ? null : TxtCreateSiteDescription.Text.Trim());
		string text3 = DdlWildcardInclusion.SelectedItem.Text;
		if (DdlWildcardInclusion.SelectedItem.Value[0] == '0')
		{
			text3 += TxtSiteName.Text.Trim();
		}
		uint selectedLanguage = GetSelectedLanguage();
		PickerEntity val = (PickerEntity)((EntityEditor)PickerOwner).ResolvedEntities[0];
		string key = val.Key;
		string displayText = val.DisplayText;
		string text4 = (string)val.EntityData[PeopleInfo.Email];
		string text5 = null;
		string text6 = null;
		string text7 = null;
		SPQuota val2 = null;
		val2 = (SPQuota)(object)((DdlQuotaTemplate.SelectedIndex == 0) ? null : base.GlobalAdmin.Config.QuotaTemplates[DdlQuotaTemplate.SelectedItem.Text]);
		SPMonitoredScope val3 = new SPMonitoredScope("GalleryManager.CreateHostSite()", (TraceSeverity)20, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPExecutionTimeCounter(),
			(ISPScopedPerformanceMonitor)new SPRequestUsageCounter(20)
		});
		try
		{
			GalleryManager.CreateHostSite(text3, text, text2, key, displayText, text4, text5, text6, text7, selectedLanguage, val2, false);
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		List<string> userList = null;
		List<string> groupList = null;
		List<SPUserInfo> userInfoList = null;
		GetUserGroupInfoFromResolvedEntities(out userList, out groupList, out userInfoList);
		SPMonitoredScope val4 = new SPMonitoredScope("GalleryManager.GrantReadAccessToHostSite()", (TraceSeverity)20, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPExecutionTimeCounter(),
			(ISPScopedPerformanceMonitor)new SPRequestUsageCounter(20)
		});
		try
		{
			GalleryManager.GrantReadAccessToHostSite(userList, groupList, userInfoList);
		}
		finally
		{
			((IDisposable)val4)?.Dispose();
		}
		longOperation.End("/_admin/ManageCorporateCatalog.aspx");
	}
}
