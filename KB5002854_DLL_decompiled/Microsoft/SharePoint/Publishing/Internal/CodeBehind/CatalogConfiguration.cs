using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class CatalogConfiguration : BasePublishingPage
{
	private const string Modeparam = "mode";

	private const string TaxonomyTimerJobName = "UpdateHiddenListJobDefinition";

	private const string TimeStampColumnName = "TimeStamp";

	private const string FullScheduleInfoColumnName = "FullScheduleInfo";

	private const string IncrementalScheduleInfoColumnName = "IncrementalScheduleInfo";

	private const string ContinuousCrawlIntervalColumnName = "ContinuousCrawlInterval";

	private const string ContinuousCrawlStatusColumnName = "ContinuousCrawlStatus";

	private const string AnonymousStatusOn = "on";

	private const string AnonymousStatusOff = "off";

	protected SPPageStatusSetter pageStatus;

	protected InputFormSection catalogPublishSection;

	protected SPHtmlSelect pkselectCandidate;

	protected SPHtmlSelect pkselectResult;

	protected GroupedItemPicker fieldPicker;

	protected DropDownList taxonomyFieldDropdown;

	protected TaxonomyWebTaggingControl displayNavTermControl;

	protected InputFormCheckBox publishCatalog;

	protected InputFormCheckBox allowAnonymous;

	protected System.Web.UI.WebControls.Label taxonomyTimerJobSchedule;

	protected System.Web.UI.WebControls.Label taxonomyTimerLastRunTime;

	protected System.Web.UI.WebControls.Label crawlerInfo;

	protected System.Web.UI.WebControls.Label crawlingIsNotEnabledCrawlInfo;

	protected System.Web.UI.WebControls.Label fullCrawlSchedule;

	protected System.Web.UI.WebControls.Label incrementalCrawlSchedule;

	protected System.Web.UI.WebControls.Label continuousCrawlSchedule;

	protected System.Web.UI.WebControls.Label anonymousAccessState;

	protected Button anonymousChangeButton;

	protected HiddenField anonymousStatus;

	protected System.Web.UI.WebControls.Label crawlingInfoRetriveError;

	protected System.Web.UI.WebControls.Label taxonomyInfoRetriveError;

	protected Table taxonomyInfoTable;

	protected Table crawlerInfoTable;

	private SPList ctxList;

	private bool IsAddMode
	{
		get
		{
			string text = ((Page)(object)this).Request.QueryString["mode"];
			if (text != null)
			{
				return string.Compare(text, "Add", StringComparison.OrdinalIgnoreCase) == 0;
			}
			return false;
		}
	}

	private SPList ContextList
	{
		get
		{
			if (ctxList == null && !CommonUtilities.TryGetListByInternalID(((UnsecuredLayoutsPageBase)this).Web, new Guid(((Page)(object)this).Request.QueryString.GetValues("list")[0]), out ctxList))
			{
				throw new ArgumentException(Resources.GetString("ContextListMissing"));
			}
			return ctxList;
		}
	}

	protected override bool RequireSiteAdministrator => true;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)1107298304;

	private List<CatalogTaxonomyFieldSettings> taxFields
	{
		get
		{
			if (((Control)(object)this).ViewState["TaxFieldSettingsKey"] == null)
			{
				((Control)(object)this).ViewState["TaxFieldSettingsKey"] = new List<CatalogTaxonomyFieldSettings>();
			}
			return ((Control)(object)this).ViewState["TaxFieldSettingsKey"] as List<CatalogTaxonomyFieldSettings>;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!((Page)(object)this).IsPostBack)
		{
			if (((UnsecuredLayoutsPageBase)this).Site.Features[FeatureIds.CrossSitePublishing] == null)
			{
				throw new InvalidOperationException(Resources.GetString("MissingCrossSitePublishingFeatureError"));
			}
			((CheckBox)(object)publishCatalog).Checked = PublishingCatalogUtility.GetIsPublishingCatalog(ContextList) || IsAddMode;
			SPUserEngagement.WriteLog("XSitePublishing_CatalogConfiguration", (Dictionary<string, object>)null);
			PopulateDropDowns();
			if (!((CheckBox)(object)publishCatalog).Checked)
			{
				SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(CatalogConfiguration), "DisableAnonymButton", "DisableAnonymousButton();");
				taxonomyFieldDropdown.Enabled = false;
				((HtmlControl)(object)pkselectCandidate).Disabled = true;
			}
			if (ContextList.NoCrawl)
			{
				crawlingIsNotEnabledCrawlInfo.Visible = true;
				crawlerInfoTable.Visible = false;
				((WebControl)(object)publishCatalog).Enabled = false;
				anonymousChangeButton.Enabled = false;
			}
			else
			{
				crawlingIsNotEnabledCrawlInfo.Visible = false;
				crawlerInfoTable.Visible = true;
				SetCrawlTransparencySectionState();
			}
			SetTaxonomySectionState();
			SetAnonymousSectionState();
			((Control)(object)catalogPublishSection).Visible = !IsAddMode;
			string cancelUrl = (FinishUrl = ((Page)(object)this).Request.QueryString["Source"]);
			CancelUrl = cancelUrl;
			crawlingIsNotEnabledCrawlInfo.Text = string.Format(CultureInfo.CurrentUICulture, GetCmsResourceString("aboutcatalog_searchcrawlingnotenabledcrawlsection_note", isEncoded: false), new object[1] { ContextList.ID });
			crawlingInfoRetriveError.Text = GetCmsResourceString("aboutcatalog_proxyservercallerror", isEncoded: true);
			taxonomyInfoRetriveError.Text = GetCmsResourceString("aboutcatalog_notaxonomydata_status", isEncoded: true);
		}
	}

	protected string GetCmsResourceString(string key, bool isEncoded)
	{
		if (!isEncoded)
		{
			return SPHttpUtility.NoEncode((string)((TemplateControl)(object)this).GetGlobalResourceObject("cms", key));
		}
		return SPHttpUtility.HtmlEncode((string)((TemplateControl)(object)this).GetGlobalResourceObject("cms", key));
	}

	private void SetCrawlTransparencySectionState()
	{
		SearchServiceApplicationProxy val = null;
		try
		{
			ISearchServiceApplication proxy = SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
			val = (SearchServiceApplicationProxy)(object)((proxy is SearchServiceApplicationProxy) ? proxy : null);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2208007u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Failed to connect to SSA proxy. {0}", ex);
			crawlerInfoTable.Visible = false;
			crawlingInfoRetriveError.Visible = true;
		}
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			Guid guid = ((SPContext.Current.Site.SiteSubscription != null) ? SPSiteSubscriptionIdentifier.op_Implicit(SPContext.Current.Site.SiteSubscription.Id) : Guid.Empty);
			DataTable dataTable = null;
			try
			{
				dataTable = val.GetListCrawlInfo(guid, SPContext.Current.Site.MakeFullUrl(ContextList.RootFolder.Url));
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(2208008u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Failed to call GetListCrawlInfo method from proxy. {0}", ex2);
				crawlerInfoTable.Visible = false;
				crawlingInfoRetriveError.Visible = true;
			}
			if (dataTable != null)
			{
				crawlerInfo.Text = ((dataTable.Rows.Count != 0) ? SPContext.Current.Web.RegionalSettings.TimeZone.UTCToLocalTime((DateTime)dataTable.Rows[0]["TimeStamp"]).ToString(CultureInfo.CurrentCulture) : GetCmsResourceString("aboutcatalog_catalognocrawlinfo_status", isEncoded: true));
				fullCrawlSchedule.Text = ((dataTable.Rows.Count != 0 && dataTable.Rows[0]["FullScheduleInfo"] != null && !string.IsNullOrEmpty(string.Format(CultureInfo.CurrentUICulture, "{0}", new object[1] { dataTable.Rows[0]["FullScheduleInfo"] }))) ? SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, "{0}", new object[1] { dataTable.Rows[0]["FullScheduleInfo"] })) : GetCmsResourceString("aboutcatalog_catalogfullcrawlnotscheduled_status", isEncoded: true));
				incrementalCrawlSchedule.Text = ((dataTable.Rows.Count != 0 && dataTable.Rows[0]["IncrementalScheduleInfo"] != null && !string.IsNullOrEmpty(string.Format(CultureInfo.CurrentUICulture, "{0}", new object[1] { dataTable.Rows[0]["IncrementalScheduleInfo"] }))) ? SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, "{0}", new object[1] { dataTable.Rows[0]["IncrementalScheduleInfo"] })) : GetCmsResourceString("aboutcatalog_cataloginccrawlnotscheduled_status", isEncoded: true));
				if (dataTable.Rows.Count != 0 && dataTable.Rows[0]["ContinuousCrawlInterval"] != null)
				{
					continuousCrawlSchedule.Text = ((!string.Equals(string.Format(CultureInfo.CurrentUICulture, "{0}", new object[1] { dataTable.Rows[0]["ContinuousCrawlStatus"] }), "Idle")) ? SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, GetCmsResourceString("aboutcatalog_catalogcontinuouscrawlschedule_status", isEncoded: false), new object[1] { dataTable.Rows[0]["ContinuousCrawlInterval"] })) : GetCmsResourceString("aboutcatalog_catalogcontinuouscrawldisabled_status", isEncoded: true));
				}
				else
				{
					continuousCrawlSchedule.Text = GetCmsResourceString("aboutcatalog_catalognocrawlinfo_status", isEncoded: true);
				}
			}
			else
			{
				crawlerInfoTable.Visible = false;
				crawlingInfoRetriveError.Visible = true;
			}
		}
		else
		{
			crawlerInfoTable.Visible = false;
			crawlingInfoRetriveError.Visible = true;
		}
	}

	private void SetTaxonomySectionState()
	{
		SPWebApplication webApplication = SPContext.Current.Site.WebApplication;
		UpdateHiddenListJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApplication.JobDefinitions).GetValue<UpdateHiddenListJobDefinition>("UpdateHiddenListJobDefinition");
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			bool flag = true;
			bool flag2 = true;
			try
			{
				System.TimeZone currentTimeZone = System.TimeZone.CurrentTimeZone;
				DateTime dateTime = SPContext.Current.Web.RegionalSettings.TimeZone.UTCToLocalTime(currentTimeZone.ToUniversalTime(((SPJobDefinition)value).LastRunTime));
				taxonomyTimerLastRunTime.Text = dateTime.ToString(CultureInfo.CurrentCulture);
			}
			catch (Exception ex)
			{
				flag = false;
				taxonomyInfoTable.Rows[0].Visible = false;
				ULS.SendTraceTag(2152476u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Failed to extract details for timer job last run time {0}. {1}", "UpdateHiddenListJobDefinition", ex);
			}
			try
			{
				taxonomyTimerJobSchedule.Text = ((SPJobDefinition)value).Schedule.Description;
			}
			catch (Exception ex2)
			{
				flag2 = false;
				taxonomyInfoTable.Rows[1].Visible = false;
				ULS.SendTraceTag(2208009u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Failed to extract details for timer job schedule {0}. {1}", "UpdateHiddenListJobDefinition", ex2);
			}
			if (!flag && !flag2)
			{
				taxonomyInfoTable.Visible = false;
				taxonomyInfoRetriveError.Visible = true;
			}
		}
		else
		{
			taxonomyInfoTable.Visible = false;
			taxonomyInfoRetriveError.Visible = true;
		}
	}

	private void SetAnonymousSectionState()
	{
		if (PublishingCatalogUtility.GetIsAnonAccessEnabled(ContextList))
		{
			anonymousChangeButton.Text = GetCmsResourceString("aboutcatalog_catalogdisableanonym_btext", isEncoded: false);
			anonymousAccessState.Text = GetCmsResourceString("aboutcatalog_cataloganonymon_note", isEncoded: true);
			anonymousStatus.Value = "on";
		}
		else
		{
			anonymousChangeButton.Text = GetCmsResourceString("aboutcatalog_catalogenableanonym_btext", isEncoded: false);
			anonymousAccessState.Text = GetCmsResourceString("aboutcatalog_cataloganonymoff_note", isEncoded: true);
			anonymousStatus.Value = "off";
		}
	}

	private void PopulateDropDowns()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		if (ContextList == null)
		{
			return;
		}
		PublishingCatalogUtility.GetCatalogConfiguration(ContextList, out var catalogSettings, out var selectedTaxonomyField);
		taxonomyFieldDropdown.Items.Add(new ListItem(Resources.GetString("CatalogConfigTaggingFieldDefault"), "None"));
		taxonomyFieldDropdown.SelectedValue = "None";
		Guid iD = ContextList.ID;
		foreach (SPField item in (SPBaseCollection)ContextList.Fields)
		{
			SPField val = item;
			if (!val.Indexed && val.TypeAsString != "TaxonomyFieldType" && Guid.TryParse(val.SourceId, out var result) && result == iD)
			{
				ULS.SendTraceTag(2418644u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Skipping field Name={0}, of type {1}, because it is not site a column.", val.Title, val.TypeAsString);
				continue;
			}
			if (!PublishingCatalogUtility.GetIsFieldValueFriendlyForUrl(val))
			{
				ULS.SendTraceTag(2184129u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Skipping field Name={0}, of type {1}, because it is not valid for a url.", val.Title, val.TypeAsString);
				continue;
			}
			string fieldManagedPropertyName = SearchUtilities.GetFieldManagedPropertyName(val);
			if (string.IsNullOrEmpty(fieldManagedPropertyName))
			{
				continue;
			}
			fieldPicker.AddChoice(fieldManagedPropertyName, val.Title, val.Description, Resources.GetString("GroupItemPickerGroupAll"));
			if (catalogSettings != null && catalogSettings.FurlFields.Contains(fieldManagedPropertyName))
			{
				fieldPicker.AddInitialSelection(fieldManagedPropertyName, val.Title);
			}
			if (val.TypeAsString == "TaxonomyFieldType")
			{
				if (val is TaxonomyField taxFld)
				{
					taxonomyFieldDropdown.Items.Add(new ListItem(val.Title, fieldManagedPropertyName));
					CatalogTaxonomyFieldSettings catalogTaxonomyFieldSettings = new CatalogTaxonomyFieldSettings();
					catalogTaxonomyFieldSettings.SetTaxonomyFieldProperties(taxFld, fieldManagedPropertyName);
					taxFields.Add(catalogTaxonomyFieldSettings);
				}
				if (!string.IsNullOrEmpty(selectedTaxonomyField) && fieldManagedPropertyName == selectedTaxonomyField)
				{
					taxonomyFieldDropdown.SelectedValue = selectedTaxonomyField;
				}
			}
		}
	}

	protected void BtnSaveClick(object sender, EventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest() || !((Page)(object)this).IsPostBack)
		{
			throw new SPException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		IList<string> furlFields = (IList<string>)fieldPicker.SelectedIds;
		CatalogTaxonomyFieldSettings catalogTaxonomyFieldSettings = null;
		if (string.Compare(taxonomyFieldDropdown.SelectedValue, "None", StringComparison.OrdinalIgnoreCase) != 0)
		{
			catalogTaxonomyFieldSettings = taxFields.Single((CatalogTaxonomyFieldSettings taxField) => taxField.FieldManagedPropertyName == taxonomyFieldDropdown.SelectedValue);
		}
		if (catalogTaxonomyFieldSettings != null)
		{
			catalogTaxonomyFieldSettings.IsSelected = true;
		}
		if (((CheckBox)(object)publishCatalog).Checked)
		{
			PublishingCatalogUtility.PublishCatalog(((UnsecuredLayoutsPageBase)this).Web, ContextList, null, furlFields, taxFields);
		}
		else
		{
			PublishingCatalogUtility.UnPublishCatalog(ContextList);
		}
		if (anonymousStatus.Value == "on" && ((CheckBox)(object)publishCatalog).Checked)
		{
			PublishingCatalogUtility.EnableAnonymousAccess(((UnsecuredLayoutsPageBase)this).Web, ContextList);
		}
		if (anonymousStatus.Value == "off" && ((CheckBox)(object)publishCatalog).Checked)
		{
			PublishingCatalogUtility.DisableAnonymousAccess(ContextList);
		}
		RedirectToFinishUrl((SPRedirectFlags)0);
	}
}
