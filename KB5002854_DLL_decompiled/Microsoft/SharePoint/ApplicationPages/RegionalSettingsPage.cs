using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class RegionalSettingsPage : WebAdminPageBase
{
	private const uint CALENDARTYPE_TAIWAN = 4u;

	protected Button BtnUpdateRegionalSettings;

	protected DropDownList DdlwebLCID;

	protected DropDownList DdlwebCalType;

	protected DropDownList DdlwebCalTypeWithTaiwan;

	protected DropDownList DdlwebHijriDays;

	protected DropDownList DdlwebTimeZone;

	protected DropDownList DdlwebCollation;

	protected PlaceHolder PanelAdvanceHijri;

	protected PlaceHolder PanelTimeFormat;

	protected PlaceHolder PanelFollowWebRegionalSettings;

	protected PlaceHolder PanelSortOrder;

	protected CheckBox ChkFollowWebRegionalSettings;

	protected CheckBox ChkShowWeekNumber;

	protected DropDownList DdlwebAltCalType;

	protected DropDownList DdlwebAltCalTypeWithTaiwan;

	protected CheckBoxList ChkListWeeklyMultiDays;

	protected DropDownList DdlFirstDayOfWeek;

	protected DropDownList DdlFirstWeekOfYear;

	protected DropDownList DdlStartTime;

	protected DropDownList DdlEndTime;

	protected DropDownList DdlTimeFormat;

	protected PlaceHolder PanelLanguagePreferences;

	protected Literal RegionalSettingsPageTitle;

	protected DelegateControl RegionalSettingsExtensionsDelegate;

	protected LanguagePickerControl languagePicker;

	private bool m_bIsUserRegionalSettingPage;

	private string m_strRedirectPage = "settings.aspx";

	private bool m_bHideTaiwanCalendar = true;

	private bool m_bFollowWebRegionalSettings = true;

	private SPRegionalSettingFieldIndexerToggle m_IndexToggler;

	private static readonly Guid UnsupportedSortLocalesKillSwitch = new Guid("5dbe3730-bfc7-43ba-9c12-5dde20537a0e");

	internal SPRegionalSettingFieldIndexerToggle IndexToggler
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			if (m_IndexToggler == null)
			{
				m_IndexToggler = new SPRegionalSettingFieldIndexerToggle();
			}
			return m_IndexToggler;
		}
	}

	protected bool IsUserRegionalSettingPage => m_bIsUserRegionalSettingPage;

	private void UpdateCalendarPanel(int nCalendarType, int nAltCalendarType, int nWebLCID)
	{
		UpdateAdvanceHijriPanel(nCalendarType);
		DdlwebCalTypeWithTaiwan.Visible = !m_bHideTaiwanCalendar;
		DdlwebCalType.Visible = m_bHideTaiwanCalendar;
		DdlwebAltCalTypeWithTaiwan.Visible = !m_bHideTaiwanCalendar;
		DdlwebAltCalType.Visible = m_bHideTaiwanCalendar;
		for (int i = 0; i < (m_bHideTaiwanCalendar ? DdlwebCalType.Items.Count : DdlwebCalTypeWithTaiwan.Items.Count); i++)
		{
			if (nCalendarType == int.Parse(m_bHideTaiwanCalendar ? DdlwebCalType.Items[i].Value : DdlwebCalTypeWithTaiwan.Items[i].Value))
			{
				if (m_bHideTaiwanCalendar)
				{
					DdlwebCalType.SelectedIndex = i;
				}
				else
				{
					DdlwebCalTypeWithTaiwan.SelectedIndex = i;
				}
			}
		}
		for (int j = 0; j < (m_bHideTaiwanCalendar ? DdlwebAltCalType.Items.Count : DdlwebAltCalTypeWithTaiwan.Items.Count); j++)
		{
			if (nAltCalendarType == int.Parse(m_bHideTaiwanCalendar ? DdlwebAltCalType.Items[j].Value : DdlwebAltCalTypeWithTaiwan.Items[j].Value))
			{
				if (m_bHideTaiwanCalendar)
				{
					DdlwebAltCalType.SelectedIndex = j;
				}
				else
				{
					DdlwebAltCalTypeWithTaiwan.SelectedIndex = j;
				}
			}
		}
	}

	private void UpdateAdvanceHijriPanel(int nCalendarType)
	{
		PanelAdvanceHijri.Visible = 6 == nCalendarType;
	}

	private void UpdateTimeFormatPanel(bool bTime24, int nWebLCID)
	{
		DdlTimeFormat.Enabled = true;
		if (bTime24)
		{
			DdlTimeFormat.SelectedIndex = 1;
			bool enabled = false;
			CultureInfo cultureInfo = new CultureInfo(nWebLCID, useUserOverride: false);
			string[] allDateTimePatterns = cultureInfo.DateTimeFormat.GetAllDateTimePatterns('t');
			string[] array = allDateTimePatterns;
			foreach (string text in array)
			{
				if (text.IndexOf('t') != -1)
				{
					enabled = true;
					break;
				}
			}
			DdlTimeFormat.Enabled = enabled;
		}
		else
		{
			DdlTimeFormat.SelectedIndex = 0;
		}
	}

	private void UpdateLanguagePreferencesPanel(SPLanguageSettings languageSettings)
	{
		string uiLangsInitialValue = SPUtility.Bcp47StringFromLanguageCollection(languageSettings.MUILanguages);
		string contentLangsInitialValue = SPUtility.Bcp47StringFromLanguageCollection(languageSettings.ContentLanguages);
		languagePicker.SetInitialValues(uiLangsInitialValue, contentLangsInitialValue);
	}

	private void PopulateLocaleList(int lcidWeb)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		SPLocaleCollection locales = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.Locales;
		if (((UnsecuredLayoutsPageBase)this).Web.Language == 1033)
		{
			foreach (SPLocale item in (SPBaseCollection)locales)
			{
				SPLocale val = item;
				int lCID = val.LCID;
				ListItem listItem = new ListItem(val.DisplayName, lCID.ToString());
				listItem.Selected = lCID == lcidWeb;
				DdlwebLCID.Items.Add(listItem);
			}
			return;
		}
		SortedList sortedList = new SortedList(new CaseInsensitiveComparer(((UnsecuredLayoutsPageBase)this).Web.LanguageCulture));
		foreach (SPLocale item2 in (SPBaseCollection)locales)
		{
			SPLocale val2 = item2;
			ListItem listItem2 = new ListItem(val2.DisplayName, val2.LCID.ToString());
			listItem2.Selected = val2.LCID == lcidWeb;
			sortedList.Add(val2.DisplayName, listItem2);
		}
		for (int i = 0; i < sortedList.Count; i++)
		{
			DdlwebLCID.Items.Add((ListItem)sortedList.GetByIndex(i));
		}
	}

	private void PopulateCollationList(int nWebCollation, int nWebCollationLCID)
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("CollationName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("CollationIndex", typeof(int)));
		switch (nWebCollationLCID)
		{
		case 4174:
			nWebCollationLCID = 1038;
			break;
		case 2087:
			nWebCollationLCID = 1063;
			break;
		}
		if (!SPKillSwitch.IsActivated(UnsupportedSortLocalesKillSwitch, "2/8/2018", "STS_FixUnsupportedSortLocalesOnRegionalSettingsPage"))
		{
			int num = nWebCollationLCID;
			if (num == 66577)
			{
				nWebCollationLCID = 1041;
			}
		}
		CaseInsensitiveComparer comparer = new CaseInsensitiveComparer(new CultureInfo(nWebCollationLCID));
		SortedList sortedList = new SortedList(comparer);
		string text = SPResource.GetString("GeneralCollation", new object[0]);
		for (int i = 0; i < 50; i++)
		{
			string text2 = SPResource.GetString("Collation" + i, new object[0]);
			if (text2 == text)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[0] = text2;
				dataRow[1] = i;
				dataTable.Rows.Add(dataRow);
			}
			else if (i != 49 || SPUtility.IsGB18030CollationSupportedBySQL(((UnsecuredLayoutsPageBase)this).Web))
			{
				sortedList.Add(text2, i);
			}
		}
		int selectedIndex = 0;
		for (int j = 0; j < sortedList.Count; j++)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = sortedList.GetKey(j);
			int num2 = (int)sortedList.GetByIndex(j);
			dataRow[1] = num2;
			dataTable.Rows.Add(dataRow);
			if (num2 == nWebCollation)
			{
				selectedIndex = dataTable.Rows.Count - 1;
			}
		}
		DdlwebCollation.DataSource = dataTable;
		DdlwebCollation.DataTextField = "CollationName";
		DdlwebCollation.DataValueField = "CollationIndex";
		DdlwebCollation.DataBind();
		DdlwebCollation.SelectedIndex = selectedIndex;
	}

	private void PopulateTimeZoneList(int nCurrentTimeZone)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		SPTimeZoneCollection timeZones = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.TimeZones;
		foreach (SPTimeZone item in (SPBaseCollection)timeZones)
		{
			SPTimeZone val = item;
			int iD = val.ID;
			ListItem listItem = new ListItem(val.Description, iD.ToString());
			listItem.Selected = val.ID == nCurrentTimeZone;
			DdlwebTimeZone.Items.Add(listItem);
		}
	}

	private void PopulateWorkWeek(string strWorkDays, uint nFirstDayOfWeek, short nFirstWeekOfYear)
	{
		if (strWorkDays != null && strWorkDays.Length == 7)
		{
			for (int i = 0; i < ChkListWeeklyMultiDays.Items.Count; i++)
			{
				ChkListWeeklyMultiDays.Items[i].Selected = strWorkDays[i] == '1';
			}
		}
		for (int i = 0; i < DdlFirstDayOfWeek.Items.Count; i++)
		{
			if (nFirstDayOfWeek == uint.Parse(DdlFirstDayOfWeek.Items[i].Value))
			{
				DdlFirstDayOfWeek.SelectedIndex = i;
			}
		}
		for (int i = 0; i < DdlFirstWeekOfYear.Items.Count; i++)
		{
			if (nFirstWeekOfYear == short.Parse(DdlFirstWeekOfYear.Items[i].Value))
			{
				DdlFirstWeekOfYear.SelectedIndex = i;
			}
		}
	}

	private void PopulateWorkDayHours(int nWebLCID, int nCalendarType, bool bTime24, int nWorkDayStartHour, int nWorkDayEndHour)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		DateOptions val = new DateOptions(nWebLCID.ToString(CultureInfo.InvariantCulture), (SPCalendarType)nCalendarType, (string)null, (string)null, (string)null, (string)null, (string)null);
		DdlStartTime.DataSource = val.GetHoursString(bTime24, true);
		DdlStartTime.DataBind();
		DdlEndTime.DataSource = val.GetHoursString(bTime24, true);
		DdlEndTime.DataBind();
		DdlStartTime.SelectedIndex = nWorkDayStartHour;
		DdlEndTime.SelectedIndex = nWorkDayEndHour;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (SPRequestParameterUtility.QueryStringEquals(((Page)(object)this).Request, "Type", "user", StringComparison.OrdinalIgnoreCase))
		{
			m_bIsUserRegionalSettingPage = true;
			m_strRedirectPage = "userdisp.aspx?Force=True&ID=" + ((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID;
		}
		if (!m_bIsUserRegionalSettingPage)
		{
			((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).CheckPermissions((SPBasePermissions)4611686018427387904L);
		}
		PanelFollowWebRegionalSettings.Visible = m_bIsUserRegionalSettingPage;
		PanelSortOrder.Visible = !m_bIsUserRegionalSettingPage;
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			PanelLanguagePreferences.Visible = m_bIsUserRegionalSettingPage;
		}
		if (((Control)(object)this).Page.IsPostBack)
		{
			string text = ((Page)(object)this).Request["__EVENTTARGET"];
			Control control = null;
			if (!string.IsNullOrEmpty(text) && (control = ((Control)(object)this).Page.FindControl(text)) != null)
			{
				control.Focus();
			}
			else
			{
				DdlwebLCID.Focus();
			}
		}
		else
		{
			DdlwebLCID.Focus();
			BtnUpdateRegionalSettings.Enabled = !base.IsReadOnly;
			SPUser currentUser = ((UnsecuredLayoutsPageBase)this).Web.CurrentUser;
			if (m_bIsUserRegionalSettingPage && currentUser.RegionalSettings == null)
			{
				ChkFollowWebRegionalSettings.Checked = true;
			}
			if (m_bIsUserRegionalSettingPage)
			{
				SQM.DpIncrementOne((SQMDP)6181);
				m_bFollowWebRegionalSettings = ChkFollowWebRegionalSettings.Checked;
			}
			else
			{
				SQM.DpIncrementOne((SQMDP)6180);
			}
			int num;
			int calendarType;
			int iD;
			int adjustHijriDays;
			bool time;
			int collation;
			int collationLCID;
			int alternateCalendarType;
			bool showWeeks;
			short workDays;
			uint firstDayOfWeek;
			short firstWeekOfYear;
			int nWorkDayStartHour;
			int nWorkDayEndHour;
			if (m_bIsUserRegionalSettingPage && currentUser.RegionalSettings != null)
			{
				num = (int)currentUser.RegionalSettings.LocaleId;
				calendarType = currentUser.RegionalSettings.CalendarType;
				iD = currentUser.RegionalSettings.TimeZone.ID;
				adjustHijriDays = currentUser.RegionalSettings.AdjustHijriDays;
				time = currentUser.RegionalSettings.Time24;
				collation = currentUser.RegionalSettings.Collation;
				collationLCID = (int)currentUser.RegionalSettings.CollationLCID;
				alternateCalendarType = currentUser.RegionalSettings.AlternateCalendarType;
				showWeeks = currentUser.RegionalSettings.ShowWeeks;
				workDays = currentUser.RegionalSettings.WorkDays;
				firstDayOfWeek = currentUser.RegionalSettings.FirstDayOfWeek;
				firstWeekOfYear = currentUser.RegionalSettings.FirstWeekOfYear;
				nWorkDayStartHour = currentUser.RegionalSettings.WorkDayStartHour / 60;
				nWorkDayEndHour = currentUser.RegionalSettings.WorkDayEndHour / 60;
			}
			else
			{
				num = ((UnsecuredLayoutsPageBase)this).Web.Locale.LCID;
				calendarType = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.CalendarType;
				iD = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.TimeZone.ID;
				adjustHijriDays = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.AdjustHijriDays;
				time = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.Time24;
				collation = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.Collation;
				collationLCID = (int)((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.CollationLCID;
				alternateCalendarType = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.AlternateCalendarType;
				showWeeks = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.ShowWeeks;
				workDays = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.WorkDays;
				firstDayOfWeek = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.FirstDayOfWeek;
				firstWeekOfYear = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.FirstWeekOfYear;
				nWorkDayStartHour = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.WorkDayStartHour / 60;
				nWorkDayEndHour = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.WorkDayEndHour / 60;
			}
			PopulateLocaleList(num);
			m_bHideTaiwanCalendar = SPUtility.HideTaiwanCalendar(((UnsecuredLayoutsPageBase)this).Web, num);
			UpdateCalendarPanel(calendarType, alternateCalendarType, num);
			for (int i = 0; i < DdlwebHijriDays.Items.Count; i++)
			{
				if (adjustHijriDays == int.Parse(DdlwebHijriDays.Items[i].Value))
				{
					DdlwebHijriDays.SelectedIndex = i;
					break;
				}
			}
			ChkShowWeekNumber.Checked = showWeeks;
			PopulateTimeZoneList(iD);
			string strWorkDays = SPUtility.BitsToString(workDays, 7);
			PopulateWorkWeek(strWorkDays, firstDayOfWeek, firstWeekOfYear);
			PopulateWorkDayHours(num, calendarType, time, nWorkDayStartHour, nWorkDayEndHour);
			UpdateTimeFormatPanel(time, num);
			PopulateCollationList(collation, collationLCID);
			if (m_bIsUserRegionalSettingPage && SPUtility.ContextCompatibilityLevel >= 15)
			{
				UpdateLanguagePreferencesPanel(currentUser.LanguageSettings);
			}
		}
		if (m_bIsUserRegionalSettingPage && SPUtility.ContextCompatibilityLevel >= 15)
		{
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "_SetLanguagePickerControl_" + ((Control)(object)this).ClientID, "_spBodyOnLoadFunctionNames.push('OnLanguageSettingsInit');");
		}
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			if (m_bIsUserRegionalSettingPage)
			{
				RegionalSettingsPageTitle.Text = (string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_languageandregion_pagetitle", CultureInfo.CurrentCulture);
			}
			else
			{
				RegionalSettingsPageTitle.Text = (string)HttpContext.GetGlobalResourceObject("wss", "regionalsetng_pagetitle", CultureInfo.CurrentCulture);
			}
		}
	}

	private SPRegionalSettings UpdateRegionalSettings(SPRegionalSettings spRegionalSettings)
	{
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Expected O, but got Unknown
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		int num = int.Parse(DdlwebLCID.SelectedItem.Value);
		m_bHideTaiwanCalendar = SPUtility.HideTaiwanCalendar(((UnsecuredLayoutsPageBase)this).Web, num);
		short num2 = short.Parse(m_bHideTaiwanCalendar ? DdlwebCalType.SelectedItem.Value : DdlwebCalTypeWithTaiwan.SelectedItem.Value);
		ushort num3 = ushort.Parse(DdlwebTimeZone.SelectedItem.Value);
		short num4 = short.Parse(DdlwebHijriDays.SelectedItem.Value);
		bool flag = false;
		short num5 = short.Parse(m_bHideTaiwanCalendar ? DdlwebAltCalType.SelectedItem.Value : DdlwebAltCalTypeWithTaiwan.SelectedItem.Value);
		uint num6 = uint.Parse(DdlFirstDayOfWeek.SelectedItem.Value);
		short num7 = short.Parse(DdlFirstWeekOfYear.SelectedItem.Value);
		int num8 = 0;
		short num9 = (short)(DdlStartTime.SelectedIndex * 60);
		short num10 = (short)(DdlEndTime.SelectedIndex * 60);
		if (spRegionalSettings.LocaleId != num)
		{
			SQM.DpIncrementOne((SQMDP)6173);
		}
		spRegionalSettings.LocaleId = (uint)num;
		if (spRegionalSettings.CalendarType != num2)
		{
			SQM.DpIncrementOne((SQMDP)6169);
		}
		spRegionalSettings.CalendarType = num2;
		if (spRegionalSettings.TimeZone.ID != num3)
		{
			SQM.DpIncrementOne((SQMDP)6176);
		}
		spRegionalSettings.TimeZone.ID = num3;
		if (spRegionalSettings.AdjustHijriDays != num4)
		{
			SQM.DpIncrementOne((SQMDP)6166);
		}
		spRegionalSettings.AdjustHijriDays = num4;
		flag = ((DdlTimeFormat.SelectedIndex == 1 || !PanelTimeFormat.Visible) ? true : false);
		if (spRegionalSettings.Time24 != flag)
		{
			SQM.DpIncrementOne((SQMDP)6175);
		}
		spRegionalSettings.Time24 = flag;
		bool canToggleFieldIndexers = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPRegionalSettingsToggleIndexers);
		if (!m_bIsUserRegionalSettingPage)
		{
			short newCollation = short.Parse(DdlwebCollation.SelectedItem.Value);
			if (spRegionalSettings.Collation != newCollation)
			{
				string strNvpList = null;
				string strNvpField = null;
				bool bIndexed = false;
				Guid guidSite = ((UnsecuredLayoutsPageBase)this).Web.Site.ID;
				Guid guidWeb = ((UnsecuredLayoutsPageBase)this).Web.ID;
				bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
				bool listHasCorrectBaseType;
				bool listIsIndexThrottled;
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_000c: Expected O, but got Unknown
					//IL_008f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0095: Expected O, but got Unknown
					//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
					//IL_01f4: Expected O, but got Unknown
					//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
					//IL_00d7: Expected O, but got Unknown
					//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
					//IL_00de: Invalid comparison between Unknown and I4
					//IL_021a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0221: Expected O, but got Unknown
					//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
					//IL_00e7: Invalid comparison between Unknown and I4
					//IL_022c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0232: Invalid comparison between Unknown and I4
					//IL_0236: Unknown result type (might be due to invalid IL or missing references)
					//IL_023c: Invalid comparison between Unknown and I4
					//IL_0126: Unknown result type (might be due to invalid IL or missing references)
					//IL_012c: Invalid comparison between Unknown and I4
					SPSite val = new SPSite(guidSite);
					try
					{
						if (newCollation == 49 && !SPUtility.SupportNewGB18030Collation(((UnsecuredLayoutsPageBase)this).Web))
						{
							val.ContentDatabase.ProvisionNewCollation();
						}
						SPWeb val2 = val.OpenWeb(guidWeb);
						try
						{
							SPSecurity.CatchAccessDeniedException = false;
							if (canToggleFieldIndexers)
							{
								IndexToggler.InitWeb(val2);
								foreach (SPList item in (SPBaseCollection)val2.Lists)
								{
									SPList val3 = item;
									if (!val3.HasExternalDataSource)
									{
										listHasCorrectBaseType = SPRegionalSettingFieldIndexerToggle.IsCorrectBaseTemplate(val3);
										listIsIndexThrottled = val3.IsIndexingThrottled;
										foreach (SPField item2 in (SPBaseCollection)val3.Fields)
										{
											SPField val4 = item2;
											if ((int)val4.Type == 2 || (int)val4.Type == 6)
											{
												if (val4.Indexed && listHasCorrectBaseType && !listIsIndexThrottled)
												{
													IndexToggler.Add(val3, val4);
												}
												else if (val4.Indexed || (int)val4.IndexStatus == 2)
												{
													bIndexed = true;
													try
													{
														SPList val5 = ((UnsecuredLayoutsPageBase)this).Web.Lists[val3.ID];
														if (val5.DoesUserHavePermissionsForUI((SPBasePermissions)65536))
														{
															strNvpList = val3.Title;
															strNvpField = val4.Title;
														}
													}
													catch
													{
													}
													break;
												}
											}
										}
										if (strNvpField != null)
										{
											break;
										}
									}
								}
							}
							else
							{
								foreach (SPList item3 in (SPBaseCollection)val2.Lists)
								{
									SPList val6 = item3;
									if (!val6.HasExternalDataSource)
									{
										foreach (SPField item4 in (SPBaseCollection)val6.Fields)
										{
											SPField val7 = item4;
											if (val7.Indexed && ((int)val7.Type == 2 || (int)val7.Type == 6))
											{
												bIndexed = true;
												try
												{
													SPList val8 = ((UnsecuredLayoutsPageBase)this).Web.Lists[val6.ID];
													if (val8.DoesUserHavePermissionsForUI((SPBasePermissions)65536))
													{
														strNvpList = val6.Title;
														strNvpField = val7.Title;
													}
												}
												catch
												{
												}
												break;
											}
										}
										if (strNvpField != null)
										{
											break;
										}
									}
								}
							}
							if (canToggleFieldIndexers && strNvpField == null)
							{
								IndexToggler.TurnOffIndexers();
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				});
				SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
				if (bIndexed)
				{
					string text = ((strNvpField == null) ? SPResource.GetString("SiteWithIndexingEnabledGeneral", new object[0]) : SPResource.GetString("SiteWithIndexingEnabled", new object[2] { strNvpField, strNvpList }));
					throw new SPException(text);
				}
				SQM.DpIncrementOne((SQMDP)6170);
				spRegionalSettings.Collation = newCollation;
			}
			else
			{
				spRegionalSettings.Collation = newCollation;
			}
		}
		if (spRegionalSettings.AlternateCalendarType != num5)
		{
			SQM.DpIncrementOne((SQMDP)6167);
		}
		spRegionalSettings.AlternateCalendarType = num5;
		if (spRegionalSettings.ShowWeeks != ChkShowWeekNumber.Checked)
		{
			SQM.DpIncrementOne((SQMDP)6174);
		}
		spRegionalSettings.ShowWeeks = ChkShowWeekNumber.Checked;
		if (spRegionalSettings.FirstDayOfWeek != num6)
		{
			SQM.DpIncrementOne((SQMDP)6171);
		}
		spRegionalSettings.FirstDayOfWeek = num6;
		if (spRegionalSettings.FirstWeekOfYear != num7)
		{
			SQM.DpIncrementOne((SQMDP)6172);
		}
		spRegionalSettings.FirstWeekOfYear = num7;
		foreach (ListItem item5 in ChkListWeeklyMultiDays.Items)
		{
			num8 = (num8 << 1) | (item5.Selected ? 1 : 0);
		}
		if (spRegionalSettings.WorkDays != (short)num8)
		{
			SQM.DpIncrementOne((SQMDP)6178);
		}
		spRegionalSettings.WorkDays = (short)num8;
		if (spRegionalSettings.WorkDayStartHour != num9)
		{
			SQM.DpIncrementOne((SQMDP)6179);
		}
		spRegionalSettings.WorkDayStartHour = num9;
		if (DdlStartTime.SelectedIndex > DdlEndTime.SelectedIndex)
		{
			spRegionalSettings.WorkDayEndHour = spRegionalSettings.WorkDayStartHour;
		}
		else
		{
			if (spRegionalSettings.WorkDayEndHour != num10)
			{
				SQM.DpIncrementOne((SQMDP)6177);
			}
			spRegionalSettings.WorkDayEndHour = num10;
		}
		return spRegionalSettings;
	}

	protected void BtnUpdateRegionalSettings_Click(object sender, EventArgs e)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		SPUser currentUser = ((UnsecuredLayoutsPageBase)this).Web.CurrentUser;
		if (m_bIsUserRegionalSettingPage)
		{
			if (m_bFollowWebRegionalSettings != ChkFollowWebRegionalSettings.Checked)
			{
				SQM.DpIncrementOne((SQMDP)6638);
			}
			if (!ChkFollowWebRegionalSettings.Checked)
			{
				if (currentUser.RegionalSettings == null)
				{
					currentUser.RegionalSettings = new SPRegionalSettings(((UnsecuredLayoutsPageBase)this).Web, true);
				}
				currentUser.RegionalSettings = UpdateRegionalSettings(currentUser.RegionalSettings);
			}
			else
			{
				currentUser.RegionalSettings = null;
			}
		}
		else
		{
			((UnsecuredLayoutsPageBase)this).Web.RegionalSettings = UpdateRegionalSettings(((UnsecuredLayoutsPageBase)this).Web.RegionalSettings);
			GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
			try
			{
				((UnsecuredLayoutsPageBase)this).Web.Update();
				IndexToggler.RestoreIndexes();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		if (m_bIsUserRegionalSettingPage && SPUtility.ContextCompatibilityLevel >= 15)
		{
			currentUser.LanguageSettings.MUILanguages = SPUtility.CreateLanguageCollectionFromBcp47String(languagePicker.UILanguages);
			currentUser.LanguageSettings.ContentLanguages = SPUtility.CreateLanguageCollectionFromBcp47String(languagePicker.ContentLanguages);
		}
		currentUser.Update();
		object obj = null;
		obj = ((!m_bIsUserRegionalSettingPage) ? ((object)((UnsecuredLayoutsPageBase)this).Web) : ((object)currentUser));
		RegionalSettingsExtensionsDelegate.CallFormSaveForChildren(obj);
		SPUtility.Redirect(m_strRedirectPage, (SPRedirectFlags)21, ((Control)(object)this).Context);
	}

	protected new void CancelButtonClick(object sender, EventArgs e)
	{
		SPUtility.Redirect(m_strRedirectPage, (SPRedirectFlags)21, ((Control)(object)this).Context);
	}

	protected void DdlWebLCIDIndex_Changed(object sender, EventArgs e)
	{
		int num = int.Parse(DdlwebLCID.SelectedItem.Value);
		int defaultCalendarType = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.GetDefaultCalendarType(num);
		m_bHideTaiwanCalendar = SPUtility.HideTaiwanCalendar(((UnsecuredLayoutsPageBase)this).Web, num);
		UpdateCalendarPanel(defaultCalendarType, 0, num);
		bool defaultTime = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.GetDefaultTime24((uint)num);
		UpdateTimeFormatPanel(defaultTime, num);
		int defaultCollation = ((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.GetDefaultCollation(num);
		PopulateCollationList(defaultCollation, num);
		PopulateWorkDayHours(num, defaultCalendarType, DdlTimeFormat.SelectedIndex == 1 || !PanelTimeFormat.Visible, DdlStartTime.SelectedIndex, DdlEndTime.SelectedIndex);
		CultureInfo cultureInfo = new CultureInfo(num, useUserOverride: false);
		PopulateWorkWeek("0111110", (uint)cultureInfo.DateTimeFormat.FirstDayOfWeek, (short)cultureInfo.DateTimeFormat.CalendarWeekRule);
	}

	protected void DdlwebCalTypeIndex_Changed(object sender, EventArgs e)
	{
		int nCalendarType = int.Parse(DdlwebCalType.SelectedItem.Value);
		UpdateAdvanceHijriPanel(nCalendarType);
	}

	protected void DdlwebCalTypeWithTaiwanIndex_Changed(object sender, EventArgs e)
	{
		int nCalendarType = int.Parse(DdlwebCalTypeWithTaiwan.SelectedItem.Value);
		UpdateAdvanceHijriPanel(nCalendarType);
	}
}
