using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditContentSource : ManageContentSource
{
	private const string ReturnSelectionPage = "ReturnSelectionPage";

	protected LabelLoc typeDetailsLabel;

	protected LabelLoc statusDetailsLabel;

	protected LabelLoc continuousCrawlStatusLabel;

	protected LabelLoc lastCrawlTypeLabel;

	protected LabelLoc lastCrawlBeganLabel;

	protected LabelLoc lastCrawlCompletedLabel;

	protected LabelLoc lastCrawlDurationLabel;

	protected HyperLink ViewCrawlHistoryLink;

	protected InputFormLabel startAddressesExampleLabel;

	protected InputFormCustomValidator valStartAddresses;

	protected InputFormSection spSettingsSection;

	protected InputFormSection webSettingsSection;

	protected InputFormSection fileSettingsSection;

	protected InputFormSection o12BdcSettingsSection;

	protected InputFormSection bdcSettingsSection;

	protected InputFormSection externalConnectorSettingsSection;

	protected InputFormDynamicSection spCrawlScheduleOptions;

	protected Repeater Diagnostics;

	protected Repeater CrawlContent;

	protected Repeater QueriesAndResults;

	protected HtmlAnchor S2LeftNav_CentralAdmin;

	protected HtmlAnchor S2LeftNav_Searchfarmdashboard;

	protected HtmlAnchor S2LeftNav_Dashboard;

	protected HtmlGenericControl S2LeftNav_Searchfarmdashboard_Item;

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		((ListControl)(object)bdcServiceApplicationProxiesDropDownList).SelectedIndexChanged += base.CreateBdcApplicationList;
	}

	private void Page_PreRender(object sender, EventArgs e)
	{
		//IL_0e5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e62: Expected O, but got Unknown
		S2LeftNav_CentralAdmin.HRef = SearchAdminPageBase.CentralAdministrationUrl;
		S2LeftNav_Searchfarmdashboard.HRef = SearchAdminPageBase.CentralAdministrationUrl + "searchfarmdashboard.aspx";
		S2LeftNav_Dashboard.HRef = $"/searchadministration.aspx?appid={base.SearchApplicationId.ToString()}";
		Diagnostics.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Diagnostics", base.SearchApplicationId, base.IsReadOnlyMode);
		CrawlContent.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("CrawlContent", base.SearchApplicationId, base.IsReadOnlyMode);
		QueriesAndResults.ItemTemplate = new SearchAdminNavSubListCategoryItemTemplate("Queries", base.SearchApplicationId, base.IsReadOnlyMode);
		Diagnostics.DataBind();
		CrawlContent.DataBind();
		QueriesAndResults.DataBind();
		if (base.IsReadOnlyMode)
		{
			CrawlContent.HeaderTemplate = null;
			CrawlContent.FooterTemplate = null;
			QueriesAndResults.HeaderTemplate = null;
			QueriesAndResults.FooterTemplate = null;
		}
		S2LeftNav_Searchfarmdashboard_Item.Visible = !base.IsReadOnlyMode;
		string text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditContentSource_PageTitle_Text)), new object[1] { ((SPPersistedObject)base.CurrentSearchApplication).Name }));
		pageTitle.Text = text;
		pageHeader.Text = text;
		((WebControl)(object)webSettingsCrawlPageRadioButton).Attributes["onclick"] = "ClickRadioButton('" + ((Control)(object)webSettingsCrawlCustomRadioButton).ClientID + "')";
		((WebControl)(object)webSettingsCrawlSiteRadioButton).Attributes["onclick"] = "ClickRadioButton('" + ((Control)(object)webSettingsCrawlCustomRadioButton).ClientID + "')";
		((WebControl)(object)webSettingsCrawlCustomRadioButton).Attributes["onclick"] = "ClickRadioButton('" + ((Control)(object)webSettingsCrawlCustomRadioButton).ClientID + "')";
		((WebControl)(object)bdcSettingsAllAppsRadioButton).Attributes["onclick"] = "ClickRadioButton('" + ((Control)(object)bdcSettingsSomeAppsRadioButton).ClientID + "')";
		((WebControl)(object)bdcSettingsSomeAppsRadioButton).Attributes["onclick"] = "ClickRadioButton('" + ((Control)(object)bdcSettingsSomeAppsRadioButton).ClientID + "')";
		RegisterScripts();
		int id;
		try
		{
			id = int.Parse(((Page)(object)this).Request.QueryString["cid"], NumberFormatInfo.CurrentInfo);
		}
		catch
		{
			string format = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditContentSource_InvalidContentSourceId_Error);
			pageLevelError.EncodedErrorText = string.Format(CultureInfo.CurrentCulture, format, new object[1] { FormatPageUrlWithSSAId("listcontentsources.aspx") });
			DisableAllControls();
			return;
		}
		Microsoft.Office.Server.Search.Administration.Content content = new Microsoft.Office.Server.Search.Administration.Content(base.CurrentSearchApplication);
		ContentSource contentSource = null;
		try
		{
			contentSource = content.ContentSources[id];
		}
		catch (UpdatedConcurrencyException)
		{
			content = new Microsoft.Office.Server.Search.Administration.Content(base.CurrentSearchApplication);
			try
			{
				contentSource = content.ContentSources[id];
			}
			catch
			{
				string format2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditContentSource_InvalidContentSourceId_Error);
				pageLevelError.EncodedErrorText = string.Format(CultureInfo.CurrentCulture, format2, new object[1] { FormatPageUrlWithSSAId("listcontentsources.aspx") });
				DisableAllControls();
				return;
			}
		}
		catch
		{
			string format3 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditContentSource_InvalidContentSourceId_Error);
			pageLevelError.EncodedErrorText = string.Format(CultureInfo.CurrentCulture, format3, new object[1] { FormatPageUrlWithSSAId("listcontentsources.aspx") });
			DisableAllControls();
			return;
		}
		PopulatePriorityDropDown(contentSource);
		priorityDropDown.LabelText = StringResourceManager.GetString(LocStringId.AddContentSource_PrioritySelect_Text);
		if (((Page)(object)this).IsPostBack && !(contentSource is BusinessDataContentSource))
		{
			return;
		}
		((Control)(object)continuousCrawlScheduleHelp).Visible = false;
		((Control)(object)scheduleIncDropDown).Visible = true;
		string text2 = "";
		if (contentSource is SharePointContentSource)
		{
			((Control)(object)spSettingsSection).Visible = true;
			((Control)(object)spCrawlScheduleOptions).Visible = true;
			((Control)(object)continuousCrawlScheduleHelp).Visible = true;
			startAddressesExampleLabel.IndentedText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SharepointURL_AddressExample_Text);
			text2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentSource_TypeSharepoint_Text);
			SharePointContentSource sharePointContentSource = contentSource as SharePointContentSource;
			PopulateSharePointCrawlBehaviorRadioButtons(sharePointContentSource.SharePointCrawlBehavior);
			((WebControl)(object)spSettingsCrawlSiteRadioButton).Enabled = false;
			((WebControl)(object)spSettingsCrawlAllRadioButton).Enabled = false;
			PopulateContinuousCrawlSettings(sharePointContentSource.EnableContinuousCrawls);
		}
		else if (contentSource is WebContentSource)
		{
			((Control)(object)webSettingsSection).Visible = true;
			startAddressesExampleLabel.IndentedText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.WebURL_AddressExample_Text);
			text2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentSource_TypeWebSite_Text);
			WebContentSource webContentSource = contentSource as WebContentSource;
			PopulateWebContentSettings(webContentSource.MaxPageEnumerationDepth, webContentSource.MaxSiteEnumerationDepth);
		}
		else if (contentSource is FileShareContentSource)
		{
			((Control)(object)fileSettingsSection).Visible = true;
			startAddressesExampleLabel.IndentedText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.FileURL_AddressExample_Text);
			text2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentSource_TypeFileShare_Text);
			FileShareContentSource fileShareContentSource = contentSource as FileShareContentSource;
			PopulateFollowDicotriesRadioButtons(fileShareContentSource.FollowDirectories);
		}
		else if (contentSource is ExchangePublicFolderContentSource)
		{
			((Control)(object)fileSettingsSection).Visible = true;
			startAddressesExampleLabel.IndentedText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.Exch2kURL_AddressExample_Text);
			text2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentSource_TypeExchange_Text);
			ExchangePublicFolderContentSource exchangePublicFolderContentSource = contentSource as ExchangePublicFolderContentSource;
			PopulateFollowDicotriesRadioButtons(exchangePublicFolderContentSource.FollowDirectories);
			int num = 0;
			string[] array = new string[contentSource.StartAddresses.Count];
			foreach (Uri startAddress3 in contentSource.StartAddresses)
			{
				array[num++] = ExchangePublicFolderContentSource.GetOriginalExchangeStartAddress(startAddress3);
			}
			FillStartAddressBox(array);
		}
		else if (contentSource is LotusNotesContentSource)
		{
			((Control)(object)fileSettingsSection).Visible = true;
			startAddressesExampleLabel.IndentedText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.LotusNotesURL_AddressExample_Text);
			text2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentSource_TypeLotusNotes_Text);
			LotusNotesContentSource lotusNotesContentSource = contentSource as LotusNotesContentSource;
			PopulateFollowDicotriesRadioButtons(lotusNotesContentSource.FollowDirectories);
		}
		else if (contentSource is O12BusinessDataContentSource)
		{
			((Control)(object)o12BdcSettingsSection).Visible = true;
			try
			{
				CreateO12BdcApplicationList(contentSource);
				((WebControl)(object)o12BdcSettingsAllAppsRadioButton).Enabled = false;
				((WebControl)(object)o12BdcSettingsSomeAppsRadioButton).Enabled = false;
				((CheckBox)(object)o12BdcSettingsAllAppsRadioButton).Checked = false;
				((CheckBox)(object)o12BdcSettingsSomeAppsRadioButton).Checked = false;
				bool flag = false;
				Hashtable hashtable = new Hashtable();
				string text3 = string.Empty;
				foreach (Uri startAddress4 in contentSource.StartAddresses)
				{
					string searchAppName = string.Empty;
					string bdcAppName = string.Empty;
					_ = Guid.Empty;
					O12BusinessDataContentSource.ParseStartAddress(startAddress4, out searchAppName, out bdcAppName);
					if (string.IsNullOrEmpty(text3))
					{
						text3 = searchAppName;
					}
					else if (!string.Equals(text3, searchAppName, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					if (string.IsNullOrEmpty(bdcAppName))
					{
						((CheckBox)(object)o12BdcSettingsAllAppsRadioButton).Checked = true;
						((WebControl)(object)o12BdcSettingsAllAppsRadioButton).Enabled = true;
						foreach (ListItem item2 in ((ListControl)(object)o12BdcSettingsAppList).Items)
						{
							item2.Enabled = false;
						}
						flag = true;
						break;
					}
					hashtable.Add(bdcAppName, bdcAppName);
				}
				if (!flag)
				{
					((CheckBox)(object)o12BdcSettingsSomeAppsRadioButton).Checked = true;
					((WebControl)(object)o12BdcSettingsSomeAppsRadioButton).Enabled = true;
					if (((ListControl)(object)o12BdcSettingsAppList).Items.Count > 0)
					{
						int num2 = 0;
						foreach (ListItem item3 in ((ListControl)(object)o12BdcSettingsAppList).Items)
						{
							if (hashtable.Contains(SPHttpUtility.HtmlDecode(item3.Value)))
							{
								item3.Selected = true;
								num2++;
								if (num2 >= hashtable.Count)
								{
									break;
								}
							}
						}
					}
					else
					{
						((Control)(object)o12BdcAppText).Visible = true;
						o12BdcAppText.LabelText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_BdcNoAppsWarning_Text);
					}
				}
			}
			catch (Exception ex2)
			{
				o12BdcError.ErrorMessage = ex2.Message;
				((BaseValidator)(object)o12BdcError).IsValid = false;
			}
			text2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentSource_TypeBdc_Text);
			((Control)(object)startAddressSection).Visible = false;
		}
		else if (contentSource is BusinessDataContentSource)
		{
			((Control)(object)bdcSettingsSection).Visible = true;
			try
			{
				CreateBdcServiceApplicationProxyList();
				((WebControl)(object)bdcServiceApplicationProxiesDropDownList).Enabled = true;
				((WebControl)(object)bdcSettingsAllAppsRadioButton).Enabled = false;
				((WebControl)(object)bdcSettingsSomeAppsRadioButton).Enabled = false;
				((CheckBox)(object)bdcSettingsAllAppsRadioButton).Checked = false;
				((CheckBox)(object)bdcSettingsSomeAppsRadioButton).Checked = false;
				bool flag2 = false;
				Hashtable hashtable2 = new Hashtable();
				ArrayList arrayList = new ArrayList();
				string text4 = string.Empty;
				foreach (Uri startAddress5 in contentSource.StartAddresses)
				{
					string bdcAppName2 = string.Empty;
					string lobSystemName = string.Empty;
					string lobSystemInstanceName = string.Empty;
					Guid partitionId = Guid.Empty;
					try
					{
						BusinessDataContentSource.ParseStartAddress(startAddress5, out bdcAppName2, out lobSystemName, out lobSystemInstanceName, out partitionId);
						if (string.IsNullOrEmpty(text4))
						{
							text4 = bdcAppName2;
							if (!((Page)(object)this).IsPostBack && !string.Equals(((ListControl)(object)bdcServiceApplicationProxiesDropDownList).SelectedItem.Value, text4, StringComparison.Ordinal))
							{
								for (int i = 0; i < ((ListControl)(object)bdcServiceApplicationProxiesDropDownList).Items.Count; i++)
								{
									ListItem listItem3 = ((ListControl)(object)bdcServiceApplicationProxiesDropDownList).Items[i];
									if (string.Equals(listItem3.Value, text4, StringComparison.Ordinal))
									{
										((ListControl)(object)bdcServiceApplicationProxiesDropDownList).SelectedIndex = i;
										CreateBdcApplicationList(this, null);
										break;
									}
								}
							}
						}
					}
					catch (MetadataObjectNotFoundException)
					{
						arrayList.Add(startAddress5);
						continue;
					}
					if (string.IsNullOrEmpty(lobSystemInstanceName))
					{
						((CheckBox)(object)bdcSettingsAllAppsRadioButton).Checked = true;
						((WebControl)(object)bdcSettingsAllAppsRadioButton).Enabled = true;
						foreach (ListItem item4 in ((ListControl)(object)bdcSettingsAppList).Items)
						{
							item4.Enabled = false;
						}
						flag2 = true;
						break;
					}
					hashtable2.Add(startAddress5.OriginalString.ToLowerInvariant(), lobSystemInstanceName);
				}
				if (!flag2)
				{
					((CheckBox)(object)bdcSettingsSomeAppsRadioButton).Checked = true;
					((WebControl)(object)bdcSettingsSomeAppsRadioButton).Enabled = true;
					if (((ListControl)(object)bdcSettingsAppList).Items.Count > 0)
					{
						int num3 = 0;
						foreach (ListItem item5 in ((ListControl)(object)bdcSettingsAppList).Items)
						{
							if (hashtable2.Contains(SPHttpUtility.HtmlDecode(item5.Value).ToLowerInvariant()))
							{
								item5.Selected = true;
								num3++;
								if (num3 >= hashtable2.Count)
								{
									break;
								}
							}
						}
					}
					else
					{
						((Control)(object)bdcAppText).Visible = true;
						bdcAppText.LabelText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_BdcNoAppsWarning_Text);
					}
				}
				foreach (Uri item6 in arrayList)
				{
					contentSource.StartAddresses.Remove(item6);
				}
			}
			catch (Exception ex4)
			{
				bdcError.ErrorMessage = ex4.Message;
				((BaseValidator)(object)bdcError).IsValid = false;
				((WebControl)(object)bdcServiceApplicationProxiesDropDownList).Enabled = false;
			}
			text2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.ContentSource_TypeBdc_Text);
			((Control)(object)startAddressSection).Visible = false;
		}
		else
		{
			if (!(contentSource is CustomConnectorContentSource))
			{
				if (contentSource is CustomContentSource)
				{
					pageLevelError.ErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditContentSource_CustomContentSource_Error);
				}
				return;
			}
			((Control)(object)externalConnectorSettingsSection).Visible = true;
			string value = null;
			string[] array2 = new string[contentSource.StartAddresses.Count];
			int num4 = 0;
			foreach (Uri startAddress6 in contentSource.StartAddresses)
			{
				string scheme = startAddress6.Scheme;
				IDictionary<string, string> registeredConnectorsInfo = CustomConnectorContentSource.GetRegisteredConnectorsInfo(base.CurrentSearchApplication);
				if (!registeredConnectorsInfo.TryGetValue(scheme, out value))
				{
					((Control)(object)externalConnectorText).Visible = false;
					externalConnectorError.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_CustomConnectorUnabletToRetrieve_Error);
					((BaseValidator)(object)externalConnectorError).IsValid = false;
					pageLevelError.ErrorText = externalConnectorError.ErrorMessage;
					((WebControl)(object)cmdOK).Enabled = false;
					return;
				}
				array2[num4++] = startAddress6.ToString();
			}
			FillStartAddressBox(array2);
			CreateExternalConnectorList(value);
			if (((ListControl)(object)externalConnectorAppList).Items.Count == 0 || ((ListControl)(object)externalConnectorAppList).SelectedItem == null)
			{
				((Control)(object)externalConnectorText).Visible = false;
				externalConnectorError.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_CustomConnectorUndeployed_Error);
				((BaseValidator)(object)externalConnectorError).IsValid = false;
				pageLevelError.ErrorText = externalConnectorError.ErrorMessage;
				((WebControl)(object)cmdOK).Enabled = false;
			}
			((WebControl)(object)externalConnectorAppList).Enabled = false;
			text2 = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_TypeCustomConnectorRadio_Label);
		}
		((TextBox)(object)nameTextBox).Text = contentSource.Name;
		string text5 = SPHttpUtility.NoEncode(SearchAdminUtils.GetLocCrawlStatus(contentSource.CrawlStatus, base.CurrentSearchApplication));
		string text6 = SPHttpUtility.NoEncode(SearchAdminUtils.GetLocContinuousCrawlStatus(contentSource.ContinuousCrawlStatus, base.CurrentSearchApplication));
		((Label)(object)statusDetailsLabel).Text = text5;
		((Label)(object)continuousCrawlStatusLabel).Text = text6;
		((Label)(object)typeDetailsLabel).Text = SPHttpUtility.NoEncode(text2);
		SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
		DateOptions val = new DateOptions(web.Locale.LCID.ToString(CultureInfo.InvariantCulture), (SPCalendarType)web.RegionalSettings.CalendarType, (string)null, (string)null, (string)null, (string)null, (string)null);
		string text7 = (web.RegionalSettings.Time24 ? val.TimePattern24Hour : val.TimePattern12Hour);
		CrawlLog crawlLog = new CrawlLog(base.CurrentSearchApplication);
		crawlLog.TimeZone = GetTimeZone();
		DataTable recentCrawlsForContentSource = crawlLog.GetRecentCrawlsForContentSource(new List<int> { contentSource.Id }, 1);
		int count = recentCrawlsForContentSource.Rows.Count;
		if (count > 0)
		{
			DataRow dataRow = recentCrawlsForContentSource.Rows[0];
			DateTime dateTime = DateTime.MinValue;
			if (DBNull.Value != dataRow["StartTime"] && dataRow["StartTime"] != null)
			{
				dateTime = (DateTime)dataRow["StartTime"];
			}
			DateTime dateTime2 = GetTimeZone().UTCToLocalTime(dateTime);
			int num5 = (int)dataRow["CrawlType"];
			int num6 = num5;
			if (num6 == 1)
			{
				((Label)(object)lastCrawlTypeLabel).Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditContentSource_FullCrawl_Text);
			}
			else
			{
				((Label)(object)lastCrawlTypeLabel).Text = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditContentSource_IncrementalCrawl_Text);
			}
			if (contentSource.CrawlStarted.Year > 2000)
			{
				((Label)(object)lastCrawlBeganLabel).Text = SPHttpUtility.NoEncode(dateTime2.ToShortDateString() + " " + dateTime2.ToString(text7, CultureInfo.InvariantCulture));
			}
			else
			{
				((Label)(object)lastCrawlBeganLabel).Text = SPHttpUtility.NoEncode(Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_DetailsLastCrawledNever_Text));
			}
			if (DBNull.Value == dataRow["EndTime"])
			{
				ULS.SendTraceTag(1684891702u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "EditContentSources page for {2} start time from OM: '{0}' and CrawHistory table UTC:'{1}' - local:'{3}'.", SearchAdminUtils.FormatDateTime(contentSource.CrawlStarted), SearchAdminUtils.FormatDateTime(dateTime), contentSource.Name + "(Id:" + contentSource.Id + ")", SearchAdminUtils.FormatDateTime(dateTime2));
				((Label)(object)lastCrawlDurationLabel).Text = SearchAdminUtils.FormatTimeSpan(DateTime.UtcNow.Subtract(dateTime));
			}
			else
			{
				((Label)(object)lastCrawlBeganLabel).Text = SearchAdminUtils.FormatDateTime(dateTime2);
				DateTime dateTime3 = (DateTime)dataRow["EndTime"];
				DateTime dateTime4 = GetTimeZone().UTCToLocalTime(dateTime3);
				((Label)(object)lastCrawlCompletedLabel).Text = SearchAdminUtils.FormatDateTime(dateTime4);
				((Label)(object)lastCrawlDurationLabel).Text = SearchAdminUtils.FormatTimeSpan(dateTime3.Subtract(dateTime));
			}
		}
		ViewCrawlHistoryLink.NavigateUrl = SearchApplicationAdminPageBase.FormatPageUrl("/_admin/search/CrawlLogCrawls.aspx?csid=" + contentSource.Id.ToString(CultureInfo.CurrentCulture), (IBackupRestore)(object)base.CurrentSearchApplication);
		if (string.IsNullOrEmpty(((TextBox)(object)startAddressesTextBox).Text))
		{
			int count2 = contentSource.StartAddresses.Count;
			string[] array3 = new string[count2];
			for (int j = 0; j < count2; j++)
			{
				array3[j] = contentSource.StartAddresses[j].OriginalString;
			}
			FillStartAddressBox(array3);
		}
		Hashtable hashtable3 = new Hashtable();
		ArrayList arrayList2 = new ArrayList();
		int num7 = -1;
		int num8 = -1;
		int num9 = 0;
		foreach (ContentSource contentSource2 in content.ContentSources)
		{
			string description;
			if (contentSource2.IncrementalCrawlSchedule != null)
			{
				description = contentSource2.IncrementalCrawlSchedule.Description;
				if (!hashtable3.Contains(description))
				{
					if (contentSource2 == contentSource)
					{
						num8 = num9;
					}
					hashtable3.Add(description, num9++);
					arrayList2.Add(contentSource2.IncrementalCrawlSchedule);
				}
				else if (contentSource2 == contentSource)
				{
					num8 = (int)hashtable3[description];
				}
			}
			if (contentSource2.FullCrawlSchedule == null)
			{
				continue;
			}
			description = contentSource2.FullCrawlSchedule.Description;
			if (!hashtable3.Contains(description))
			{
				if (contentSource2 == contentSource)
				{
					num7 = num9;
				}
				hashtable3.Add(description, num9++);
				arrayList2.Add(contentSource2.FullCrawlSchedule);
			}
			else if (contentSource2 == contentSource)
			{
				num7 = (int)hashtable3[description];
			}
		}
		string item = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_NoSchedule_Text);
		((ListControl)(object)scheduleFullDropDown).Items.Add(item);
		((ListControl)(object)scheduleIncDropDown).Items.Add(item);
		if (arrayList2.Count > 0)
		{
			for (int k = 0; k < arrayList2.Count; k++)
			{
				string description2 = ((Schedule)arrayList2[k]).Description;
				((ListControl)(object)scheduleFullDropDown).Items.Add(description2);
				((ListControl)(object)scheduleIncDropDown).Items.Add(description2);
			}
		}
		((ListControl)(object)scheduleFullDropDown).SelectedIndex = num7 + 1;
		((ListControl)(object)scheduleIncDropDown).SelectedIndex = num8 + 1;
		((TextBox)(object)nameTextBox).ReadOnly = contentSource.SystemCreated;
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		int num;
		try
		{
			num = int.Parse(((Page)(object)this).Request.QueryString["cid"], NumberFormatInfo.CurrentInfo);
		}
		catch
		{
			pageLevelError.ErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditContentSource_InvalidContentSourceId_Error);
			return;
		}
		Microsoft.Office.Server.Search.Administration.Content content = new Microsoft.Office.Server.Search.Administration.Content(base.CurrentSearchApplication);
		ContentSource contentSource = null;
		try
		{
			contentSource = content.ContentSources[num];
		}
		catch
		{
			string format = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditContentSource_InvalidContentSourceId_Error);
			pageLevelError.EncodedErrorText = string.Format(CultureInfo.CurrentCulture, format, new object[1] { FormatPageUrlWithSSAId("listcontentsources.aspx") });
			return;
		}
		if (!contentSource.SystemCreated && string.IsNullOrEmpty(((TextBox)(object)startAddressesTextBox).Text) && !(contentSource is BusinessDataContentSource))
		{
			((BaseValidator)(object)valStartAddresses).IsValid = false;
			return;
		}
		if (!contentSource.SystemCreated)
		{
			try
			{
				contentSource.Name = ((TextBox)(object)nameTextBox).Text;
			}
			catch (ArgumentException)
			{
				((BaseValidator)(object)contentSourceNameError).IsValid = false;
				contentSourceNameError.ErrorMessage = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.AddContentSource_DuplicateName_Error);
				return;
			}
		}
		bool flag = true;
		if (contentSource is SharePointContentSource)
		{
			flag = MakeSharepointContentSource((SharePointContentSource)contentSource);
		}
		else if (contentSource is WebContentSource)
		{
			flag = MakeWebsiteContentSource((WebContentSource)contentSource);
		}
		else if (contentSource is FileShareContentSource)
		{
			flag = MakeHierarchicalContentSource((FileShareContentSource)contentSource);
		}
		else if (contentSource is ExchangePublicFolderContentSource)
		{
			flag = MakeExchangeContentSource((ExchangePublicFolderContentSource)contentSource);
		}
		else if (contentSource is O12BusinessDataContentSource)
		{
			flag = MakeO12BdcContentSource((O12BusinessDataContentSource)contentSource);
		}
		else if (contentSource is BusinessDataContentSource)
		{
			flag = MakeBdcContentSource((BusinessDataContentSource)contentSource);
		}
		else if (contentSource is LotusNotesContentSource)
		{
			flag = MakeHierarchicalContentSource((LotusNotesContentSource)contentSource);
		}
		else
		{
			if (!(contentSource is CustomConnectorContentSource))
			{
				if (contentSource is CustomContentSource)
				{
					pageLevelError.ErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditContentSource_EditCustomContentSource_Error);
				}
				else
				{
					pageLevelError.ErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditContentSource_UnsupportedContentSource_Error);
				}
				return;
			}
			flag = MakeExternalConnectorContentSource((CustomConnectorContentSource)contentSource);
		}
		if (!flag)
		{
			return;
		}
		int num2 = 0;
		foreach (ContentSource contentSource2 in content.ContentSources)
		{
			if (contentSource2.Id != num)
			{
				num2++;
				continue;
			}
			break;
		}
		RedirectToCaller();
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		int num;
		try
		{
			num = int.Parse(((Page)(object)this).Request.QueryString["cid"], NumberFormatInfo.CurrentInfo);
		}
		catch
		{
			RedirectToCaller();
			return;
		}
		Microsoft.Office.Server.Search.Administration.Content content = new Microsoft.Office.Server.Search.Administration.Content(base.CurrentSearchApplication);
		int num2 = 0;
		foreach (ContentSource contentSource in content.ContentSources)
		{
			if (contentSource.Id != num)
			{
				num2++;
				continue;
			}
			break;
		}
		RedirectToCaller();
	}

	private void RedirectToCaller()
	{
		string text = ((Page)(object)this).Request.QueryString["ReturnSelectionPage"];
		if (!string.IsNullOrEmpty(text))
		{
			SPUtility.Redirect(FormatPageUrlWithSSAId(text), (SPRedirectFlags)0, HttpContext.Current);
		}
		else
		{
			SPUtility.Redirect(FormatPageUrlWithSSAId("ListContentSources.aspx"), (SPRedirectFlags)1, HttpContext.Current);
		}
	}

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script language='javascript'>");
		stringBuilder.Append("\r\n                    function OnLoad()\r\n                    {\r\n                        OnBaseLoad();\r\n\r\n                        // setup all the control bindings                        \r\n                        if(document.getElementById('");
		stringBuilder.Append(((Control)(object)webSettingsCrawlCustomRadioButton).ClientID);
		stringBuilder.Append("'))\r\n                        {\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)webSettingsCrawlCustomRadioButton).ClientID);
		stringBuilder.Append("').checkboxBindings = \r\n                                ['");
		stringBuilder.Append(((Control)(object)webSettingsPageDepthCheckBox).ClientID);
		stringBuilder.Append("', '");
		stringBuilder.Append(((Control)(object)webSettingsServerHopsCheckBox).ClientID);
		stringBuilder.Append("'];\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)webSettingsPageDepthCheckBox).ClientID);
		stringBuilder.Append("').textboxBinding = '");
		stringBuilder.Append(((Control)(object)webSettingsPageDepthTextBox).ClientID);
		stringBuilder.Append("';\r\n                            document.getElementById('");
		stringBuilder.Append(((Control)(object)webSettingsServerHopsCheckBox).ClientID);
		stringBuilder.Append("').textboxBinding = '");
		stringBuilder.Append(((Control)(object)webSettingsServerHopsTextBox).ClientID);
		stringBuilder.Append("';\r\n                            ClickRadioButton('");
		stringBuilder.Append(((Control)(object)webSettingsCrawlCustomRadioButton).ClientID);
		stringBuilder.Append("', true);\r\n                        }\r\n\r\n                        // initialize the schedule stuff\r\n                        InitializeDropdown('");
		stringBuilder.Append(((Control)(object)scheduleFullDropDown).ClientID);
		stringBuilder.Append("', 'full');\r\n                        InitializeDropdown('");
		stringBuilder.Append(((Control)(object)scheduleIncDropDown).ClientID);
		stringBuilder.Append("', 'inc');\r\n                        ChangeScheduleDropDown(document.getElementById('");
		stringBuilder.Append(((Control)(object)scheduleFullDropDown).ClientID);
		stringBuilder.Append("'), 'full');\r\n                        ChangeScheduleDropDown(document.getElementById('");
		stringBuilder.Append(((Control)(object)scheduleIncDropDown).ClientID);
		stringBuilder.Append("'), 'inc');\r\n                    }\r\n\r\n                    if (_spBodyOnLoadFunctionNames == null)\r\n                    { \r\n                        _spBodyOnLoadFunctionNames = new Array();\r\n                    }\r\n                    _spBodyOnLoadFunctionNames.push('OnLoad');\r\n\r\n                </script>\r\n            ");
		((Page)(object)this).ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "__EditContentSourceScripts__", stringBuilder.ToString());
		RegisterBaseScripts();
	}

	private void DisableAllControls()
	{
		((WebControl)(object)nameTextBox).Enabled = false;
		((WebControl)(object)startAddressesTextBox).Enabled = false;
		((WebControl)(object)scheduleFullDropDown).Enabled = false;
		((WebControl)(object)scheduleIncDropDown).Enabled = false;
		((WebControl)(object)fullCrawlLink).Enabled = false;
		((WebControl)(object)incCrawlLink).Enabled = false;
		((WebControl)(object)cmdOK).Enabled = false;
	}

	public void WebPageDepthValidation(object source, ServerValidateEventArgs args)
	{
		args.IsValid = true;
		if (!((Control)(object)webSettingsSection).Visible || !((CheckBox)(object)webSettingsCrawlCustomRadioButton).Checked || !((CheckBox)(object)webSettingsPageDepthCheckBox).Checked)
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

	public void WebServerHopsValidation(object source, ServerValidateEventArgs args)
	{
		args.IsValid = true;
		if (!((Control)(object)webSettingsSection).Visible || !((CheckBox)(object)webSettingsCrawlCustomRadioButton).Checked || !((CheckBox)(object)webSettingsServerHopsCheckBox).Checked)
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
