using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TemplatePicker : UserControl, ICallbackEventHandler
{
	[Flags]
	public enum TemplateTypes
	{
		None = 0,
		SubWeb = 1,
		RootWeb = 2,
		ContextSensitive = 4
	}

	internal const string DocCenterInternalName = "BDR#0";

	internal const string RecordCenterInternalName = "OFFILE#1";

	internal const string MicrosoftOfficeProjectInternalName = "PWS#0";

	private const string nameTitleSeperator = "#;#";

	private const string groupSeperator = "?";

	private const string selectLaterTemplateName = "__SELECTLATER";

	internal static readonly Guid LiteMarkerFeatureId = new Guid("B6F344B4-1563-416b-96E0-A1C5D7002E5C");

	internal static readonly Guid SpoMarkerFeatureId = new Guid("69FEDCE4-714A-4ed7-A79D-F1437E2111F7");

	private static readonly string[] TemplatesToDisableForLite = new string[2] { "BDR#0", "OFFILE#1" };

	private static readonly string[] TemplatesToDisableForO14 = new string[3] { "BDR#0", "OFFILE#1", "PWS#0" };

	protected Label LabelWebTemplateDescription;

	protected HtmlSelect LbWebTemplate;

	protected HtmlSelect DdLanguageWebTemplate;

	protected HtmlSelect DdSiteCompatibilityLevel;

	protected HtmlInputHidden HiddenSelectedCategory;

	protected InputFormControl DDLanguageFormControl;

	protected InputFormControl DDCompatibilityLevelFormControl;

	protected HtmlGenericControl FilterTabs;

	private HashSet<SPFeatureDefinition> m_siteSubscriptionFeatureDefinitions;

	private DataTable m_dtWebTemplates;

	private TemplateTypes m_ttToShow = TemplateTypes.ContextSensitive;

	private bool? m_fShowCustomTemplates;

	private bool? m_fSelfServiceSiteCreation;

	private bool? m_fHonorVisibilityFeatureDependencies;

	private bool? m_fAllowDeferredTemplateApplication;

	private bool? m_fUseParentWebTemplates;

	private bool? m_fShowLanguageDropDown;

	private bool? m_fShowCompatibilityLevelDropDown;

	private bool? m_fShowCompatibilityLevelLabel;

	private int m_iSelectedTemplate;

	private string m_sCustomDisplayCategory;

	private string m_sDisplayCategory;

	private string m_lcid;

	private string m_compatibilityLevel;

	private bool m_onedriveDefaultToCloudEnabled;

	public string SelectedWebTemplate
	{
		get
		{
			string text = SPRequestParameterUtility.GetValue<string>(Page.Request, LbWebTemplate.Name, SPRequestParameterSource.Form);
			if (string.IsNullOrEmpty(text) || text == "__SELECTLATER")
			{
				text = "";
			}
			return text;
		}
	}

	public bool OnedriveDefaultToCloudEnabled
	{
		get
		{
			return m_onedriveDefaultToCloudEnabled;
		}
		set
		{
			m_onedriveDefaultToCloudEnabled = value;
		}
	}

	public string SelectedWebLanguage
	{
		get
		{
			string text = SPRequestParameterUtility.GetValue<string>(Page.Request, DdLanguageWebTemplate.Name, SPRequestParameterSource.Form);
			if (string.IsNullOrEmpty(text))
			{
				text = m_lcid;
			}
			return text;
		}
	}

	public string SelectedSiteCompatibilityLevel
	{
		get
		{
			string text = ((DdSiteCompatibilityLevel == null) ? null : SPRequestParameterUtility.GetValue<string>(Page.Request, DdSiteCompatibilityLevel.Name, SPRequestParameterSource.Form));
			if (string.IsNullOrEmpty(text))
			{
				text = m_compatibilityLevel;
			}
			return text;
		}
	}

	public TemplateTypes TemplateTypesToShow
	{
		get
		{
			return m_ttToShow;
		}
		set
		{
			m_ttToShow = value;
		}
	}

	public SPCompatibilityRange CompatibilityRange
	{
		get
		{
			object obj = ViewState["CompatibilityRange"];
			if (obj == null)
			{
				SPSite site = SPContext.Current.Site;
				if (site.SiteSubscription != null)
				{
					return SPTenantAdmin.GetEffectiveCompatibilityRange(site.WebApplication, site.SiteSubscription);
				}
				return site.WebApplication.CompatibilityRange;
			}
			return new SPCompatibilityRange((string)obj);
		}
		set
		{
			ViewState["CompatibilityRange"] = value.Serialize();
		}
	}

	public bool HonorVisibilityFeatureDependencies
	{
		get
		{
			if (m_fHonorVisibilityFeatureDependencies.HasValue)
			{
				return m_fHonorVisibilityFeatureDependencies.Value;
			}
			return true;
		}
		set
		{
			m_fHonorVisibilityFeatureDependencies = value;
		}
	}

	public bool ShowCustomTemplates
	{
		get
		{
			if (m_fShowCustomTemplates.HasValue)
			{
				return m_fShowCustomTemplates.Value;
			}
			return true;
		}
		set
		{
			m_fShowCustomTemplates = value;
		}
	}

	public bool IsSelfServiceSiteCreation
	{
		get
		{
			if (m_fSelfServiceSiteCreation.HasValue)
			{
				return m_fSelfServiceSiteCreation.Value;
			}
			return false;
		}
		set
		{
			m_fSelfServiceSiteCreation = value;
		}
	}

	public bool AllowDeferredTemplateApplication
	{
		get
		{
			if (m_fAllowDeferredTemplateApplication.HasValue)
			{
				return m_fAllowDeferredTemplateApplication.Value;
			}
			return true;
		}
		set
		{
			m_fAllowDeferredTemplateApplication = value;
		}
	}

	public bool UseParentWebTemplates
	{
		get
		{
			if (m_fUseParentWebTemplates.HasValue)
			{
				return m_fUseParentWebTemplates.Value;
			}
			return false;
		}
		set
		{
			m_fUseParentWebTemplates = value;
		}
	}

	public bool ShowLanguageDropDown
	{
		get
		{
			if (m_fShowLanguageDropDown.HasValue)
			{
				return m_fShowLanguageDropDown.Value;
			}
			return true;
		}
		set
		{
			m_fShowLanguageDropDown = value;
		}
	}

	public bool ShowCompatibilityLevelDropDown
	{
		get
		{
			if (m_fShowCompatibilityLevelDropDown.HasValue)
			{
				return m_fShowCompatibilityLevelDropDown.Value;
			}
			return true;
		}
		set
		{
			m_fShowCompatibilityLevelDropDown = value;
		}
	}

	public bool ShowCompatibilityLevelLabel
	{
		get
		{
			if (SPUtility.Block14ModeSite())
			{
				return false;
			}
			if (m_fShowCompatibilityLevelLabel.HasValue)
			{
				return m_fShowCompatibilityLevelLabel.Value;
			}
			return true;
		}
		set
		{
			m_fShowCompatibilityLevelLabel = value;
		}
	}

	private string CustomDisplayCategory
	{
		get
		{
			if (m_sCustomDisplayCategory == null)
			{
				m_sCustomDisplayCategory = SPUtility.GetLocalizedString("$Resources:core,TemplatePickerControl_Custom;", "core", SelectedLanguage);
			}
			return m_sCustomDisplayCategory;
		}
	}

	private int DefaultSiteCreationCompatibilityLevel => CompatibilityRange.DefaultCompatibilityLevel;

	private uint SelectedLanguage
	{
		get
		{
			if (string.IsNullOrEmpty(m_lcid))
			{
				return SPContext.Current.Web.Language;
			}
			return uint.Parse(m_lcid, CultureInfo.InvariantCulture);
		}
	}

	private int SelectedCompatibilityLevel
	{
		get
		{
			if (string.IsNullOrEmpty(m_compatibilityLevel))
			{
				return DefaultSiteCreationCompatibilityLevel;
			}
			return int.Parse(m_compatibilityLevel, CultureInfo.InvariantCulture);
		}
	}

	private string SelectedCategory
	{
		get
		{
			string text = HiddenSelectedCategory.Value;
			if (string.IsNullOrEmpty(text))
			{
				text = m_sDisplayCategory;
			}
			return text;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (m_lcid == null)
		{
			if (DdLanguageWebTemplate.Items.Count > 0)
			{
				m_lcid = DdLanguageWebTemplate.Value;
			}
			else
			{
				m_lcid = Thread.CurrentThread.CurrentUICulture.LCID.ToString();
			}
		}
		if (m_compatibilityLevel == null)
		{
			if (DdSiteCompatibilityLevel != null && DdSiteCompatibilityLevel.SelectedIndex >= 0)
			{
				m_compatibilityLevel = DdSiteCompatibilityLevel.Value;
			}
			else
			{
				m_compatibilityLevel = DefaultSiteCreationCompatibilityLevel.ToString(CultureInfo.InvariantCulture);
			}
		}
		SPServiceContext current = SPServiceContext.Current;
		if (null != current && Guid.Empty != current.SiteSubscriptionId)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
			m_siteSubscriptionFeatureDefinitions = settings.GetFeaturePackFeatureDefinitions();
		}
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaiseCallbackEvent(string eventArgument)
	{
		if (!string.IsNullOrEmpty(eventArgument))
		{
			string[] array = eventArgument.Split(new char[1] { '&' }, 3);
			if (!string.IsNullOrEmpty(array[0]))
			{
				m_lcid = SPHttpUtility.UrlKeyValueDecode(array[0]);
			}
			if (!string.IsNullOrEmpty(array[1]))
			{
				m_compatibilityLevel = SPHttpUtility.UrlKeyValueDecode(array[1]);
			}
			m_sDisplayCategory = array[2];
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetCallbackResult()
	{
		return InvokeCallbackEvent(m_lcid, m_compatibilityLevel);
	}

	protected virtual string InvokeCallbackEvent(string lcid, string compatibilityLevel)
	{
		return GetWebTemplateListAsString(uint.Parse(lcid, CultureInfo.InvariantCulture), int.Parse(compatibilityLevel, CultureInfo.InvariantCulture), m_sDisplayCategory);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!Page.IsCallback)
		{
			PopulateWebTemplateLanguageList();
			PopulateSiteCompatibilityLevelList();
			EnsureWebTemplateList();
			PopulateWebTemplateList();
		}
		RegisterWebTemplateClientScript();
		RegisterClientCallBackCode();
		RenderWebTemplatesInfo();
	}

	private void RenderWebTemplatesInfo()
	{
		if (m_dtWebTemplates != null)
		{
			for (int i = 0; i < m_dtWebTemplates.Rows.Count; i++)
			{
				DataRow dataRow = m_dtWebTemplates.Rows[i];
				RegisterHiddenFields(i, dataRow["Description"].ToString());
			}
		}
	}

	private SPWebTemplateCollection GetAvailableWebTemplates(uint lcid, int compatibilityLevel)
	{
		SPWebTemplateCollection sPWebTemplateCollection = null;
		SPWeb sPWeb = SPContext.Current.Web;
		if (UseParentWebTemplates && !sPWeb.IsRootWeb)
		{
			sPWeb = sPWeb.ParentWeb;
		}
		sPWebTemplateCollection = ((TemplateTypesToShow != TemplateTypes.RootWeb) ? sPWeb.GetAvailableWebTemplates(lcid) : sPWeb.Site.GetWebTemplates(lcid, compatibilityLevel));
		if (sPWebTemplateCollection != null && AllowDeferredTemplateApplication)
		{
			SPWebTemplate wt = new SPWebTemplate(0, "__SELECTLATER", SPUtility.GetLocalizedString("$Resources:core,TemplatePickerControl_ApplyLaterTemplateTitle;", "core", lcid), SPUtility.GetLocalizedString("$Resources:core,TemplatePickerControl_ApplyLaterTemplateDescription;", "core", lcid), "/" + SPUtility.ContextLayoutsFolder + "/images/blankprev.png", 4, bUnique: false, bHidden: false, lcid, null, null, null, bRootWebOnly: false, bSubWebOnly: false, null, CustomDisplayCategory, null, bAllowGlobalFeatureAssociations: false, Guid.Empty, bSupportsMultilingualUI: false, bHideInSelfServiceCreation: false, null, string.Empty);
			sPWebTemplateCollection.Add(wt);
		}
		return sPWebTemplateCollection;
	}

	private string GetCompatibilityLevelDisplayName(int compatibilityLevel)
	{
		return compatibilityLevel switch
		{
			14 => "2010", 
			15 => "2013", 
			_ => "(unknown)", 
		};
	}

	private void EnsureWebTemplateList()
	{
		m_dtWebTemplates = new DataTable();
		m_dtWebTemplates.Locale = CultureInfo.InvariantCulture;
		m_dtWebTemplates.Columns.Add(new DataColumn("Title", typeof(string)));
		m_dtWebTemplates.Columns.Add(new DataColumn("Name", typeof(string)));
		m_dtWebTemplates.Columns.Add(new DataColumn("Description", typeof(string)));
		ArrayList arrayList = new ArrayList();
		bool flag = true;
		bool flag2 = false;
		if (base.IsPostBack)
		{
			m_sDisplayCategory = SelectedCategory;
		}
		else if (m_sDisplayCategory == null)
		{
			m_sDisplayCategory = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "DisplayCategory");
		}
		if (m_sDisplayCategory != null)
		{
			flag2 = true;
		}
		SPWebTemplateCollection availableWebTemplates = GetAvailableWebTemplates(SelectedLanguage, SelectedCompatibilityLevel);
		if (availableWebTemplates == null)
		{
			return;
		}
		int num = 0;
		foreach (SPWebTemplate item in availableWebTemplates)
		{
			if (!WebTemplateVisibleInContext(item))
			{
				continue;
			}
			string text = item.DisplayCategory;
			if (text == null)
			{
				text = CustomDisplayCategory;
			}
			if (!arrayList.Contains(text))
			{
				HtmlAnchor htmlAnchor = new HtmlAnchor();
				Panel panel = new Panel();
				Panel panel2 = new Panel();
				if (text == m_sDisplayCategory || (flag && !flag2))
				{
					flag2 = true;
					m_sDisplayCategory = text;
					panel.CssClass = "ms-templatepickerselected";
				}
				else
				{
					panel.CssClass = "ms-templatepickerunselected";
				}
				htmlAnchor.InnerText = text;
				if (m_lcid == null)
				{
					m_lcid = SPContext.Current.Web.Language.ToString(CultureInfo.InvariantCulture);
				}
				if (m_compatibilityLevel == null)
				{
					m_compatibilityLevel = DefaultSiteCreationCompatibilityLevel.ToString(CultureInfo.InvariantCulture);
				}
				htmlAnchor.ID = "tabid" + num.ToString(CultureInfo.InvariantCulture);
				string valueToEncode = "javascript:GetWebTemplates('" + SPHttpUtility.UrlKeyValueEncode(m_lcid) + "&" + SPHttpUtility.UrlKeyValueEncode(m_compatibilityLevel) + "&" + SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(text)) + "', 'context');";
				htmlAnchor.HRef = SPHttpUtility.HtmlEncode(valueToEncode);
				panel2.Controls.Add(htmlAnchor);
				panel.Controls.Add(panel2);
				FilterTabs.Controls.Add(panel);
				arrayList.Add(text);
				num++;
				flag = false;
			}
			if (flag2 && text != m_sDisplayCategory)
			{
				continue;
			}
			DataRow dataRow = m_dtWebTemplates.NewRow();
			dataRow[0] = item.Title;
			dataRow[1] = item.Name;
			dataRow[2] = item.Description;
			m_dtWebTemplates.Rows.Add(dataRow);
			if (!base.IsPostBack)
			{
				int? num2 = SPRequestParameterUtility.TryGetValue<int?>(Context.Request, "webtmpid");
				int? num3 = SPRequestParameterUtility.TryGetValue<int?>(Context.Request, "webtmpconfig");
				int num4 = -1;
				int num5 = 0;
				if (num2.HasValue)
				{
					num4 = num2.Value;
					if (num3.HasValue)
					{
						num5 = num3.Value;
					}
				}
				if (num4 != -1 && item.ID == num4 && item.Configuration == num5)
				{
					m_iSelectedTemplate = m_dtWebTemplates.Rows.Count - 1;
				}
			}
			if (base.IsPostBack && SelectedWebTemplate == item.Name)
			{
				m_iSelectedTemplate = m_dtWebTemplates.Rows.Count - 1;
			}
		}
	}

	private string GetWebTemplateListAsString(uint lcid, int compatibilityLevel, string category)
	{
		string result = "";
		int num = 0;
		SPWebTemplateCollection sPWebTemplateCollection = null;
		ArrayList arrayList = new ArrayList();
		bool flag = true;
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(compatibilityLevel);
		if (globalInstalledLanguages != null)
		{
			SortedList sortedList = new SortedList();
			int count = globalInstalledLanguages.Count;
			for (int i = 0; i < count; i++)
			{
				int lCID = globalInstalledLanguages[i].LCID;
				if (lCID != 2074)
				{
					string displayName = globalInstalledLanguages[i].DisplayName;
					string text5 = ((lCID != lcid) ? "0" : "1");
					text5 += SPHttpUtility.EcmaScriptStringLiteralEncode("#;#");
					text5 += lCID.ToString(CultureInfo.InvariantCulture);
					text5 += SPHttpUtility.EcmaScriptStringLiteralEncode("#;#");
					text5 += SPHttpUtility.UrlKeyValueEncode(displayName);
					sortedList.Add(displayName, text5);
				}
			}
			for (int j = 0; j < sortedList.Count; j++)
			{
				text4 = string.Concat(text4, sortedList.GetByIndex(j), SPHttpUtility.EcmaScriptStringLiteralEncode("?"));
			}
		}
		sPWebTemplateCollection = GetAvailableWebTemplates(lcid, compatibilityLevel);
		if (sPWebTemplateCollection != null)
		{
			foreach (SPWebTemplate item in sPWebTemplateCollection)
			{
				if (!WebTemplateVisibleInContext(item))
				{
					continue;
				}
				string text6 = item.DisplayCategory;
				if (text6 == null)
				{
					text6 = CustomDisplayCategory;
				}
				if (!arrayList.Contains(text6))
				{
					if (flag && string.IsNullOrEmpty(category))
					{
						category = text6;
					}
					text = ((!(text6 == category)) ? (text + "0" + SPHttpUtility.UrlKeyValueEncode(text6)) : (text + "1" + SPHttpUtility.UrlKeyValueEncode(text6)));
					text += SPHttpUtility.EcmaScriptStringLiteralEncode("?");
					arrayList.Add(text6);
					flag = false;
				}
				if (text6 == category)
				{
					text2 += SPHttpUtility.UrlKeyValueEncode(item.Name);
					text2 += SPHttpUtility.EcmaScriptStringLiteralEncode("#;#");
					text2 += SPHttpUtility.UrlKeyValueEncode(item.Title);
					text2 += SPHttpUtility.EcmaScriptStringLiteralEncode("?");
					text3 += SPHttpUtility.EcmaScriptStringLiteralEncode("#;#");
					text3 += SPHttpUtility.UrlKeyValueEncode(item.Description);
					text3 += SPHttpUtility.EcmaScriptStringLiteralEncode("?");
					num++;
				}
			}
			result = text4 + SPHttpUtility.EcmaScriptStringLiteralEncode("=") + text + SPHttpUtility.EcmaScriptStringLiteralEncode("=") + text2 + SPHttpUtility.EcmaScriptStringLiteralEncode("=") + text3;
		}
		return result;
	}

	private void RegisterHiddenFields(int counter, string templateDescription)
	{
		SPPageContentManager.RegisterHiddenField(Page, "HidDescription" + counter, templateDescription);
	}

	private void PopulateWebTemplateList()
	{
		LbWebTemplate.DataSource = m_dtWebTemplates;
		LbWebTemplate.DataTextField = "Title";
		LbWebTemplate.DataValueField = "Name";
		LbWebTemplate.DataBind();
		if (m_dtWebTemplates.Rows.Count > m_iSelectedTemplate)
		{
			LbWebTemplate.SelectedIndex = m_iSelectedTemplate;
			DataRow dataRow = m_dtWebTemplates.Rows[m_iSelectedTemplate];
			LabelWebTemplateDescription.Text = SPHttpUtility.HtmlEncode(dataRow["Description"].ToString());
		}
	}

	private void PopulateWebTemplateLanguageList()
	{
		if (base.IsPostBack)
		{
			return;
		}
		SPWeb web = SPContext.Current.Web;
		SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(15);
		SPLanguageCollection globalInstalledLanguages2 = SPLanguageSettings.GetGlobalInstalledLanguages(14);
		SPLanguageCollection sPLanguageCollection = ((SelectedCompatibilityLevel == 14) ? globalInstalledLanguages2 : globalInstalledLanguages);
		if (sPLanguageCollection == null)
		{
			return;
		}
		SortedList sortedList = new SortedList();
		int count = sPLanguageCollection.Count;
		for (int i = 0; i < count; i++)
		{
			int lCID = sPLanguageCollection[i].LCID;
			if (lCID != 2074)
			{
				string displayName = sPLanguageCollection[i].DisplayName;
				ListItem listItem = new ListItem(displayName, lCID.ToString(CultureInfo.InvariantCulture));
				listItem.Selected = lCID == web.Language;
				sortedList.Add(displayName, listItem);
			}
		}
		for (int j = 0; j < sortedList.Count; j++)
		{
			DdLanguageWebTemplate.Items.Add((ListItem)sortedList.GetByIndex(j));
		}
		if (!ShowLanguageDropDown || ((!CompatibilityRange.IsValid(14) || globalInstalledLanguages2 == null || globalInstalledLanguages2.Count <= 1) && (!CompatibilityRange.IsValid(15) || globalInstalledLanguages == null || globalInstalledLanguages.Count <= 1)))
		{
			DdLanguageWebTemplate.Visible = false;
			DDLanguageFormControl.Visible = false;
		}
	}

	private void PopulateSiteCompatibilityLevelList()
	{
		if (base.IsPostBack || DdSiteCompatibilityLevel == null)
		{
			return;
		}
		ListItem listItem = new ListItem(GetCompatibilityLevelDisplayName(DefaultSiteCreationCompatibilityLevel), DefaultSiteCreationCompatibilityLevel.ToString(CultureInfo.InvariantCulture));
		listItem.Selected = true;
		DdSiteCompatibilityLevel.Items.Add(listItem);
		if (!CompatibilityRange.Singular)
		{
			int compatibilityLevel = ((DefaultSiteCreationCompatibilityLevel == 15) ? 14 : 15);
			listItem = new ListItem(GetCompatibilityLevelDisplayName(compatibilityLevel), compatibilityLevel.ToString(CultureInfo.InvariantCulture));
			DdSiteCompatibilityLevel.Items.Add(listItem);
		}
		if (CompatibilityRange.Singular || !ShowCompatibilityLevelDropDown)
		{
			DdSiteCompatibilityLevel.Visible = false;
			string source = ((DefaultSiteCreationCompatibilityLevel == 15) ? "$Resources:core,TemplatePickerControl_CurrentCompatibilityLevelWillBeUsed;" : "$Resources:core,TemplatePickerControl_PreviousCompatibilityLevelWillBeUsed;");
			DDCompatibilityLevelFormControl.LabelText = SPUtility.GetLocalizedString(source, "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID);
			if (!ShowCompatibilityLevelLabel)
			{
				DDCompatibilityLevelFormControl.Visible = false;
			}
		}
	}

	private void RegisterClientCallBackCode()
	{
		DdLanguageWebTemplate.Attributes.Add("onchange", "var compatddl=document.getElementById('" + ((DdSiteCompatibilityLevel == null) ? "InvalidDdSiteCompatibilityLevelId" : DdSiteCompatibilityLevel.ClientID) + "'); if (compatddl != null) {GetWebTemplates(this.options[this.selectedIndex].value +'&'+ compatddl.options[compatddl.selectedIndex].value +'&', 'context');} else {GetWebTemplates(this.options[this.selectedIndex].value +'&'+" + DefaultSiteCreationCompatibilityLevel + "+'&', 'context');}");
		if (DdSiteCompatibilityLevel != null)
		{
			DdSiteCompatibilityLevel.Attributes.Add("onchange", "var langddl=document.getElementById('" + DdLanguageWebTemplate.ClientID + "'); if (langddl != null) {GetWebTemplates(langddl.options[langddl.selectedIndex].value + '&' + this.options[this.selectedIndex].value +'&', 'context');} else {GetWebTemplates(" + SelectedWebLanguage + "+'&' + this.options[this.selectedIndex].value +'&', 'context');}");
		}
		string callbackEventReference = Page.ClientScript.GetCallbackEventReference(this, "lcidcompatvalue", "ClientCallback", "context", "ClientCallbackError", useAsync: false);
		string script = "function GetWebTemplates(lcidcompatvalue, context){" + callbackEventReference + "; }";
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(TemplatePicker), "GetWebTemplates", script);
		string script2 = "\r\n          // <![CDATA[\r\n            function ClientCallback(result,context)\r\n            {\r\n                if(!result)\r\n                    return;\r\n                var tabsdiv = document.getElementById(\"" + FilterTabs.ClientID + "\");\r\n                var numchilds = tabsdiv.childNodes.length;\r\n                for (var i = 0; i< numchilds; i++) {\r\n                    tabsdiv.removeChild(tabsdiv.childNodes[0]);\r\n                }\r\n\r\n                var tabsandtemplates = result.split('=');\r\n                var langddl = document.getElementById(\"" + DdLanguageWebTemplate.ClientID + "\");  \r\n\r\n                if (langddl != null)\r\n                {\r\n                    var numlangchilds = langddl.childNodes.length;\r\n                    for (var i = 0; i< numlangchilds; i++)\r\n                    {\r\n                        langddl.removeChild(langddl.childNodes[0]);\r\n                    }\r\n\r\n                    var langrows = tabsandtemplates[0].split('?'); \r\n                    for (var i = 0; i < (langrows.length -1 ); ++i)\r\n                    {\r\n                        var values = langrows[i].split('#;#');\r\n                        var selected = values[0];\r\n                        var option = document.createElement(\"OPTION\");\r\n                        option.value = unescapeProperly(values[1]);\r\n                        if (selected == \"1\")\r\n                        {\r\n                            option.selected = true;\r\n                        }\r\n                        var textname = document.createTextNode(unescapeProperly(values[2]));\r\n                        option.appendChild(textname);   \r\n                        langddl.appendChild(option);\r\n                    }\r\n                }\r\n\r\n                var tabs = tabsandtemplates[1].split('?');\r\n                var selectedTab = -1;\r\n\r\n                for (var i = 0; i < (tabs.length -1 ); ++i)\r\n                {\r\n                    var selected = tabs[i].substring(0,1);\r\n                    var value = tabs[i].substring(1);\r\n                    var tab = document.createElement(\"A\");\r\n                    var outerdiv = document.createElement(\"DIV\");\r\n                    var innerdiv = document.createElement(\"DIV\");\r\n                    var langddl = document.getElementById(\"" + DdLanguageWebTemplate.ClientID + "\");  \r\n                    var lcid = \"\";\r\n                    if (langddl != null)\r\n                        lcid = langddl.options[langddl.selectedIndex].value;\r\n                    var compatddl = document.getElementById(\"" + ((DdSiteCompatibilityLevel == null) ? "InvalidDdSiteCompatibilityLevelId" : DdSiteCompatibilityLevel.ClientID) + "\");  \r\n                    var compatLevel = \"" + DefaultSiteCreationCompatibilityLevel + "\";\r\n                    if (compatddl != null)\r\n                        compatLevel = compatddl.options[compatddl.selectedIndex].value;\r\n                    tab.id = \"tabid\" + i;\r\n                    tab.href=\"javascript:GetWebTemplates('\"+lcid+\"&\"+compatLevel+\"&\"+escapeProperly(STSScriptEncode(unescapeProperly(value)))+\"', 'context') \";                   \r\n                    var textname = document.createTextNode(unescapeProperly(value));\r\n                    tab.appendChild(textname);\r\n                    if (selected == \"1\") \r\n                    {\r\n                       outerdiv.className=\"ms-templatepickerselected\";                        \r\n                       if (document.getElementById(\"" + HiddenSelectedCategory.ClientID + "\") != null)\r\n                       {\r\n                           document.getElementById(\"" + HiddenSelectedCategory.ClientID + "\").value = unescapeProperly(value);\r\n                           selectedTab = i;\r\n                       }\r\n                    }\r\n                    else\r\n                    {\r\n                       outerdiv.className=\"ms-templatepickerunselected\";\r\n                    }\r\n                    innerdiv.appendChild(tab);\r\n                    outerdiv.appendChild(innerdiv);\r\n                    tabsdiv.appendChild(outerdiv);\r\n                }\r\n\r\n                if(selectedTab != -1)\r\n                {\r\n                    document.getElementById(\"tabid\" + selectedTab).focus();\r\n                }\r\n\r\n                var templateListBox = document.getElementById(\"" + LbWebTemplate.ClientID + "\");\r\n                if(!templateListBox)\r\n                    return;\r\n                templateListBox.length = 0;\r\n                var rows = tabsandtemplates[2].split('?'); \r\n                for (var i = 0; i < (rows.length -1 ); ++i)\r\n                {\r\n                    var values = rows[i].split('#;#');\r\n                    var option = document.createElement(\"OPTION\");\r\n                    option.value = unescapeProperly(values[0]);\r\n                    var textname = document.createTextNode(unescapeProperly(values[1]));\r\n                    option.appendChild(textname);   \r\n                    templateListBox.appendChild(option);\r\n                }\r\n                templateListBox.selectedIndex = 0;\r\n                var hiddenfields = tabsandtemplates[3].split('?');\r\n                var hflength = hiddenfields.length - 1;\r\n                for (var i = 0; i < hflength; ++i)\r\n                {\r\n                    var values = hiddenfields[i].split('#;#');\r\n                    var hiddescription = document.getElementById(\"HidDescription\"+i);\r\n                    if (hiddescription == null) {\r\n                        hiddescription = document.createElement(\"INPUT\");\r\n                        hiddescription.setAttribute(\"type\",\"hidden\");\r\n                        hiddescription.setAttribute(\"name\",\"HidDescription\"+i);\r\n                        hiddescription.setAttribute(\"id\",\"HidDescription\"+i); \r\n                        document.body.appendChild(hiddescription);\r\n                    }\r\n                    hiddescription.setAttribute(\"value\",unescapeProperly(values[1]));\r\n                }   \r\n                OnWebTemplateChange();\r\n            }\r\n            // ]]>\r\n";
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(TemplatePicker), "ClientCallback", script2);
		string script3 = "\r\n            // <![CDATA[\r\n            function ClientCallbackError(result, clientsideString)\r\n            { \r\n                alert(result); \r\n            }\r\n            // ]]>\r\n";
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(TemplatePicker), "ClientCallbackError", script3);
	}

	private void RegisterWebTemplateClientScript()
	{
		string text = string.Empty;
		if (OnedriveDefaultToCloudEnabled)
		{
			string oneDriveDefaultToCloudTextBlock = GetOneDriveDefaultToCloudTextBlock();
			string text2 = oneDriveDefaultToCloudTextBlock.Replace("\"", "\\\"");
			string format = "https://go.microsoft.com/fwlink/?LinkId={0}";
			string text3 = "854627";
			string text4 = "/_admin/cloudconfiguration.aspx";
			string text5 = string.Format(CultureInfo.CurrentUICulture, format, new object[1] { text3 });
			text = " var val = document.getElementById(\"" + HiddenSelectedCategory.ClientID + "\").value;\r\n                                      if(val == \"Enterprise\" && index == 8)\r\n                                      {\r\n                                            var divObj = document.createElement(\"div\");\r\n                                            divObj.innerHTML = \"" + text2 + "\";\r\n                                            divObj.setAttribute(\"class\", \"ms-suggestion-msg\");\r\n                                            divObj.getElementsByTagName(\"a\")[0].setAttribute(\"href\",\"" + text4 + "\");\r\n                                            divObj.getElementsByTagName(\"a\")[1].setAttribute(\"href\",\"" + text5 + "\");\r\n                                            objLabel.appendChild(divObj);\r\n                                      }";
		}
		string script = "\r\n            // <![CDATA[\r\n            function OnWebTemplateChange()\r\n            {\r\n                var index = document.getElementById(\"" + LbWebTemplate.ClientID + "\").selectedIndex;\r\n                if (typeof(index) != \"undefined\")\r\n                {\r\n                    if (index >=0 )\r\n                    {        \r\n                        var idDescription = \"HidDescription\" + index;\r\n                        if (document.getElementById(idDescription) != null)\r\n                        {\r\n                            var objLabel = document.getElementById(\"" + LabelWebTemplateDescription.ClientID + "\");\r\n                            var strDescription = document.getElementById(idDescription).value; \r\n                            var textname = document.createTextNode(strDescription);\r\n                            var numchilds = objLabel.childNodes.length;\r\n                            for (var i = 0; i< numchilds; i++) {\r\n                                objLabel.removeChild(objLabel.childNodes[0]);\r\n                            }\r\n                            objLabel.appendChild(textname);\r\n                            " + text + "\r\n                        }\r\n                    }\r\n                }\r\n            }\r\n            // ]]>\r\n";
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(TemplatePicker), "WebTemplateChangeScript", script);
	}

	private bool WebTemplateVisibleInContext(SPWebTemplate webTemplate)
	{
		bool result = true;
		int? num = SPRequestParameterUtility.TryGetValue<int?>(HttpContext.Current.Request, "ID");
		int num2 = -1;
		bool flag = false;
		SPWeb web = SPContext.Current.Web;
		if (num.HasValue)
		{
			num2 = num.Value;
			flag = true;
		}
		if (webTemplate.IsHidden)
		{
			result = false;
		}
		else if (flag && webTemplate.ID != num2)
		{
			result = false;
		}
		else if (webTemplate.IsRootWebOnly && (TemplateTypesToShow == TemplateTypes.SubWeb || (TemplateTypesToShow == TemplateTypes.ContextSensitive && !web.IsRootWeb)))
		{
			result = false;
		}
		else if (webTemplate.IsSubWebOnly && (TemplateTypesToShow == TemplateTypes.RootWeb || (TemplateTypesToShow == TemplateTypes.ContextSensitive && web.IsRootWeb)))
		{
			result = false;
		}
		else if (!ShowCustomTemplates && !webTemplate.IsFarmWideTemplate && webTemplate.IsCustomTemplate)
		{
			result = false;
		}
		else if (!ShowCustomTemplates && webTemplate.IsWebTemplateFromFeature && !webTemplate.IsFarmWideTemplate)
		{
			result = false;
		}
		else
		{
			if (!(webTemplate.VisibilityFeatureDependencyId != Guid.Empty))
			{
				goto IL_01fb;
			}
			SPFeatureDefinition sPFeatureDefinition = SPFarm.Local.FeatureDefinitions[webTemplate.VisibilityFeatureDependencyId];
			if (sPFeatureDefinition == null)
			{
				result = false;
			}
			else
			{
				if (sPFeatureDefinition.Scope == SPFeatureScope.Farm || (sPFeatureDefinition.Scope == SPFeatureScope.WebApplication && HonorVisibilityFeatureDependencies) || (sPFeatureDefinition.Scope == SPFeatureScope.Site && HonorVisibilityFeatureDependencies))
				{
					SPFeatureCollection sPFeatureCollection = null;
					if (sPFeatureDefinition.Scope == SPFeatureScope.Site)
					{
						sPFeatureCollection = web.Site.Features;
					}
					else if (sPFeatureDefinition.Scope == SPFeatureScope.WebApplication)
					{
						sPFeatureCollection = web.Site.WebApplication.Features;
					}
					else
					{
						SPWebService sPWebService = (SPWebService)web.Site.WebApplication.Parent;
						sPFeatureCollection = sPWebService.Features;
					}
					if (sPFeatureCollection[sPFeatureDefinition.Id] == null)
					{
						result = false;
						goto IL_0277;
					}
				}
				if (m_siteSubscriptionFeatureDefinitions == null || (sPFeatureDefinition.Scope != SPFeatureScope.Site && sPFeatureDefinition.Scope != SPFeatureScope.Web) || m_siteSubscriptionFeatureDefinitions.Contains(sPFeatureDefinition))
				{
					goto IL_01fb;
				}
				result = false;
			}
		}
		goto IL_0277;
		IL_01fb:
		ExpFeatureId result2;
		if (IsSelfServiceSiteCreation && webTemplate.IsHideInSelfServiceCreation)
		{
			result = false;
		}
		else if (IsWebTemplateHiddenInContext(webTemplate, SelectedCompatibilityLevel))
		{
			result = false;
		}
		else if (!string.IsNullOrEmpty(webTemplate.DarkDeploymentFeatureId) && Enum.TryParse<ExpFeatureId>(webTemplate.DarkDeploymentFeatureId, out result2) && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, result2))
		{
			ULS.SendTraceTag(4059931u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Template not shown due to dark deployment.  FeatureId: {0}", webTemplate.DarkDeploymentFeatureId);
			result = false;
		}
		goto IL_0277;
		IL_0277:
		return result;
	}

	internal static bool IsWebTemplateHiddenInContext(SPWebTemplate webTemplate, int compatibilityLevel)
	{
		if (SPContext.Current.SiteFeatures[LiteMarkerFeatureId] != null)
		{
			string[] templatesToDisableForLite = TemplatesToDisableForLite;
			foreach (string strB in templatesToDisableForLite)
			{
				if (string.Compare(webTemplate.Name, strB, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
			}
		}
		if (SPFarm.Local.FeatureDefinitions[SpoMarkerFeatureId] != null && compatibilityLevel < 15)
		{
			string[] templatesToDisableForO = TemplatesToDisableForO14;
			foreach (string strB2 in templatesToDisableForO)
			{
				if (string.Compare(webTemplate.Name, strB2, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static string GetOneDriveDefaultToCloudTextBlock()
	{
		string format = "<a href=\"{0}\">";
		string text = "</a>";
		string text2 = "<br/>";
		string format2 = "https://go.microsoft.com/fwlink/?LinkId={0}";
		string text3 = "854627";
		string text4 = "/_admin/cloudconfiguration.aspx";
		string text5 = string.Format(CultureInfo.CurrentUICulture, format2, new object[1] { text3 });
		string text6 = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("DefaultToCloud_MySiteSuggestion_ConfigureLink_Text"), new object[2]
		{
			string.Format(CultureInfo.InvariantCulture, format, new object[1] { text4 }),
			text
		});
		string text7 = text2 + string.Format(CultureInfo.InvariantCulture, format, new object[1] { text5 }) + SPResource.GetString("DefaultToCloud_MySiteSuggestion_LearnMoreLink_Text") + text;
		return text6 + text7;
	}
}
