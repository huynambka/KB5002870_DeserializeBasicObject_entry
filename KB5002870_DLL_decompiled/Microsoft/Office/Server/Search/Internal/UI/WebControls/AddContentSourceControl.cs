using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class AddContentSourceControl : ManageContentSourceControl
{
	protected InputFormSectionHelpArea spSettingsHelpArea;

	protected InputFormSectionHelpText crawlSettingsInductiveText_main;

	protected InputFormSectionHelpText crawlSettingsInductiveText;

	protected InputFormDynamicSection sharepointSettings;

	protected InputFormDynamicSection webSettings;

	protected InputFormDynamicSection fileSettings;

	protected InputFormDynamicSection webPathDepthValidator;

	protected InputFormDynamicSection webServerHopsValidator;

	protected InputFormSectionHelpText startAddressSectionHelp;

	protected InputFormLabel sharepointSettingsLabel;

	protected InputFormLabel scheduleLabel;

	protected InputFormLabel contentSourceTypeLabel;

	protected InputFormRadioButton typeSharepointRadioButton;

	protected InputFormRadioButton typeWebRadioButton;

	protected InputFormRadioButton typeFileRadioButton;

	protected InputFormRadioButton typeExchangeRadioButton;

	protected InputFormRadioButton typeBdcRadioButton;

	protected InputFormRadioButton typeNotesRadioButton;

	protected InputFormRadioButton typeExternalRadioButton;

	protected InputFormSection externalConnectorSettingsSection;

	protected InputFormSectionFieldArea spSettingsFieldArea;

	protected InputFormSectionHelpText startCrawlRuleHelpText;

	private ContentSourceType ParseAddType()
	{
		ContentSourceType result = ContentSourceType.SharePoint;
		if (!base.IsPostBack)
		{
			string strA = base.Request.QueryString["addtype"];
			if (string.Compare(strA, ContentSourceType.SharePoint.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				((CheckBox)(object)typeSharepointRadioButton).Checked = true;
				result = ContentSourceType.SharePoint;
			}
			else if (string.Compare(strA, ContentSourceType.Web.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				((CheckBox)(object)typeWebRadioButton).Checked = true;
				result = ContentSourceType.Web;
			}
			else if (string.Compare(strA, ContentSourceType.File.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				((CheckBox)(object)typeFileRadioButton).Checked = true;
				result = ContentSourceType.File;
			}
			else if (string.Compare(strA, ContentSourceType.Exchange.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				((CheckBox)(object)typeExchangeRadioButton).Checked = true;
				result = ContentSourceType.Exchange;
			}
			else if (string.Compare(strA, ContentSourceType.Business.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				((CheckBox)(object)typeBdcRadioButton).Checked = true;
				result = ContentSourceType.Business;
			}
			else if (string.Compare(strA, ContentSourceType.LotusNotes.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				((CheckBox)(object)typeNotesRadioButton).Checked = true;
				result = ContentSourceType.LotusNotes;
			}
			else if (string.Compare(strA, ContentSourceType.CustomRepository.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				((CheckBox)(object)typeExternalRadioButton).Checked = true;
				result = ContentSourceType.CustomRepository;
			}
		}
		return result;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		((ListControl)(object)bdcServiceApplicationProxiesDropDownList).SelectedIndexChanged += base.CreateBdcApplicationList;
	}

	private void Page_PreRender(object sender, EventArgs e)
	{
		((Control)(object)nameTextBox).Focus();
		if (base.IsPostBack)
		{
			if (((CheckBox)(object)typeSharepointRadioButton).Checked)
			{
				((Control)(object)typeSharepointRadioButton).Focus();
			}
			else if (((CheckBox)(object)typeWebRadioButton).Checked)
			{
				((Control)(object)typeWebRadioButton).Focus();
			}
			else if (((CheckBox)(object)typeFileRadioButton).Checked)
			{
				((Control)(object)typeFileRadioButton).Focus();
			}
			else if (((CheckBox)(object)typeExchangeRadioButton).Checked)
			{
				((Control)(object)typeExchangeRadioButton).Focus();
			}
			else if (((CheckBox)(object)typeBdcRadioButton).Checked)
			{
				((Control)(object)typeBdcRadioButton).Focus();
			}
			else if (((CheckBox)(object)typeNotesRadioButton).Checked)
			{
				((Control)(object)typeNotesRadioButton).Focus();
			}
			else if (((CheckBox)(object)typeExternalRadioButton).Checked)
			{
				((Control)(object)typeExternalRadioButton).Focus();
			}
		}
		((WebControl)(object)webSettingsCrawlPageRadioButton).Attributes["onclick"] = "ClickRadioButton('" + ((Control)(object)webSettingsCrawlCustomRadioButton).ClientID + "')";
		((WebControl)(object)webSettingsCrawlSiteRadioButton).Attributes["onclick"] = "ClickRadioButton('" + ((Control)(object)webSettingsCrawlCustomRadioButton).ClientID + "')";
		((WebControl)(object)webSettingsCrawlCustomRadioButton).Attributes["onclick"] = "ClickRadioButton('" + ((Control)(object)webSettingsCrawlCustomRadioButton).ClientID + "')";
		((WebControl)(object)bdcSettingsAllAppsRadioButton).Attributes["onclick"] = "ClickRadioButton('" + ((Control)(object)bdcSettingsSomeAppsRadioButton).ClientID + "')";
		((WebControl)(object)bdcSettingsSomeAppsRadioButton).Attributes["onclick"] = "ClickRadioButton('" + ((Control)(object)bdcSettingsSomeAppsRadioButton).ClientID + "')";
		((WebControl)(object)spContinuousCrawlRadioButton).Attributes["onclick"] = "ShowCrawlScheduleOptions('continuous')";
		((WebControl)(object)spIncrementalCrawlRadioButton).Attributes["onclick"] = "ShowCrawlScheduleOptions('incremental')";
		ContentSourceType proposedContentType = ParseAddType();
		bool flag = true;
		((Control)(object)spSettingsSection).Visible = true;
		((Control)(object)spSettingsHelpArea).Visible = true;
		((Control)(object)spSettingsFieldArea).Visible = true;
		((Control)(object)startAddressSection).Visible = true;
		if (externalConnectorSettingsSection != null)
		{
			((Control)(object)externalConnectorSettingsSection).Visible = false;
		}
		if (((CheckBox)(object)typeBdcRadioButton).Checked || ((CheckBox)(object)typeExternalRadioButton).Checked)
		{
			if (((CheckBox)(object)typeExternalRadioButton).Checked)
			{
				((Control)(object)startAddressSection).Visible = true;
				((Control)(object)spSettingsHelpArea).Visible = false;
				((Control)(object)spSettingsSection).Visible = false;
				((Control)(object)spSettingsFieldArea).Visible = false;
				((Control)(object)externalConnectorSettingsSection).Visible = true;
				((Control)(object)externalConnectorText).Visible = false;
				CreateExternalConnectorList();
				if (((ListControl)(object)externalConnectorAppList).Items.Count == 0)
				{
					((BaseValidator)(object)externalConnectorError).IsValid = false;
					externalConnectorError.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_CustomConnector_NoConnectorRegistered_Error);
				}
			}
			else if (((CheckBox)(object)typeBdcRadioButton).Checked)
			{
				((Control)(object)startAddressSection).Visible = false;
				spSettingsHelpArea.Title = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_BdcCrawlSettings_Text);
				((WebControl)(object)bdcSettingsAllAppsRadioButton).Enabled = false;
				((CheckBox)(object)bdcSettingsAllAppsRadioButton).Checked = false;
				((WebControl)(object)bdcSettingsSomeAppsRadioButton).Enabled = false;
				((CheckBox)(object)bdcSettingsSomeAppsRadioButton).Checked = false;
				CreateBdcServiceApplicationProxyList();
				if (((ListControl)(object)bdcServiceApplicationProxiesDropDownList).Items.Count == 0)
				{
					bdcError.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_NoBdcServiceApplicationProxies_Error);
					((BaseValidator)(object)bdcError).IsValid = false;
					((WebControl)(object)bdcServiceApplicationProxiesDropDownList).Enabled = false;
				}
				else
				{
					bool otherBdc = false;
					bool allApps = false;
					CheckBdcContentSources(out otherBdc, out allApps);
					if (allApps)
					{
						bdcError.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_BdcAllAppsWarning_Text);
					}
					else if (((ListControl)(object)bdcSettingsAppList).Items.Count == 0)
					{
						((CheckBox)(object)bdcSettingsAllAppsRadioButton).Checked = false;
						((WebControl)(object)bdcSettingsAllAppsRadioButton).Enabled = false;
						((Control)(object)bdcAppText).Visible = true;
						bdcAppText.LabelText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_BdcNoAppsWarning_Text);
					}
					else if (otherBdc)
					{
						((Control)(object)bdcAppText).Visible = false;
						bdcAppText.LabelText = "";
						((WebControl)(object)bdcSettingsSomeAppsRadioButton).Enabled = true;
						((CheckBox)(object)bdcSettingsSomeAppsRadioButton).Checked = true;
					}
					else
					{
						((Control)(object)bdcAppText).Visible = false;
						bdcAppText.LabelText = "";
						((WebControl)(object)bdcSettingsAllAppsRadioButton).Enabled = true;
						((CheckBox)(object)bdcSettingsAllAppsRadioButton).Checked = true;
						((WebControl)(object)bdcSettingsSomeAppsRadioButton).Enabled = true;
					}
				}
			}
			else
			{
				((Control)(object)spSettingsSection).Visible = false;
			}
			((CheckBox)(object)typeSharepointRadioButton).AutoPostBack = true;
			((CheckBox)(object)typeWebRadioButton).AutoPostBack = true;
			((CheckBox)(object)typeFileRadioButton).AutoPostBack = true;
			((CheckBox)(object)typeExchangeRadioButton).AutoPostBack = true;
			((CheckBox)(object)typeExternalRadioButton).AutoPostBack = true;
			((CheckBox)(object)typeNotesRadioButton).AutoPostBack = true;
			((WebControl)(object)typeWebRadioButton).Attributes["onclick"] = "";
			((WebControl)(object)typeSharepointRadioButton).Attributes["onclick"] = "";
			((WebControl)(object)typeFileRadioButton).Attributes["onclick"] = "";
			((WebControl)(object)typeExchangeRadioButton).Attributes["onclick"] = "";
			((WebControl)(object)typeExternalRadioButton).Attributes["onclick"] = "";
			((WebControl)(object)typeNotesRadioButton).Attributes["onclick"] = "";
			((Control)(object)startAddressSection).Visible = ((CheckBox)(object)typeExternalRadioButton).Checked;
		}
		else
		{
			spSettingsHelpArea.Title = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_CrawlSettings_Text);
			((CheckBox)(object)typeSharepointRadioButton).AutoPostBack = false;
			((CheckBox)(object)typeWebRadioButton).AutoPostBack = false;
			((CheckBox)(object)typeFileRadioButton).AutoPostBack = false;
			((CheckBox)(object)typeExchangeRadioButton).AutoPostBack = false;
			((WebControl)(object)typeWebRadioButton).Attributes["onclick"] = "ChangeContentSourceType('web')";
			((WebControl)(object)typeSharepointRadioButton).Attributes["onclick"] = "ChangeContentSourceType('sharepoint')";
			((WebControl)(object)typeFileRadioButton).Attributes["onclick"] = "ChangeContentSourceType('file')";
			((WebControl)(object)typeExchangeRadioButton).Attributes["onclick"] = "ChangeContentSourceType('exchange')";
			((Control)(object)startAddressSection).Visible = true;
		}
		PopulatePriorityDropDown();
		priorityDropDown.LabelText = StringResourceManager.GetString(LocStringId.AddContentSource_PrioritySelect_Text);
		RegisterScripts();
		if (base.IsPostBack || !flag)
		{
			return;
		}
		Microsoft.Office.Server.Search.Administration.Content content = new Microsoft.Office.Server.Search.Administration.Content(base.SearchApp);
		if (content.ContentSources.Count >= ContentSourceCollection.Capacity)
		{
			((CheckBox)(object)typeSharepointRadioButton).Checked = true;
			((WebControl)(object)typeSharepointRadioButton).Enabled = false;
			((CheckBox)(object)typeWebRadioButton).Checked = false;
			((WebControl)(object)typeWebRadioButton).Enabled = false;
			((CheckBox)(object)typeFileRadioButton).Checked = false;
			((WebControl)(object)typeFileRadioButton).Enabled = false;
			((CheckBox)(object)typeExchangeRadioButton).Checked = false;
			((WebControl)(object)typeExchangeRadioButton).Enabled = false;
			((CheckBox)(object)typeBdcRadioButton).Checked = false;
			((WebControl)(object)typeBdcRadioButton).Enabled = false;
			((CheckBox)(object)typeNotesRadioButton).Checked = false;
			((WebControl)(object)typeNotesRadioButton).Enabled = false;
			((CheckBox)(object)typeExternalRadioButton).Checked = false;
			((WebControl)(object)typeExternalRadioButton).Enabled = false;
			((WebControl)(object)nameTextBox).Enabled = false;
			((WebControl)(object)contentSourceTypeLabel).Enabled = false;
			((WebControl)(object)startAddressesTextBox).Enabled = false;
			((WebControl)(object)sharepointSettingsLabel).Enabled = false;
			((WebControl)(object)spSettingsCrawlAllRadioButton).Enabled = false;
			((WebControl)(object)spSettingsCrawlSiteRadioButton).Enabled = false;
			((WebControl)(object)spContinuousCrawlRadioButton).Enabled = false;
			((WebControl)(object)spIncrementalCrawlRadioButton).Enabled = false;
			((WebControl)(object)scheduleLabel).Enabled = false;
			((WebControl)(object)scheduleFullDropDown).Enabled = false;
			((WebControl)(object)scheduleIncDropDown).Enabled = false;
			((WebControl)(object)fullCrawlLink).Enabled = false;
			((WebControl)(object)incCrawlLink).Enabled = false;
			string format = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_ContentSourceCapacityReached_Error);
			pageLevelError.ErrorText = string.Format(CultureInfo.CurrentCulture, format, new object[1] { ContentSourceCollection.Capacity });
			return;
		}
		if (((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications).IsEmpty || !content.LotusNotesConfigured)
		{
			((Control)(object)typeNotesRadioButton).Visible = false;
		}
		Hashtable hashtable = new Hashtable();
		ArrayList arrayList = new ArrayList();
		foreach (ContentSource contentSource in content.ContentSources)
		{
			if (contentSource.IncrementalCrawlSchedule != null)
			{
				string description = contentSource.IncrementalCrawlSchedule.Description;
				if (!hashtable.Contains(description))
				{
					hashtable.Add(description, null);
					arrayList.Add(contentSource.IncrementalCrawlSchedule);
				}
			}
			if (contentSource.FullCrawlSchedule != null)
			{
				string description = contentSource.FullCrawlSchedule.Description;
				if (!hashtable.Contains(description))
				{
					hashtable.Add(description, null);
					arrayList.Add(contentSource.FullCrawlSchedule);
				}
			}
		}
		string item = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_NoSchedule_Text);
		((ListControl)(object)scheduleFullDropDown).Items.Add(item);
		((ListControl)(object)scheduleIncDropDown).Items.Add(item);
		if (arrayList.Count > 0)
		{
			for (int i = 0; i < arrayList.Count; i++)
			{
				string description2 = ((Schedule)arrayList[i]).Description;
				((ListControl)(object)scheduleFullDropDown).Items.Add(description2);
				((ListControl)(object)scheduleIncDropDown).Items.Add(description2);
			}
		}
		((CheckBox)(object)spSettingsCrawlAllRadioButton).Checked = true;
		((CheckBox)(object)webSettingsCrawlPageRadioButton).Checked = true;
		((CheckBox)(object)fileSettingsCrawlAllRadioButton).Checked = true;
		((CheckBox)(object)spIncrementalCrawlRadioButton).Checked = true;
		ParseUrlParameters(proposedContentType);
	}

	private void ParseUrlParameters(ContentSourceType proposedContentType)
	{
		if (base.IsPostBack)
		{
			return;
		}
		string text = base.Request.QueryString["addname"];
		if (!string.IsNullOrEmpty(text))
		{
			((TextBox)(object)nameTextBox).Text = text;
		}
		string[] values = base.Request.QueryString.GetValues("addsd");
		if (values != null && values.Length > 0)
		{
			FillStartAddressBox(values);
		}
		switch (proposedContentType)
		{
		case ContentSourceType.SharePoint:
		{
			string strA = base.Request.QueryString["addspbehavior"];
			if (string.Compare(strA, SharePointCrawlBehavior.CrawlSites.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				PopulateSharePointCrawlBehaviorRadioButtons(SharePointCrawlBehavior.CrawlSites);
			}
			else if (string.Compare(strA, SharePointCrawlBehavior.CrawlVirtualServers.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
			{
				PopulateSharePointCrawlBehaviorRadioButtons(SharePointCrawlBehavior.CrawlVirtualServers);
			}
			break;
		}
		case ContentSourceType.Web:
		{
			int result2 = int.MaxValue;
			int result3 = 0;
			if (!int.TryParse(base.Request.QueryString["maxpageenumdepth"], out result2))
			{
				result2 = int.MaxValue;
			}
			if (!int.TryParse(base.Request.QueryString["maxsiteenumdepth"], out result3))
			{
				result3 = 0;
			}
			PopulateWebContentSettings(result2, result3);
			break;
		}
		case ContentSourceType.File:
		{
			bool result5 = true;
			if (!bool.TryParse(base.Request.QueryString["followdir"], out result5))
			{
				result5 = true;
			}
			PopulateFollowDicotriesRadioButtons(result5);
			break;
		}
		case ContentSourceType.Exchange:
		{
			bool result4 = true;
			if (!bool.TryParse(base.Request.QueryString["followdir"], out result4))
			{
				result4 = true;
			}
			PopulateFollowDicotriesRadioButtons(result4);
			break;
		}
		case ContentSourceType.Business:
		{
			bool result = true;
			if (!bool.TryParse(base.Request.QueryString["allbdcapps"], out result))
			{
				result = true;
			}
			if (result && ((WebControl)(object)bdcSettingsAllAppsRadioButton).Enabled)
			{
				((CheckBox)(object)bdcSettingsAllAppsRadioButton).Checked = true;
			}
			break;
		}
		default:
			_ = 6;
			break;
		}
	}

	public void Commit()
	{
		if (!Page.IsValid)
		{
			return;
		}
		ContentSource contentSource = null;
		bool flag = true;
		Microsoft.Office.Server.Search.Administration.Content content = new Microsoft.Office.Server.Search.Administration.Content(base.SearchApp);
		try
		{
			if (((CheckBox)(object)typeSharepointRadioButton).Checked)
			{
				SharePointCrawlBehavior wssCrawlStyle = SharePointCrawlBehavior.CrawlVirtualServers;
				if (((CheckBox)(object)spSettingsCrawlSiteRadioButton).Checked)
				{
					wssCrawlStyle = SharePointCrawlBehavior.CrawlSites;
				}
				contentSource = content.ContentSources.Create(typeof(SharePointContentSource), wssCrawlStyle, ((TextBox)(object)nameTextBox).Text);
				flag = MakeSharepointContentSource((SharePointContentSource)contentSource);
			}
			else if (((CheckBox)(object)typeWebRadioButton).Checked)
			{
				contentSource = content.ContentSources.Create(typeof(WebContentSource), ((TextBox)(object)nameTextBox).Text);
				flag = MakeWebsiteContentSource((WebContentSource)contentSource);
			}
			else if (((CheckBox)(object)typeFileRadioButton).Checked)
			{
				contentSource = content.ContentSources.Create(typeof(FileShareContentSource), ((TextBox)(object)nameTextBox).Text);
				flag = MakeHierarchicalContentSource((FileShareContentSource)contentSource);
			}
			else if (((CheckBox)(object)typeExchangeRadioButton).Checked)
			{
				contentSource = content.ContentSources.Create(typeof(ExchangePublicFolderContentSource), ((TextBox)(object)nameTextBox).Text);
				flag = MakeExchangeContentSource((ExchangePublicFolderContentSource)contentSource);
			}
			else if (((CheckBox)(object)typeBdcRadioButton).Checked)
			{
				contentSource = content.ContentSources.Create(typeof(BusinessDataContentSource), ((TextBox)(object)nameTextBox).Text);
				flag = MakeBdcContentSource((BusinessDataContentSource)contentSource);
			}
			else if (((CheckBox)(object)typeNotesRadioButton).Checked)
			{
				contentSource = content.ContentSources.Create(typeof(LotusNotesContentSource), ((TextBox)(object)nameTextBox).Text);
				flag = MakeHierarchicalContentSource((LotusNotesContentSource)contentSource);
			}
			else
			{
				if (!((CheckBox)(object)typeExternalRadioButton).Checked)
				{
					return;
				}
				contentSource = content.ContentSources.Create(typeof(CustomConnectorContentSource), ((TextBox)(object)nameTextBox).Text);
				flag = MakeExternalConnectorContentSource((CustomConnectorContentSource)contentSource);
			}
		}
		catch (ArgumentException)
		{
			((BaseValidator)(object)contentSourceNameError).IsValid = false;
			contentSourceNameError.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_DuplicateName_Error);
			return;
		}
		catch (COMException ex2)
		{
			((BaseValidator)(object)contentSourceNameError).IsValid = false;
			contentSourceNameError.ErrorMessage = ex2.Message;
			flag = false;
		}
		if (!flag)
		{
			int id = contentSource.Id;
			content = new Microsoft.Office.Server.Search.Administration.Content(base.SearchApp);
			contentSource = content.ContentSources[id];
			contentSource.Delete();
		}
	}

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<script language='javascript'>");
		stringBuilder.Append("\r\n                    function OnLoad()\r\n                    {\r\n                        OnBaseLoad();\r\n                      if (document.getElementById('");
		stringBuilder.Append(((Control)(object)webSettingsCrawlCustomRadioButton).ClientID);
		stringBuilder.Append("') != null) \r\n                \r\n                      {\r\n                        document.getElementById('");
		stringBuilder.Append(((Control)(object)webSettingsCrawlCustomRadioButton).ClientID);
		stringBuilder.Append("').checkboxBindings = \r\n                            ['");
		stringBuilder.Append(((Control)(object)webSettingsPageDepthCheckBox).ClientID);
		stringBuilder.Append("', '");
		stringBuilder.Append(((Control)(object)webSettingsServerHopsCheckBox).ClientID);
		stringBuilder.Append("'];\r\n                      }\r\n\r\n                      if (document.getElementById('");
		stringBuilder.Append(((Control)(object)bdcSettingsSomeAppsRadioButton).ClientID);
		stringBuilder.Append("') != null) \r\n                      {\r\n                        document.getElementById('");
		stringBuilder.Append(((Control)(object)bdcSettingsSomeAppsRadioButton).ClientID);
		stringBuilder.Append("').checkboxBindings = \r\n                            [");
		for (int i = 0; i < ((ListControl)(object)bdcSettingsAppList).Items.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append("'");
			stringBuilder.Append(((Control)(object)bdcSettingsAppList).ClientID);
			stringBuilder.Append("_");
			stringBuilder.Append(i.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append("'");
		}
		stringBuilder.Append("];\r\n                      }\r\n                      if (document.getElementById('");
		stringBuilder.Append(((Control)(object)webSettingsPageDepthCheckBox).ClientID);
		stringBuilder.Append("') != null) \r\n                      {\r\n                        document.getElementById('");
		stringBuilder.Append(((Control)(object)webSettingsPageDepthCheckBox).ClientID);
		stringBuilder.Append("').textboxBinding = '");
		stringBuilder.Append(((Control)(object)webSettingsPageDepthTextBox).ClientID);
		stringBuilder.Append("';\r\n                      }\r\n                      if (document.getElementById('");
		stringBuilder.Append(((Control)(object)webSettingsServerHopsCheckBox).ClientID);
		stringBuilder.Append("') != null) \r\n                      {\r\n                        document.getElementById('");
		stringBuilder.Append(((Control)(object)webSettingsServerHopsCheckBox).ClientID);
		stringBuilder.Append("').textboxBinding = '");
		stringBuilder.Append(((Control)(object)webSettingsServerHopsTextBox).ClientID);
		stringBuilder.Append("'; } ");
		stringBuilder.Append("            \r\n                        // reset all the radiobuttons w/ bound controls\r\n                        ClickRadioButton('");
		stringBuilder.Append(((Control)(object)webSettingsCrawlCustomRadioButton).ClientID);
		stringBuilder.Append("', true);\r\n                        ClickRadioButton('");
		stringBuilder.Append(((Control)(object)bdcSettingsSomeAppsRadioButton).ClientID);
		stringBuilder.Append("', true);\r\n                        \r\n                        // show the correct section\r\n                        ChangeContentSourceType('');\r\n                        \r\n                        // initialize the schedule stuff\r\n                        InitializeDropdown('");
		stringBuilder.Append(((Control)(object)scheduleFullDropDown).ClientID);
		stringBuilder.Append("', 'full');\r\n                        InitializeDropdown('");
		stringBuilder.Append(((Control)(object)scheduleIncDropDown).ClientID);
		stringBuilder.Append("', 'inc');\r\n                        ChangeScheduleDropDown(document.getElementById('");
		stringBuilder.Append(((Control)(object)scheduleFullDropDown).ClientID);
		stringBuilder.Append("'), 'full');\r\n                        ChangeScheduleDropDown(document.getElementById('");
		stringBuilder.Append(((Control)(object)scheduleIncDropDown).ClientID);
		stringBuilder.Append("'), 'inc');\r\n                    }\r\n\r\n                    // append an onload event handler\r\n                    if (_spBodyOnLoadFunctionNames == null)\r\n                    { \r\n                        _spBodyOnLoadFunctionNames = new Array();\r\n                    }\r\n                    _spBodyOnLoadFunctionNames.push('OnLoad');\r\n                    ");
		stringBuilder.Append("\r\n                    function ChangeContentSourceType(type)\r\n                    {\r\n                        // if the section name doesn't exist, figure it out\r\n                        if(type == '')\r\n                        {\r\n                            if(document.getElementById('");
		stringBuilder.Append(((Control)(object)typeSharepointRadioButton).ClientID);
		stringBuilder.Append("').checked)\r\n                            {\r\n                                type = 'sharepoint';\r\n                            }\r\n                            else if(document.getElementById('");
		stringBuilder.Append(((Control)(object)typeWebRadioButton).ClientID);
		stringBuilder.Append("').checked)\r\n                            {\r\n                                type = 'web';\r\n                            }\r\n                            else if(document.getElementById('");
		stringBuilder.Append(((Control)(object)typeFileRadioButton).ClientID);
		stringBuilder.Append("').checked)\r\n                            {\r\n                                type = 'file';\r\n                            }\r\n                            else if(document.getElementById('");
		stringBuilder.Append(((Control)(object)typeExchangeRadioButton).ClientID);
		stringBuilder.Append("').checked)\r\n                            {\r\n                                type = 'exchange';\r\n                            }\r\n                            else if(document.getElementById('");
		stringBuilder.Append(((Control)(object)typeBdcRadioButton).ClientID);
		stringBuilder.Append("') && document.getElementById('");
		stringBuilder.Append(((Control)(object)typeBdcRadioButton).ClientID);
		stringBuilder.Append("').checked)\r\n                            {\r\n                                type = 'bdc';\r\n                            }\r\n                            else if(document.getElementById('");
		stringBuilder.Append(((Control)(object)typeNotesRadioButton).ClientID);
		stringBuilder.Append("') && document.getElementById('");
		stringBuilder.Append(((Control)(object)typeNotesRadioButton).ClientID);
		stringBuilder.Append("').checked)\r\n                            {\r\n                                type = 'notes';\r\n                            }\r\n                            else if(document.getElementById('");
		stringBuilder.Append(((Control)(object)typeExternalRadioButton).ClientID);
		stringBuilder.Append("') && document.getElementById('");
		stringBuilder.Append(((Control)(object)typeExternalRadioButton).ClientID);
		stringBuilder.Append("').checked)\r\n                            {\r\n                                type = 'external';\r\n                            }\r\n                        }\r\n                        else\r\n                        {\r\n                            // reset all the settings controls\r\n                            ResetSettings();\r\n                        }\r\n                        \r\n                        if(type == 'sharepoint')\r\n                        {\r\n                            document.getElementById('crawlSettingsInductiveText').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_SharepointSettingsHelp_Text)));
		stringBuilder.Append("<br/><br/>");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_SharepointSettingsCautionHelp_Text)));
		stringBuilder.Append("';\r\n                            if(document.getElementById('startAddressesExampleLabel'))\r\n                                document.getElementById('startAddressesExampleLabel').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SharepointURL_AddressExample_Text)));
		stringBuilder.Append("';\r\n                            if(document.getElementById('startAddressSectionHelp'))\r\n                                document.getElementById('startAddressSectionHelp').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_SpStartAddressesHelp_Text)));
		stringBuilder.Append("';\r\n                            ShowPageSection('sharepointSettings');\r\n                        }\r\n                        else if(type == 'web')\r\n                        {\r\n                            document.getElementById('crawlSettingsInductiveText').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_WebSettingsHelp_Text)));
		stringBuilder.Append("';\r\n                            if(document.getElementById('startAddressesExampleLabel'))\r\n                                document.getElementById('startAddressesExampleLabel').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.WebURL_AddressExample_Text)));
		stringBuilder.Append("';\r\n                            if(document.getElementById('startAddressSectionHelp'))\r\n                                document.getElementById('startAddressSectionHelp').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_WebStartAddressesHelp_Text)));
		stringBuilder.Append("';\r\n                            ShowPageSection('webSettings');\r\n                        }\r\n                        else if(type == 'file')\r\n                        {\r\n                            document.getElementById('crawlSettingsInductiveText').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_FileSettingsHelp_Text)));
		stringBuilder.Append("';\r\n                            if(document.getElementById('startAddressesExampleLabel'))\r\n                                document.getElementById('startAddressesExampleLabel').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.FileURL_AddressExample_Text)));
		stringBuilder.Append("';\r\n                            if(document.getElementById('startAddressSectionHelp'))\r\n                                document.getElementById('startAddressSectionHelp').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_FileStartAddressesHelp_Text)));
		stringBuilder.Append("';\r\n                            ShowPageSection('fileSettings');\r\n                        }\r\n                        else if(type == 'exchange')\r\n                        {\r\n                            document.getElementById('crawlSettingsInductiveText').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_FileSettingsHelp_Text)));
		stringBuilder.Append("';\r\n                            if(document.getElementById('startAddressesExampleLabel'))\r\n                                document.getElementById('startAddressesExampleLabel').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Exch2kURL_AddressExample_Text)));
		stringBuilder.Append("';\r\n                            if(document.getElementById('startAddressSectionHelp'))\r\n                                document.getElementById('startAddressSectionHelp').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_ExchStartAddressesHelp_Text)));
		stringBuilder.Append("';\r\n                            ShowPageSection('fileSettings');\r\n                        }\r\n                        else if(type == 'bdc')\r\n                        {\r\n                            document.getElementById('crawlSettingsInductiveText_main').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_BdcSettingsMainHelp_Text)));
		stringBuilder.Append("';\r\n                            document.getElementById('crawlSettingsInductiveText').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_BdcSettingsHelp_Text)));
		stringBuilder.Append("';\r\n                            ShowPageSection('bdcSettings');\r\n                        }\r\n                        else if(type == 'notes')\r\n                        {\r\n                            document.getElementById('crawlSettingsInductiveText').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_FileSettingsHelp_Text)));
		stringBuilder.Append("';\r\n                            if(document.getElementById('startAddressesExampleLabel'))\r\n                                document.getElementById('startAddressesExampleLabel').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.LotusNotesURL_AddressExample_Text)));
		stringBuilder.Append("';\r\n                            if(document.getElementById('startAddressSectionHelp'))\r\n                                document.getElementById('startAddressSectionHelp').innerHTML = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_LotusNotesStartAddressesHelp_Text)));
		stringBuilder.Append("';\r\n                            ShowPageSection('fileSettings');\r\n                        }\r\n                        else if(type == 'external')\r\n                        {\r\n                            //do nothing\r\n                        }\r\n                        else\r\n                        {\r\n                            alert('ChangeContentSourceType - Invalid content source type!');\r\n                        }\r\n                    }");
		stringBuilder.Append("\r\n                    function ShowPageSection(sectionName)\r\n                    {   \r\n                        if (document.getElementById('sharepointSettings') == null )\r\n                            return;\r\n                        \r\n                        // hide all the sections\r\n                        document.getElementById('sharepointSettings').style.display = 'none';\r\n                        document.getElementById('webSettings').style.display = 'none';\r\n                        document.getElementById('fileSettings').style.display = 'none';\r\n                        document.getElementById('bdcSettings').style.display = 'none';\r\n                        // show the section in question\r\n                        document.getElementById(sectionName).style.display = 'block';\r\n\r\n                        ShowCrawlOptions(sectionName);\r\n                    }\r\n\r\n                    function ShowCrawlOptions(sectionName)\r\n                    {\r\n                        if (document.getElementById('sharepointSettings') == null )\r\n                            return;\r\n                    var continuousCrawlHelpText = '");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_ContinuousCrawlScheduleHelp_Text)));
		stringBuilder.Append("';\r\n\r\n                        if(sectionName == 'sharepointSettings')\r\n                        {\r\n                            document.getElementById('spCrawlScheduleOptions').style.display = 'block';\r\n                            document.getElementById('continuousCrawlScheduleHelp').innerHTML = continuousCrawlHelpText;\r\n                        }\r\n                        else\r\n                        {\r\n                            document.getElementById('spCrawlScheduleOptions').style.display = 'none';\r\n                            document.getElementById('continuousCrawlScheduleHelp').innerHTML = '';\r\n                        }\r\n                    }\r\n\r\n                    function HideAllSettingsSection(sectionName)\r\n                    {   \r\n                        if (document.getElementById('sharepointSettings') == null )\r\n                            return;\r\n                            \r\n                        // hide all the sections\r\n                        document.getElementById('sharepointSettings').style.display = 'none';\r\n                        document.getElementById('webSettings').style.display = 'none';\r\n                        document.getElementById('fileSettings').style.display = 'none';\r\n                        document.getElementById('bdcSettings').style.display = 'none';\r\n                        document.getElementById('crawlSettingsInductiveText').innerHTML = '';\r\n                        document.getElementById('startAddressSectionHelp').innerHTML = '';\r\n                        document.getElementById('crawlSettingsInductiveText_main').innerHTML = '';\r\n                    }");
		stringBuilder.Append("\r\n                    function ResetSettings()\r\n                    {       \r\n                        if (null == document.getElementById('");
		stringBuilder.Append(((Control)(object)spSettingsCrawlAllRadioButton).ClientID);
		stringBuilder.Append("'))\r\n                            return;\r\n                    \r\n                        // reset the radio buttons\r\n                        document.getElementById('");
		stringBuilder.Append(((Control)(object)spSettingsCrawlAllRadioButton).ClientID);
		stringBuilder.Append("').checked = true;\r\n                        document.getElementById('");
		stringBuilder.Append(((Control)(object)webSettingsCrawlSiteRadioButton).ClientID);
		stringBuilder.Append("').checked = true;\r\n                        document.getElementById('");
		stringBuilder.Append(((Control)(object)fileSettingsCrawlAllRadioButton).ClientID);
		stringBuilder.Append("').checked = true;\r\n                        document.getElementById('");
		stringBuilder.Append(((Control)(object)bdcSettingsAllAppsRadioButton).ClientID);
		stringBuilder.Append("').checked = true;\r\n                        \r\n                        // reset all the radiobuttons w/ bound controls\r\n                        ClickRadioButton('");
		stringBuilder.Append(((Control)(object)webSettingsCrawlCustomRadioButton).ClientID);
		stringBuilder.Append("');\r\n                        \r\n                        // hide the error messages\r\n                        HideSettingsValidators();\r\n                    }");
		stringBuilder.Append("\r\n                    function HideSettingsValidators()\r\n                    {                        \r\n                        if (null == document.getElementById('webPathDepthValidator'))\r\n                            return;\r\n                            \r\n                        document.getElementById('webPathDepthValidator').style.display = 'none';\r\n                        document.getElementById('webServerHopsValidator').style.display = 'none';\r\n                    }\r\n                </script>\r\n            ");
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "__AddContentSourceScripts__", stringBuilder.ToString());
		RegisterBaseScripts();
	}

	protected void WebPageDepthValidation(object source, ServerValidateEventArgs args)
	{
		args.IsValid = true;
		if (!((CheckBox)(object)typeWebRadioButton).Checked || !((CheckBox)(object)webSettingsCrawlCustomRadioButton).Checked || !((CheckBox)(object)webSettingsPageDepthCheckBox).Checked)
		{
			return;
		}
		if (string.IsNullOrEmpty(((TextBox)(object)webSettingsPageDepthTextBox).Text))
		{
			args.IsValid = false;
			return;
		}
		int result = 0;
		if (((TextBox)(object)webSettingsPageDepthTextBox).Text.Length > 10)
		{
			args.IsValid = false;
		}
		else if (!int.TryParse(((TextBox)(object)webSettingsPageDepthTextBox).Text, out result) || result < 0 || result >= int.MaxValue)
		{
			args.IsValid = false;
		}
	}

	protected void WebServerHopsValidation(object source, ServerValidateEventArgs args)
	{
		args.IsValid = true;
		if (!((CheckBox)(object)typeWebRadioButton).Checked || !((CheckBox)(object)webSettingsCrawlCustomRadioButton).Checked || !((CheckBox)(object)webSettingsServerHopsCheckBox).Checked)
		{
			return;
		}
		if (string.IsNullOrEmpty(((TextBox)(object)webSettingsServerHopsTextBox).Text))
		{
			args.IsValid = false;
			return;
		}
		int result = 0;
		if (((TextBox)(object)webSettingsServerHopsTextBox).Text.Length > 10)
		{
			args.IsValid = false;
		}
		else if (!int.TryParse(((TextBox)(object)webSettingsServerHopsTextBox).Text, out result) || result < 0 || result >= int.MaxValue)
		{
			args.IsValid = false;
		}
	}
}
