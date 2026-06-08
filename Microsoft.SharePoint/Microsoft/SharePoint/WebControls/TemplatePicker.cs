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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F71 RID: 3953
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class TemplatePicker : UserControl, ICallbackEventHandler
	{
		// Token: 0x17003108 RID: 12552
		// (get) Token: 0x0600A0CB RID: 41163 RVA: 0x00413DE4 File Offset: 0x00411FE4
		public string SelectedWebTemplate
		{
			get
			{
				string text = SPRequestParameterUtility.GetValue<string>(this.Page.Request, this.LbWebTemplate.Name, SPRequestParameterSource.Form);
				if (string.IsNullOrEmpty(text) || text == "__SELECTLATER")
				{
					text = "";
				}
				return text;
			}
		}

		// Token: 0x17003109 RID: 12553
		// (get) Token: 0x0600A0CC RID: 41164 RVA: 0x00413E2A File Offset: 0x0041202A
		// (set) Token: 0x0600A0CD RID: 41165 RVA: 0x00413E32 File Offset: 0x00412032
		public bool OnedriveDefaultToCloudEnabled
		{
			get
			{
				return this.m_onedriveDefaultToCloudEnabled;
			}
			set
			{
				this.m_onedriveDefaultToCloudEnabled = value;
			}
		}

		// Token: 0x1700310A RID: 12554
		// (get) Token: 0x0600A0CE RID: 41166 RVA: 0x00413E3C File Offset: 0x0041203C
		public string SelectedWebLanguage
		{
			get
			{
				string text = SPRequestParameterUtility.GetValue<string>(this.Page.Request, this.DdLanguageWebTemplate.Name, SPRequestParameterSource.Form);
				if (string.IsNullOrEmpty(text))
				{
					text = this.m_lcid;
				}
				return text;
			}
		}

		// Token: 0x1700310B RID: 12555
		// (get) Token: 0x0600A0CF RID: 41167 RVA: 0x00413E78 File Offset: 0x00412078
		public string SelectedSiteCompatibilityLevel
		{
			get
			{
				string text = ((this.DdSiteCompatibilityLevel == null) ? null : SPRequestParameterUtility.GetValue<string>(this.Page.Request, this.DdSiteCompatibilityLevel.Name, SPRequestParameterSource.Form));
				if (string.IsNullOrEmpty(text))
				{
					text = this.m_compatibilityLevel;
				}
				return text;
			}
		}

		// Token: 0x1700310C RID: 12556
		// (get) Token: 0x0600A0D0 RID: 41168 RVA: 0x00413EBD File Offset: 0x004120BD
		// (set) Token: 0x0600A0D1 RID: 41169 RVA: 0x00413EC5 File Offset: 0x004120C5
		public TemplatePicker.TemplateTypes TemplateTypesToShow
		{
			get
			{
				return this.m_ttToShow;
			}
			set
			{
				this.m_ttToShow = value;
			}
		}

		// Token: 0x1700310D RID: 12557
		// (get) Token: 0x0600A0D2 RID: 41170 RVA: 0x00413ED0 File Offset: 0x004120D0
		// (set) Token: 0x0600A0D3 RID: 41171 RVA: 0x00413F2D File Offset: 0x0041212D
		public SPCompatibilityRange CompatibilityRange
		{
			get
			{
				object obj = this.ViewState["CompatibilityRange"];
				if (obj != null)
				{
					return new SPCompatibilityRange((string)obj);
				}
				SPSite site = SPContext.Current.Site;
				if (site.SiteSubscription != null)
				{
					return SPTenantAdmin.GetEffectiveCompatibilityRange(site.WebApplication, site.SiteSubscription);
				}
				return site.WebApplication.CompatibilityRange;
			}
			set
			{
				this.ViewState["CompatibilityRange"] = value.Serialize();
			}
		}

		// Token: 0x1700310E RID: 12558
		// (get) Token: 0x0600A0D4 RID: 41172 RVA: 0x00413F45 File Offset: 0x00412145
		// (set) Token: 0x0600A0D5 RID: 41173 RVA: 0x00413F61 File Offset: 0x00412161
		public bool HonorVisibilityFeatureDependencies
		{
			get
			{
				return this.m_fHonorVisibilityFeatureDependencies == null || this.m_fHonorVisibilityFeatureDependencies.Value;
			}
			set
			{
				this.m_fHonorVisibilityFeatureDependencies = new bool?(value);
			}
		}

		// Token: 0x1700310F RID: 12559
		// (get) Token: 0x0600A0D6 RID: 41174 RVA: 0x00413F6F File Offset: 0x0041216F
		// (set) Token: 0x0600A0D7 RID: 41175 RVA: 0x00413F8B File Offset: 0x0041218B
		public bool ShowCustomTemplates
		{
			get
			{
				return this.m_fShowCustomTemplates == null || this.m_fShowCustomTemplates.Value;
			}
			set
			{
				this.m_fShowCustomTemplates = new bool?(value);
			}
		}

		// Token: 0x17003110 RID: 12560
		// (get) Token: 0x0600A0D8 RID: 41176 RVA: 0x00413F99 File Offset: 0x00412199
		// (set) Token: 0x0600A0D9 RID: 41177 RVA: 0x00413FB5 File Offset: 0x004121B5
		public bool IsSelfServiceSiteCreation
		{
			get
			{
				return this.m_fSelfServiceSiteCreation != null && this.m_fSelfServiceSiteCreation.Value;
			}
			set
			{
				this.m_fSelfServiceSiteCreation = new bool?(value);
			}
		}

		// Token: 0x17003111 RID: 12561
		// (get) Token: 0x0600A0DA RID: 41178 RVA: 0x00413FC3 File Offset: 0x004121C3
		// (set) Token: 0x0600A0DB RID: 41179 RVA: 0x00413FDF File Offset: 0x004121DF
		public bool AllowDeferredTemplateApplication
		{
			get
			{
				return this.m_fAllowDeferredTemplateApplication == null || this.m_fAllowDeferredTemplateApplication.Value;
			}
			set
			{
				this.m_fAllowDeferredTemplateApplication = new bool?(value);
			}
		}

		// Token: 0x17003112 RID: 12562
		// (get) Token: 0x0600A0DC RID: 41180 RVA: 0x00413FED File Offset: 0x004121ED
		// (set) Token: 0x0600A0DD RID: 41181 RVA: 0x00414009 File Offset: 0x00412209
		public bool UseParentWebTemplates
		{
			get
			{
				return this.m_fUseParentWebTemplates != null && this.m_fUseParentWebTemplates.Value;
			}
			set
			{
				this.m_fUseParentWebTemplates = new bool?(value);
			}
		}

		// Token: 0x17003113 RID: 12563
		// (get) Token: 0x0600A0DE RID: 41182 RVA: 0x00414017 File Offset: 0x00412217
		// (set) Token: 0x0600A0DF RID: 41183 RVA: 0x00414033 File Offset: 0x00412233
		public bool ShowLanguageDropDown
		{
			get
			{
				return this.m_fShowLanguageDropDown == null || this.m_fShowLanguageDropDown.Value;
			}
			set
			{
				this.m_fShowLanguageDropDown = new bool?(value);
			}
		}

		// Token: 0x17003114 RID: 12564
		// (get) Token: 0x0600A0E0 RID: 41184 RVA: 0x00414041 File Offset: 0x00412241
		// (set) Token: 0x0600A0E1 RID: 41185 RVA: 0x0041405D File Offset: 0x0041225D
		public bool ShowCompatibilityLevelDropDown
		{
			get
			{
				return this.m_fShowCompatibilityLevelDropDown == null || this.m_fShowCompatibilityLevelDropDown.Value;
			}
			set
			{
				this.m_fShowCompatibilityLevelDropDown = new bool?(value);
			}
		}

		// Token: 0x17003115 RID: 12565
		// (get) Token: 0x0600A0E2 RID: 41186 RVA: 0x0041406B File Offset: 0x0041226B
		// (set) Token: 0x0600A0E3 RID: 41187 RVA: 0x00414090 File Offset: 0x00412290
		public bool ShowCompatibilityLevelLabel
		{
			get
			{
				return !SPUtility.Block14ModeSite() && (this.m_fShowCompatibilityLevelLabel == null || this.m_fShowCompatibilityLevelLabel.Value);
			}
			set
			{
				this.m_fShowCompatibilityLevelLabel = new bool?(value);
			}
		}

		// Token: 0x17003116 RID: 12566
		// (get) Token: 0x0600A0E4 RID: 41188 RVA: 0x0041409E File Offset: 0x0041229E
		private string CustomDisplayCategory
		{
			get
			{
				if (this.m_sCustomDisplayCategory == null)
				{
					this.m_sCustomDisplayCategory = SPUtility.GetLocalizedString("$Resources:core,TemplatePickerControl_Custom;", "core", this.SelectedLanguage);
				}
				return this.m_sCustomDisplayCategory;
			}
		}

		// Token: 0x17003117 RID: 12567
		// (get) Token: 0x0600A0E5 RID: 41189 RVA: 0x004140C9 File Offset: 0x004122C9
		private int DefaultSiteCreationCompatibilityLevel
		{
			get
			{
				return this.CompatibilityRange.DefaultCompatibilityLevel;
			}
		}

		// Token: 0x0600A0E6 RID: 41190 RVA: 0x004140D8 File Offset: 0x004122D8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			if (this.m_lcid == null)
			{
				if (this.DdLanguageWebTemplate.Items.Count > 0)
				{
					this.m_lcid = this.DdLanguageWebTemplate.Value;
				}
				else
				{
					this.m_lcid = Thread.CurrentThread.CurrentUICulture.LCID.ToString();
				}
			}
			if (this.m_compatibilityLevel == null)
			{
				if (this.DdSiteCompatibilityLevel != null && this.DdSiteCompatibilityLevel.SelectedIndex >= 0)
				{
					this.m_compatibilityLevel = this.DdSiteCompatibilityLevel.Value;
				}
				else
				{
					this.m_compatibilityLevel = this.DefaultSiteCreationCompatibilityLevel.ToString(CultureInfo.InvariantCulture);
				}
			}
			SPServiceContext spserviceContext = SPServiceContext.Current;
			if (null != spserviceContext && Guid.Empty != spserviceContext.SiteSubscriptionId)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(SPServiceContext.Current);
				this.m_siteSubscriptionFeatureDefinitions = settings.GetFeaturePackFeatureDefinitions();
			}
			base.OnLoad(e);
		}

		// Token: 0x17003118 RID: 12568
		// (get) Token: 0x0600A0E7 RID: 41191 RVA: 0x004141BE File Offset: 0x004123BE
		private uint SelectedLanguage
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_lcid))
				{
					return SPContext.Current.Web.Language;
				}
				return uint.Parse(this.m_lcid, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x17003119 RID: 12569
		// (get) Token: 0x0600A0E8 RID: 41192 RVA: 0x004141ED File Offset: 0x004123ED
		private int SelectedCompatibilityLevel
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_compatibilityLevel))
				{
					return this.DefaultSiteCreationCompatibilityLevel;
				}
				return int.Parse(this.m_compatibilityLevel, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x1700311A RID: 12570
		// (get) Token: 0x0600A0E9 RID: 41193 RVA: 0x00414214 File Offset: 0x00412414
		private string SelectedCategory
		{
			get
			{
				string text = this.HiddenSelectedCategory.Value;
				if (string.IsNullOrEmpty(text))
				{
					text = this.m_sDisplayCategory;
				}
				return text;
			}
		}

		// Token: 0x0600A0EA RID: 41194 RVA: 0x00414240 File Offset: 0x00412440
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaiseCallbackEvent(string eventArgument)
		{
			if (!string.IsNullOrEmpty(eventArgument))
			{
				string[] array = eventArgument.Split(new char[] { '&' }, 3);
				if (!string.IsNullOrEmpty(array[0]))
				{
					this.m_lcid = SPHttpUtility.UrlKeyValueDecode(array[0]);
				}
				if (!string.IsNullOrEmpty(array[1]))
				{
					this.m_compatibilityLevel = SPHttpUtility.UrlKeyValueDecode(array[1]);
				}
				this.m_sDisplayCategory = array[2];
			}
		}

		// Token: 0x0600A0EB RID: 41195 RVA: 0x004142A3 File Offset: 0x004124A3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetCallbackResult()
		{
			return this.InvokeCallbackEvent(this.m_lcid, this.m_compatibilityLevel);
		}

		// Token: 0x0600A0EC RID: 41196 RVA: 0x004142B8 File Offset: 0x004124B8
		protected virtual string InvokeCallbackEvent(string lcid, string compatibilityLevel)
		{
			return this.GetWebTemplateListAsString(uint.Parse(lcid, CultureInfo.InvariantCulture), int.Parse(compatibilityLevel, CultureInfo.InvariantCulture), this.m_sDisplayCategory);
		}

		// Token: 0x0600A0ED RID: 41197 RVA: 0x004142E9 File Offset: 0x004124E9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!this.Page.IsCallback)
			{
				this.PopulateWebTemplateLanguageList();
				this.PopulateSiteCompatibilityLevelList();
				this.EnsureWebTemplateList();
				this.PopulateWebTemplateList();
			}
			this.RegisterWebTemplateClientScript();
			this.RegisterClientCallBackCode();
			this.RenderWebTemplatesInfo();
		}

		// Token: 0x0600A0EE RID: 41198 RVA: 0x0041432C File Offset: 0x0041252C
		private void RenderWebTemplatesInfo()
		{
			if (this.m_dtWebTemplates != null)
			{
				for (int i = 0; i < this.m_dtWebTemplates.Rows.Count; i++)
				{
					DataRow dataRow = this.m_dtWebTemplates.Rows[i];
					this.RegisterHiddenFields(i, dataRow["Description"].ToString());
				}
			}
		}

		// Token: 0x0600A0EF RID: 41199 RVA: 0x00414388 File Offset: 0x00412588
		private SPWebTemplateCollection GetAvailableWebTemplates(uint lcid, int compatibilityLevel)
		{
			SPWeb spweb = SPContext.Current.Web;
			if (this.UseParentWebTemplates && !spweb.IsRootWeb)
			{
				spweb = spweb.ParentWeb;
			}
			SPWebTemplateCollection spwebTemplateCollection;
			if (this.TemplateTypesToShow == TemplatePicker.TemplateTypes.RootWeb)
			{
				spwebTemplateCollection = spweb.Site.GetWebTemplates(lcid, compatibilityLevel);
			}
			else
			{
				spwebTemplateCollection = spweb.GetAvailableWebTemplates(lcid);
			}
			if (spwebTemplateCollection != null && this.AllowDeferredTemplateApplication)
			{
				SPWebTemplate spwebTemplate = new SPWebTemplate(0, "__SELECTLATER", SPUtility.GetLocalizedString("$Resources:core,TemplatePickerControl_ApplyLaterTemplateTitle;", "core", lcid), SPUtility.GetLocalizedString("$Resources:core,TemplatePickerControl_ApplyLaterTemplateDescription;", "core", lcid), "/" + SPUtility.ContextLayoutsFolder + "/images/blankprev.png", 4, false, false, lcid, null, null, null, false, false, null, this.CustomDisplayCategory, null, false, Guid.Empty, false, false, null, string.Empty);
				spwebTemplateCollection.Add(spwebTemplate);
			}
			return spwebTemplateCollection;
		}

		// Token: 0x0600A0F0 RID: 41200 RVA: 0x0041444C File Offset: 0x0041264C
		private string GetCompatibilityLevelDisplayName(int compatibilityLevel)
		{
			switch (compatibilityLevel)
			{
			case 14:
				return "2010";
			case 15:
				return "2013";
			default:
				return "(unknown)";
			}
		}

		// Token: 0x0600A0F1 RID: 41201 RVA: 0x00414480 File Offset: 0x00412680
		private void EnsureWebTemplateList()
		{
			this.m_dtWebTemplates = new DataTable();
			this.m_dtWebTemplates.Locale = CultureInfo.InvariantCulture;
			this.m_dtWebTemplates.Columns.Add(new DataColumn("Title", typeof(string)));
			this.m_dtWebTemplates.Columns.Add(new DataColumn("Name", typeof(string)));
			this.m_dtWebTemplates.Columns.Add(new DataColumn("Description", typeof(string)));
			ArrayList arrayList = new ArrayList();
			bool flag = true;
			bool flag2 = false;
			if (base.IsPostBack)
			{
				this.m_sDisplayCategory = this.SelectedCategory;
			}
			else if (this.m_sDisplayCategory == null)
			{
				this.m_sDisplayCategory = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "DisplayCategory");
			}
			if (this.m_sDisplayCategory != null)
			{
				flag2 = true;
			}
			SPWebTemplateCollection availableWebTemplates = this.GetAvailableWebTemplates(this.SelectedLanguage, this.SelectedCompatibilityLevel);
			if (availableWebTemplates != null)
			{
				int num = 0;
				foreach (object obj in availableWebTemplates)
				{
					SPWebTemplate spwebTemplate = (SPWebTemplate)obj;
					if (this.WebTemplateVisibleInContext(spwebTemplate))
					{
						string text = spwebTemplate.DisplayCategory;
						if (text == null)
						{
							text = this.CustomDisplayCategory;
						}
						if (!arrayList.Contains(text))
						{
							HtmlAnchor htmlAnchor = new HtmlAnchor();
							Panel panel = new Panel();
							Panel panel2 = new Panel();
							if (text == this.m_sDisplayCategory || (flag && !flag2))
							{
								flag2 = true;
								this.m_sDisplayCategory = text;
								panel.CssClass = "ms-templatepickerselected";
							}
							else
							{
								panel.CssClass = "ms-templatepickerunselected";
							}
							htmlAnchor.InnerText = text;
							if (this.m_lcid == null)
							{
								this.m_lcid = SPContext.Current.Web.Language.ToString(CultureInfo.InvariantCulture);
							}
							if (this.m_compatibilityLevel == null)
							{
								this.m_compatibilityLevel = this.DefaultSiteCreationCompatibilityLevel.ToString(CultureInfo.InvariantCulture);
							}
							htmlAnchor.ID = "tabid" + num.ToString(CultureInfo.InvariantCulture);
							string text2 = string.Concat(new string[]
							{
								"javascript:GetWebTemplates('",
								SPHttpUtility.UrlKeyValueEncode(this.m_lcid),
								"&",
								SPHttpUtility.UrlKeyValueEncode(this.m_compatibilityLevel),
								"&",
								SPHttpUtility.UrlKeyValueEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(text)),
								"', 'context');"
							});
							htmlAnchor.HRef = SPHttpUtility.HtmlEncode(text2);
							panel2.Controls.Add(htmlAnchor);
							panel.Controls.Add(panel2);
							this.FilterTabs.Controls.Add(panel);
							arrayList.Add(text);
							num++;
							flag = false;
						}
						if (!flag2 || !(text != this.m_sDisplayCategory))
						{
							DataRow dataRow = this.m_dtWebTemplates.NewRow();
							dataRow[0] = spwebTemplate.Title;
							dataRow[1] = spwebTemplate.Name;
							dataRow[2] = spwebTemplate.Description;
							this.m_dtWebTemplates.Rows.Add(dataRow);
							if (!base.IsPostBack)
							{
								int? num2 = SPRequestParameterUtility.TryGetValue<int?>(this.Context.Request, "webtmpid");
								int? num3 = SPRequestParameterUtility.TryGetValue<int?>(this.Context.Request, "webtmpconfig");
								int num4 = -1;
								int num5 = 0;
								if (num2 != null)
								{
									num4 = num2.Value;
									if (num3 != null)
									{
										num5 = num3.Value;
									}
								}
								if (num4 != -1 && spwebTemplate.ID == num4 && spwebTemplate.Configuration == num5)
								{
									this.m_iSelectedTemplate = this.m_dtWebTemplates.Rows.Count - 1;
								}
							}
							if (base.IsPostBack && this.SelectedWebTemplate == spwebTemplate.Name)
							{
								this.m_iSelectedTemplate = this.m_dtWebTemplates.Rows.Count - 1;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600A0F2 RID: 41202 RVA: 0x004148A0 File Offset: 0x00412AA0
		private string GetWebTemplateListAsString(uint lcid, int compatibilityLevel, string category)
		{
			string text = "";
			int num = 0;
			ArrayList arrayList = new ArrayList();
			bool flag = true;
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(compatibilityLevel);
			if (globalInstalledLanguages != null)
			{
				SortedList sortedList = new SortedList();
				int count = globalInstalledLanguages.Count;
				for (int i = 0; i < count; i++)
				{
					int lcid2 = globalInstalledLanguages[i].LCID;
					if (lcid2 != 2074)
					{
						string displayName = globalInstalledLanguages[i].DisplayName;
						string text6;
						if ((long)lcid2 == (long)((ulong)lcid))
						{
							text6 = "1";
						}
						else
						{
							text6 = "0";
						}
						text6 += SPHttpUtility.EcmaScriptStringLiteralEncode("#;#");
						text6 += lcid2.ToString(CultureInfo.InvariantCulture);
						text6 += SPHttpUtility.EcmaScriptStringLiteralEncode("#;#");
						text6 += SPHttpUtility.UrlKeyValueEncode(displayName);
						sortedList.Add(displayName, text6);
					}
				}
				for (int j = 0; j < sortedList.Count; j++)
				{
					text5 = text5 + sortedList.GetByIndex(j) + SPHttpUtility.EcmaScriptStringLiteralEncode("?");
				}
			}
			SPWebTemplateCollection availableWebTemplates = this.GetAvailableWebTemplates(lcid, compatibilityLevel);
			if (availableWebTemplates != null)
			{
				foreach (object obj in availableWebTemplates)
				{
					SPWebTemplate spwebTemplate = (SPWebTemplate)obj;
					if (this.WebTemplateVisibleInContext(spwebTemplate))
					{
						string text7 = spwebTemplate.DisplayCategory;
						if (text7 == null)
						{
							text7 = this.CustomDisplayCategory;
						}
						if (!arrayList.Contains(text7))
						{
							if (flag && string.IsNullOrEmpty(category))
							{
								category = text7;
							}
							if (text7 == category)
							{
								text2 = text2 + "1" + SPHttpUtility.UrlKeyValueEncode(text7);
							}
							else
							{
								text2 = text2 + "0" + SPHttpUtility.UrlKeyValueEncode(text7);
							}
							text2 += SPHttpUtility.EcmaScriptStringLiteralEncode("?");
							arrayList.Add(text7);
							flag = false;
						}
						if (text7 == category)
						{
							text3 += SPHttpUtility.UrlKeyValueEncode(spwebTemplate.Name);
							text3 += SPHttpUtility.EcmaScriptStringLiteralEncode("#;#");
							text3 += SPHttpUtility.UrlKeyValueEncode(spwebTemplate.Title);
							text3 += SPHttpUtility.EcmaScriptStringLiteralEncode("?");
							text4 += SPHttpUtility.EcmaScriptStringLiteralEncode("#;#");
							text4 += SPHttpUtility.UrlKeyValueEncode(spwebTemplate.Description);
							text4 += SPHttpUtility.EcmaScriptStringLiteralEncode("?");
							num++;
						}
					}
				}
				text = string.Concat(new string[]
				{
					text5,
					SPHttpUtility.EcmaScriptStringLiteralEncode("="),
					text2,
					SPHttpUtility.EcmaScriptStringLiteralEncode("="),
					text3,
					SPHttpUtility.EcmaScriptStringLiteralEncode("="),
					text4
				});
			}
			return text;
		}

		// Token: 0x0600A0F3 RID: 41203 RVA: 0x00414BC4 File Offset: 0x00412DC4
		private void RegisterHiddenFields(int counter, string templateDescription)
		{
			SPPageContentManager.RegisterHiddenField(this.Page, "HidDescription" + counter, templateDescription);
		}

		// Token: 0x0600A0F4 RID: 41204 RVA: 0x00414BE4 File Offset: 0x00412DE4
		private void PopulateWebTemplateList()
		{
			this.LbWebTemplate.DataSource = this.m_dtWebTemplates;
			this.LbWebTemplate.DataTextField = "Title";
			this.LbWebTemplate.DataValueField = "Name";
			this.LbWebTemplate.DataBind();
			if (this.m_dtWebTemplates.Rows.Count > this.m_iSelectedTemplate)
			{
				this.LbWebTemplate.SelectedIndex = this.m_iSelectedTemplate;
				DataRow dataRow = this.m_dtWebTemplates.Rows[this.m_iSelectedTemplate];
				this.LabelWebTemplateDescription.Text = SPHttpUtility.HtmlEncode(dataRow["Description"].ToString());
			}
		}

		// Token: 0x0600A0F5 RID: 41205 RVA: 0x00414C90 File Offset: 0x00412E90
		private void PopulateWebTemplateLanguageList()
		{
			if (!base.IsPostBack)
			{
				SPWeb web = SPContext.Current.Web;
				SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(15);
				SPLanguageCollection globalInstalledLanguages2 = SPLanguageSettings.GetGlobalInstalledLanguages(14);
				SPLanguageCollection splanguageCollection = ((this.SelectedCompatibilityLevel == 14) ? globalInstalledLanguages2 : globalInstalledLanguages);
				if (splanguageCollection != null)
				{
					SortedList sortedList = new SortedList();
					int count = splanguageCollection.Count;
					for (int i = 0; i < count; i++)
					{
						int lcid = splanguageCollection[i].LCID;
						if (lcid != 2074)
						{
							string displayName = splanguageCollection[i].DisplayName;
							sortedList.Add(displayName, new ListItem(displayName, lcid.ToString(CultureInfo.InvariantCulture))
							{
								Selected = ((long)lcid == (long)((ulong)web.Language))
							});
						}
					}
					for (int j = 0; j < sortedList.Count; j++)
					{
						this.DdLanguageWebTemplate.Items.Add((ListItem)sortedList.GetByIndex(j));
					}
					if (!this.ShowLanguageDropDown || ((!this.CompatibilityRange.IsValid(14) || globalInstalledLanguages2 == null || globalInstalledLanguages2.Count <= 1) && (!this.CompatibilityRange.IsValid(15) || globalInstalledLanguages == null || globalInstalledLanguages.Count <= 1)))
					{
						this.DdLanguageWebTemplate.Visible = false;
						this.DDLanguageFormControl.Visible = false;
					}
				}
			}
		}

		// Token: 0x0600A0F6 RID: 41206 RVA: 0x00414DDC File Offset: 0x00412FDC
		private void PopulateSiteCompatibilityLevelList()
		{
			if (!base.IsPostBack && this.DdSiteCompatibilityLevel != null)
			{
				ListItem listItem = new ListItem(this.GetCompatibilityLevelDisplayName(this.DefaultSiteCreationCompatibilityLevel), this.DefaultSiteCreationCompatibilityLevel.ToString(CultureInfo.InvariantCulture));
				listItem.Selected = true;
				this.DdSiteCompatibilityLevel.Items.Add(listItem);
				if (!this.CompatibilityRange.Singular)
				{
					int num = ((this.DefaultSiteCreationCompatibilityLevel == 15) ? 14 : 15);
					listItem = new ListItem(this.GetCompatibilityLevelDisplayName(num), num.ToString(CultureInfo.InvariantCulture));
					this.DdSiteCompatibilityLevel.Items.Add(listItem);
				}
				if (this.CompatibilityRange.Singular || !this.ShowCompatibilityLevelDropDown)
				{
					this.DdSiteCompatibilityLevel.Visible = false;
					string text = ((this.DefaultSiteCreationCompatibilityLevel == 15) ? "$Resources:core,TemplatePickerControl_CurrentCompatibilityLevelWillBeUsed;" : "$Resources:core,TemplatePickerControl_PreviousCompatibilityLevelWillBeUsed;");
					this.DDCompatibilityLevelFormControl.LabelText = SPUtility.GetLocalizedString(text, "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID);
					if (!this.ShowCompatibilityLevelLabel)
					{
						this.DDCompatibilityLevelFormControl.Visible = false;
					}
				}
			}
		}

		// Token: 0x0600A0F7 RID: 41207 RVA: 0x00414EF8 File Offset: 0x004130F8
		private void RegisterClientCallBackCode()
		{
			this.DdLanguageWebTemplate.Attributes.Add("onchange", string.Concat(new object[]
			{
				"var compatddl=document.getElementById('",
				(this.DdSiteCompatibilityLevel == null) ? "InvalidDdSiteCompatibilityLevelId" : this.DdSiteCompatibilityLevel.ClientID,
				"'); if (compatddl != null) {GetWebTemplates(this.options[this.selectedIndex].value +'&'+ compatddl.options[compatddl.selectedIndex].value +'&', 'context');} else {GetWebTemplates(this.options[this.selectedIndex].value +'&'+",
				this.DefaultSiteCreationCompatibilityLevel,
				"+'&', 'context');}"
			}));
			if (this.DdSiteCompatibilityLevel != null)
			{
				this.DdSiteCompatibilityLevel.Attributes.Add("onchange", string.Concat(new string[]
				{
					"var langddl=document.getElementById('",
					this.DdLanguageWebTemplate.ClientID,
					"'); if (langddl != null) {GetWebTemplates(langddl.options[langddl.selectedIndex].value + '&' + this.options[this.selectedIndex].value +'&', 'context');} else {GetWebTemplates(",
					this.SelectedWebLanguage,
					"+'&' + this.options[this.selectedIndex].value +'&', 'context');}"
				}));
			}
			string callbackEventReference = this.Page.ClientScript.GetCallbackEventReference(this, "lcidcompatvalue", "ClientCallback", "context", "ClientCallbackError", false);
			string text = "function GetWebTemplates(lcidcompatvalue, context){" + callbackEventReference + "; }";
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(TemplatePicker), "GetWebTemplates", text);
			string text2 = string.Concat(new object[]
			{
				"\r\n          // <![CDATA[\r\n            function ClientCallback(result,context)\r\n            {\r\n                if(!result)\r\n                    return;\r\n                var tabsdiv = document.getElementById(\"",
				this.FilterTabs.ClientID,
				"\");\r\n                var numchilds = tabsdiv.childNodes.length;\r\n                for (var i = 0; i< numchilds; i++) {\r\n                    tabsdiv.removeChild(tabsdiv.childNodes[0]);\r\n                }\r\n\r\n                var tabsandtemplates = result.split('=');\r\n                var langddl = document.getElementById(\"",
				this.DdLanguageWebTemplate.ClientID,
				"\");  \r\n\r\n                if (langddl != null)\r\n                {\r\n                    var numlangchilds = langddl.childNodes.length;\r\n                    for (var i = 0; i< numlangchilds; i++)\r\n                    {\r\n                        langddl.removeChild(langddl.childNodes[0]);\r\n                    }\r\n\r\n                    var langrows = tabsandtemplates[0].split('?'); \r\n                    for (var i = 0; i < (langrows.length -1 ); ++i)\r\n                    {\r\n                        var values = langrows[i].split('#;#');\r\n                        var selected = values[0];\r\n                        var option = document.createElement(\"OPTION\");\r\n                        option.value = unescapeProperly(values[1]);\r\n                        if (selected == \"1\")\r\n                        {\r\n                            option.selected = true;\r\n                        }\r\n                        var textname = document.createTextNode(unescapeProperly(values[2]));\r\n                        option.appendChild(textname);   \r\n                        langddl.appendChild(option);\r\n                    }\r\n                }\r\n\r\n                var tabs = tabsandtemplates[1].split('?');\r\n                var selectedTab = -1;\r\n\r\n                for (var i = 0; i < (tabs.length -1 ); ++i)\r\n                {\r\n                    var selected = tabs[i].substring(0,1);\r\n                    var value = tabs[i].substring(1);\r\n                    var tab = document.createElement(\"A\");\r\n                    var outerdiv = document.createElement(\"DIV\");\r\n                    var innerdiv = document.createElement(\"DIV\");\r\n                    var langddl = document.getElementById(\"",
				this.DdLanguageWebTemplate.ClientID,
				"\");  \r\n                    var lcid = \"\";\r\n                    if (langddl != null)\r\n                        lcid = langddl.options[langddl.selectedIndex].value;\r\n                    var compatddl = document.getElementById(\"",
				(this.DdSiteCompatibilityLevel == null) ? "InvalidDdSiteCompatibilityLevelId" : this.DdSiteCompatibilityLevel.ClientID,
				"\");  \r\n                    var compatLevel = \"",
				this.DefaultSiteCreationCompatibilityLevel,
				"\";\r\n                    if (compatddl != null)\r\n                        compatLevel = compatddl.options[compatddl.selectedIndex].value;\r\n                    tab.id = \"tabid\" + i;\r\n                    tab.href=\"javascript:GetWebTemplates('\"+lcid+\"&\"+compatLevel+\"&\"+escapeProperly(STSScriptEncode(unescapeProperly(value)))+\"', 'context') \";                   \r\n                    var textname = document.createTextNode(unescapeProperly(value));\r\n                    tab.appendChild(textname);\r\n                    if (selected == \"1\") \r\n                    {\r\n                       outerdiv.className=\"ms-templatepickerselected\";                        \r\n                       if (document.getElementById(\"",
				this.HiddenSelectedCategory.ClientID,
				"\") != null)\r\n                       {\r\n                           document.getElementById(\"",
				this.HiddenSelectedCategory.ClientID,
				"\").value = unescapeProperly(value);\r\n                           selectedTab = i;\r\n                       }\r\n                    }\r\n                    else\r\n                    {\r\n                       outerdiv.className=\"ms-templatepickerunselected\";\r\n                    }\r\n                    innerdiv.appendChild(tab);\r\n                    outerdiv.appendChild(innerdiv);\r\n                    tabsdiv.appendChild(outerdiv);\r\n                }\r\n\r\n                if(selectedTab != -1)\r\n                {\r\n                    document.getElementById(\"tabid\" + selectedTab).focus();\r\n                }\r\n\r\n                var templateListBox = document.getElementById(\"",
				this.LbWebTemplate.ClientID,
				"\");\r\n                if(!templateListBox)\r\n                    return;\r\n                templateListBox.length = 0;\r\n                var rows = tabsandtemplates[2].split('?'); \r\n                for (var i = 0; i < (rows.length -1 ); ++i)\r\n                {\r\n                    var values = rows[i].split('#;#');\r\n                    var option = document.createElement(\"OPTION\");\r\n                    option.value = unescapeProperly(values[0]);\r\n                    var textname = document.createTextNode(unescapeProperly(values[1]));\r\n                    option.appendChild(textname);   \r\n                    templateListBox.appendChild(option);\r\n                }\r\n                templateListBox.selectedIndex = 0;\r\n                var hiddenfields = tabsandtemplates[3].split('?');\r\n                var hflength = hiddenfields.length - 1;\r\n                for (var i = 0; i < hflength; ++i)\r\n                {\r\n                    var values = hiddenfields[i].split('#;#');\r\n                    var hiddescription = document.getElementById(\"HidDescription\"+i);\r\n                    if (hiddescription == null) {\r\n                        hiddescription = document.createElement(\"INPUT\");\r\n                        hiddescription.setAttribute(\"type\",\"hidden\");\r\n                        hiddescription.setAttribute(\"name\",\"HidDescription\"+i);\r\n                        hiddescription.setAttribute(\"id\",\"HidDescription\"+i); \r\n                        document.body.appendChild(hiddescription);\r\n                    }\r\n                    hiddescription.setAttribute(\"value\",unescapeProperly(values[1]));\r\n                }   \r\n                OnWebTemplateChange();\r\n            }\r\n            // ]]>\r\n"
			});
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(TemplatePicker), "ClientCallback", text2);
			string text3 = "\r\n            // <![CDATA[\r\n            function ClientCallbackError(result, clientsideString)\r\n            { \r\n                alert(result); \r\n            }\r\n            // ]]>\r\n";
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(TemplatePicker), "ClientCallbackError", text3);
		}

		// Token: 0x0600A0F8 RID: 41208 RVA: 0x00415154 File Offset: 0x00413354
		private void RegisterWebTemplateClientScript()
		{
			string text = string.Empty;
			if (this.OnedriveDefaultToCloudEnabled)
			{
				string oneDriveDefaultToCloudTextBlock = TemplatePicker.GetOneDriveDefaultToCloudTextBlock();
				string text2 = oneDriveDefaultToCloudTextBlock.Replace("\"", "\\\"");
				string text3 = "https://go.microsoft.com/fwlink/?LinkId={0}";
				string text4 = "854627";
				string text5 = "/_admin/cloudconfiguration.aspx";
				string text6 = string.Format(CultureInfo.CurrentUICulture, text3, new object[] { text4 });
				text = string.Concat(new string[]
				{
					" var val = document.getElementById(\"",
					this.HiddenSelectedCategory.ClientID,
					"\").value;\r\n                                      if(val == \"Enterprise\" && index == 8)\r\n                                      {\r\n                                            var divObj = document.createElement(\"div\");\r\n                                            divObj.innerHTML = \"",
					text2,
					"\";\r\n                                            divObj.setAttribute(\"class\", \"ms-suggestion-msg\");\r\n                                            divObj.getElementsByTagName(\"a\")[0].setAttribute(\"href\",\"",
					text5,
					"\");\r\n                                            divObj.getElementsByTagName(\"a\")[1].setAttribute(\"href\",\"",
					text6,
					"\");\r\n                                            objLabel.appendChild(divObj);\r\n                                      }"
				});
			}
			string text7 = string.Concat(new string[]
			{
				"\r\n            // <![CDATA[\r\n            function OnWebTemplateChange()\r\n            {\r\n                var index = document.getElementById(\"",
				this.LbWebTemplate.ClientID,
				"\").selectedIndex;\r\n                if (typeof(index) != \"undefined\")\r\n                {\r\n                    if (index >=0 )\r\n                    {        \r\n                        var idDescription = \"HidDescription\" + index;\r\n                        if (document.getElementById(idDescription) != null)\r\n                        {\r\n                            var objLabel = document.getElementById(\"",
				this.LabelWebTemplateDescription.ClientID,
				"\");\r\n                            var strDescription = document.getElementById(idDescription).value; \r\n                            var textname = document.createTextNode(strDescription);\r\n                            var numchilds = objLabel.childNodes.length;\r\n                            for (var i = 0; i< numchilds; i++) {\r\n                                objLabel.removeChild(objLabel.childNodes[0]);\r\n                            }\r\n                            objLabel.appendChild(textname);\r\n                            ",
				text,
				"\r\n                        }\r\n                    }\r\n                }\r\n            }\r\n            // ]]>\r\n"
			});
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(TemplatePicker), "WebTemplateChangeScript", text7);
		}

		// Token: 0x0600A0F9 RID: 41209 RVA: 0x0041528C File Offset: 0x0041348C
		private bool WebTemplateVisibleInContext(SPWebTemplate webTemplate)
		{
			bool flag = true;
			int? num = SPRequestParameterUtility.TryGetValue<int?>(HttpContext.Current.Request, "ID");
			int num2 = -1;
			bool flag2 = false;
			SPWeb web = SPContext.Current.Web;
			if (num != null)
			{
				num2 = num.Value;
				flag2 = true;
			}
			if (webTemplate.IsHidden)
			{
				flag = false;
			}
			else if (flag2 && webTemplate.ID != num2)
			{
				flag = false;
			}
			else if (webTemplate.IsRootWebOnly && (this.TemplateTypesToShow == TemplatePicker.TemplateTypes.SubWeb || (this.TemplateTypesToShow == TemplatePicker.TemplateTypes.ContextSensitive && !web.IsRootWeb)))
			{
				flag = false;
			}
			else if (webTemplate.IsSubWebOnly && (this.TemplateTypesToShow == TemplatePicker.TemplateTypes.RootWeb || (this.TemplateTypesToShow == TemplatePicker.TemplateTypes.ContextSensitive && web.IsRootWeb)))
			{
				flag = false;
			}
			else if (!this.ShowCustomTemplates && !webTemplate.IsFarmWideTemplate && webTemplate.IsCustomTemplate)
			{
				flag = false;
			}
			else if (!this.ShowCustomTemplates && webTemplate.IsWebTemplateFromFeature && !webTemplate.IsFarmWideTemplate)
			{
				flag = false;
			}
			else
			{
				if (webTemplate.VisibilityFeatureDependencyId != Guid.Empty)
				{
					SPFeatureDefinition spfeatureDefinition = SPFarm.Local.FeatureDefinitions[webTemplate.VisibilityFeatureDependencyId];
					if (spfeatureDefinition == null)
					{
						return false;
					}
					if (spfeatureDefinition.Scope == SPFeatureScope.Farm || (spfeatureDefinition.Scope == SPFeatureScope.WebApplication && this.HonorVisibilityFeatureDependencies) || (spfeatureDefinition.Scope == SPFeatureScope.Site && this.HonorVisibilityFeatureDependencies))
					{
						SPFeatureCollection spfeatureCollection;
						if (spfeatureDefinition.Scope == SPFeatureScope.Site)
						{
							spfeatureCollection = web.Site.Features;
						}
						else if (spfeatureDefinition.Scope == SPFeatureScope.WebApplication)
						{
							spfeatureCollection = web.Site.WebApplication.Features;
						}
						else
						{
							SPWebService spwebService = (SPWebService)web.Site.WebApplication.Parent;
							spfeatureCollection = spwebService.Features;
						}
						if (spfeatureCollection[spfeatureDefinition.Id] == null)
						{
							return false;
						}
					}
					if (this.m_siteSubscriptionFeatureDefinitions != null && (spfeatureDefinition.Scope == SPFeatureScope.Site || spfeatureDefinition.Scope == SPFeatureScope.Web) && !this.m_siteSubscriptionFeatureDefinitions.Contains(spfeatureDefinition))
					{
						return false;
					}
				}
				ExpFeatureId expFeatureId;
				if (this.IsSelfServiceSiteCreation && webTemplate.IsHideInSelfServiceCreation)
				{
					flag = false;
				}
				else if (TemplatePicker.IsWebTemplateHiddenInContext(webTemplate, this.SelectedCompatibilityLevel))
				{
					flag = false;
				}
				else if (!string.IsNullOrEmpty(webTemplate.DarkDeploymentFeatureId) && Enum.TryParse<ExpFeatureId>(webTemplate.DarkDeploymentFeatureId, out expFeatureId) && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, expFeatureId))
				{
					ULS.SendTraceTag(4059931U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Template not shown due to dark deployment.  FeatureId: {0}", new object[] { webTemplate.DarkDeploymentFeatureId });
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x0600A0FA RID: 41210 RVA: 0x00415514 File Offset: 0x00413714
		internal static bool IsWebTemplateHiddenInContext(SPWebTemplate webTemplate, int compatibilityLevel)
		{
			if (SPContext.Current.SiteFeatures[TemplatePicker.LiteMarkerFeatureId] != null)
			{
				foreach (string text in TemplatePicker.TemplatesToDisableForLite)
				{
					if (string.Compare(webTemplate.Name, text, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return true;
					}
				}
			}
			if (SPFarm.Local.FeatureDefinitions[TemplatePicker.SpoMarkerFeatureId] != null && compatibilityLevel < 15)
			{
				foreach (string text2 in TemplatePicker.TemplatesToDisableForO14)
				{
					if (string.Compare(webTemplate.Name, text2, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600A0FB RID: 41211 RVA: 0x004155C0 File Offset: 0x004137C0
		public static string GetOneDriveDefaultToCloudTextBlock()
		{
			string text = "<a href=\"{0}\">";
			string text2 = "</a>";
			string text3 = "<br/>";
			string text4 = "https://go.microsoft.com/fwlink/?LinkId={0}";
			string text5 = "854627";
			string text6 = "/_admin/cloudconfiguration.aspx";
			string text7 = string.Format(CultureInfo.CurrentUICulture, text4, new object[] { text5 });
			string text8 = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("DefaultToCloud_MySiteSuggestion_ConfigureLink_Text", new object[0]), new object[]
			{
				string.Format(CultureInfo.InvariantCulture, text, new object[] { text6 }),
				text2
			});
			string text9 = text3 + string.Format(CultureInfo.InvariantCulture, text, new object[] { text7 }) + SPResource.GetString("DefaultToCloud_MySiteSuggestion_LearnMoreLink_Text", new object[0]) + text2;
			return text8 + text9;
		}

		// Token: 0x04005C89 RID: 23689
		internal const string DocCenterInternalName = "BDR#0";

		// Token: 0x04005C8A RID: 23690
		internal const string RecordCenterInternalName = "OFFILE#1";

		// Token: 0x04005C8B RID: 23691
		internal const string MicrosoftOfficeProjectInternalName = "PWS#0";

		// Token: 0x04005C8C RID: 23692
		private const string nameTitleSeperator = "#;#";

		// Token: 0x04005C8D RID: 23693
		private const string groupSeperator = "?";

		// Token: 0x04005C8E RID: 23694
		private const string selectLaterTemplateName = "__SELECTLATER";

		// Token: 0x04005C8F RID: 23695
		internal static readonly Guid LiteMarkerFeatureId = new Guid("B6F344B4-1563-416b-96E0-A1C5D7002E5C");

		// Token: 0x04005C90 RID: 23696
		internal static readonly Guid SpoMarkerFeatureId = new Guid("69FEDCE4-714A-4ed7-A79D-F1437E2111F7");

		// Token: 0x04005C91 RID: 23697
		private static readonly string[] TemplatesToDisableForLite = new string[] { "BDR#0", "OFFILE#1" };

		// Token: 0x04005C92 RID: 23698
		private static readonly string[] TemplatesToDisableForO14 = new string[] { "BDR#0", "OFFILE#1", "PWS#0" };

		// Token: 0x04005C93 RID: 23699
		protected Label LabelWebTemplateDescription;

		// Token: 0x04005C94 RID: 23700
		protected HtmlSelect LbWebTemplate;

		// Token: 0x04005C95 RID: 23701
		protected HtmlSelect DdLanguageWebTemplate;

		// Token: 0x04005C96 RID: 23702
		protected HtmlSelect DdSiteCompatibilityLevel;

		// Token: 0x04005C97 RID: 23703
		protected HtmlInputHidden HiddenSelectedCategory;

		// Token: 0x04005C98 RID: 23704
		protected InputFormControl DDLanguageFormControl;

		// Token: 0x04005C99 RID: 23705
		protected InputFormControl DDCompatibilityLevelFormControl;

		// Token: 0x04005C9A RID: 23706
		protected HtmlGenericControl FilterTabs;

		// Token: 0x04005C9B RID: 23707
		private HashSet<SPFeatureDefinition> m_siteSubscriptionFeatureDefinitions;

		// Token: 0x04005C9C RID: 23708
		private DataTable m_dtWebTemplates;

		// Token: 0x04005C9D RID: 23709
		private TemplatePicker.TemplateTypes m_ttToShow = TemplatePicker.TemplateTypes.ContextSensitive;

		// Token: 0x04005C9E RID: 23710
		private bool? m_fShowCustomTemplates;

		// Token: 0x04005C9F RID: 23711
		private bool? m_fSelfServiceSiteCreation;

		// Token: 0x04005CA0 RID: 23712
		private bool? m_fHonorVisibilityFeatureDependencies;

		// Token: 0x04005CA1 RID: 23713
		private bool? m_fAllowDeferredTemplateApplication;

		// Token: 0x04005CA2 RID: 23714
		private bool? m_fUseParentWebTemplates;

		// Token: 0x04005CA3 RID: 23715
		private bool? m_fShowLanguageDropDown;

		// Token: 0x04005CA4 RID: 23716
		private bool? m_fShowCompatibilityLevelDropDown;

		// Token: 0x04005CA5 RID: 23717
		private bool? m_fShowCompatibilityLevelLabel;

		// Token: 0x04005CA6 RID: 23718
		private int m_iSelectedTemplate;

		// Token: 0x04005CA7 RID: 23719
		private string m_sCustomDisplayCategory;

		// Token: 0x04005CA8 RID: 23720
		private string m_sDisplayCategory;

		// Token: 0x04005CA9 RID: 23721
		private string m_lcid;

		// Token: 0x04005CAA RID: 23722
		private string m_compatibilityLevel;

		// Token: 0x04005CAB RID: 23723
		private bool m_onedriveDefaultToCloudEnabled;

		// Token: 0x02000F72 RID: 3954
		[Flags]
		public enum TemplateTypes
		{
			// Token: 0x04005CAD RID: 23725
			None = 0,
			// Token: 0x04005CAE RID: 23726
			SubWeb = 1,
			// Token: 0x04005CAF RID: 23727
			RootWeb = 2,
			// Token: 0x04005CB0 RID: 23728
			ContextSensitive = 4
		}
	}
}
