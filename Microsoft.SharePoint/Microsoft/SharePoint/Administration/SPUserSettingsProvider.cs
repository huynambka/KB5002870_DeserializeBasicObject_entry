using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A4C RID: 2636
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPUserSettingsProvider
	{
		// Token: 0x17001F25 RID: 7973
		// (get) Token: 0x06006DF4 RID: 28148 RVA: 0x00337A0D File Offset: 0x00335C0D
		// (set) Token: 0x06006DF5 RID: 28149 RVA: 0x00337A15 File Offset: 0x00335C15
		internal SPUserSettingsProviderDefinition ProviderDefinition { get; set; }

		// Token: 0x06006DF6 RID: 28150
		protected abstract bool FillProviderContext(SPUser user, out object providerContext);

		// Token: 0x06006DF7 RID: 28151
		protected abstract bool FillUserSettingsEditorUri(object providerContext, SPUser user, string source, out string userSettingsEditorUri);

		// Token: 0x06006DF8 RID: 28152
		protected abstract bool FillIsUserSettingsInitialized(object providerContext, SPUser user, out bool isUserSettingsInitialized);

		// Token: 0x06006DF9 RID: 28153
		protected abstract bool FillUserSettingsPropertyValue(object providerContext, SPUser user, SPUserSettingsProperty usProperty, out object value);

		// Token: 0x06006DFA RID: 28154
		protected abstract bool FillIsUserSettingsPropertyEditable(object providerContext, SPUser user, SPUserSettingsProperty usProperty, out bool isUserEditable);

		// Token: 0x06006DFB RID: 28155
		protected abstract bool UpdateUserSettingsProperties(object providerContext, SPUser user, SPUserSettingsProperty[] usProperty, object[] values);

		// Token: 0x06006DFC RID: 28156
		public abstract bool IsValid();

		// Token: 0x17001F26 RID: 7974
		// (get) Token: 0x06006DFD RID: 28157
		public abstract string Name { get; }

		// Token: 0x17001F27 RID: 7975
		// (get) Token: 0x06006DFE RID: 28158 RVA: 0x00337A1E File Offset: 0x00335C1E
		// (set) Token: 0x06006DFF RID: 28159 RVA: 0x00337A26 File Offset: 0x00335C26
		public Guid ProviderIdentifier { get; internal set; }

		// Token: 0x17001F28 RID: 7976
		// (get) Token: 0x06006E00 RID: 28160 RVA: 0x00337A2F File Offset: 0x00335C2F
		public string DisplayName
		{
			get
			{
				return this.ProviderDefinition.DisplayName;
			}
		}

		// Token: 0x06006E01 RID: 28161 RVA: 0x00337A3C File Offset: 0x00335C3C
		public string GetUserSettingsEditorUri(object providerContext, SPUser user, Uri sourceUri)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			string empty;
			using (new SPMonitoredScope("SPUserSettingsProvider.FillUserSettingsEditorUri"))
			{
				try
				{
					if (!this.FillUserSettingsEditorUri(providerContext, user, (sourceUri != null) ? sourceUri.ToString() : null, out empty))
					{
						empty = string.Empty;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(820577U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error retrieving User Settings Editor Uri from provider '{0}'", new object[] { this.DisplayName, ex });
					throw;
				}
			}
			return empty;
		}

		// Token: 0x06006E02 RID: 28162 RVA: 0x00337AE0 File Offset: 0x00335CE0
		public bool IsUserSettingsInitialized(object providerContext, SPUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			bool flag;
			using (new SPMonitoredScope("SPUserSettingsProvider.FillIsUserSettingsInitialized"))
			{
				try
				{
					if (!this.FillIsUserSettingsInitialized(providerContext, user, out flag))
					{
						flag = false;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(820578U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error retrieving IsUserSettingsInitialized from provider '{0}'", new object[] { this.DisplayName, ex });
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06006E03 RID: 28163 RVA: 0x00337B70 File Offset: 0x00335D70
		public bool IsUserEditable(object providerContext, SPUser user, SPUserSettingsProperty property)
		{
			bool flag;
			using (new SPMonitoredScope("SPUserSettingsProvider.FillIsUserSettingsPropertyEditable"))
			{
				try
				{
					if (!this.FillIsUserSettingsPropertyEditable(providerContext, user, property, out flag))
					{
						flag = false;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1574095U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error retrieving IsUserSettingsPropertyEditable from provider '{0}'", new object[] { this.DisplayName, ex });
					throw;
				}
			}
			return flag;
		}

		// Token: 0x06006E04 RID: 28164 RVA: 0x00337BF0 File Offset: 0x00335DF0
		public SPRegionalSettings GetUserRegionalSettings(object providerContext, SPUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (!this.IsUserSettingsInitialized(providerContext, user))
			{
				return null;
			}
			SPRegionalSettings spregionalSettings = null;
			using (new SPMonitoredScope("FillUserRegionalSettings"))
			{
				try
				{
					object obj;
					if (!this.FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_FollowWebSettings, out obj) || (bool)obj)
					{
						return spregionalSettings;
					}
					object obj2;
					object obj3;
					object obj4;
					object obj5;
					object obj6;
					object obj7;
					object obj8;
					object obj9;
					object obj10;
					object obj11;
					object obj12;
					object obj13;
					if (this.FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_TimeZone, out obj2) && this.FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_Use24HourFormat, out obj3) && this.FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_LocaleId, out obj4) && this.FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_AdjustHijriDays, out obj5) && this.FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_CalendarType, out obj6) && this.FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_AlternateCalendarType, out obj7) && this.FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_ShowWeekNumber, out obj8) && this.FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_WorkDays, out obj9) && this.FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_WorkDayStartHour, out obj10) && this.FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_WorkDayEndHour, out obj11) && this.FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_FirstDayOfWeek, out obj12) && this.FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Regional_FirstWeekOfYear, out obj13))
					{
						if (user.RegionalSettings != null)
						{
							spregionalSettings = new SPRegionalSettings(user.ParentWeb, (int)user.RegionalSettings.LocaleId, user.RegionalSettings.TimeZone.ID, user.RegionalSettings.Time24, user.RegionalSettings.CalendarType, user.RegionalSettings.AdjustHijriDays, user.RegionalSettings.Collation, user.RegionalSettings.CollationLCID, user.RegionalSettings.AlternateCalendarType, user.RegionalSettings.ShowWeeks, user.RegionalSettings.FirstWeekOfYear, user.RegionalSettings.FirstDayOfWeek, user.RegionalSettings.WorkDays, user.RegionalSettings.WorkDayStartHour, user.RegionalSettings.WorkDayEndHour, user.RegionalSettings.IsUserRegionalSetting);
						}
						else
						{
							spregionalSettings = new SPRegionalSettings(user.ParentWeb);
						}
						if (obj != null)
						{
							spregionalSettings.IsUserRegionalSetting = !(bool)obj;
						}
						if (obj2 != null)
						{
							spregionalSettings.TimeZone = (SPTimeZone)obj2;
						}
						if (obj3 != null)
						{
							spregionalSettings.Time24 = (bool)obj3;
						}
						if (obj4 != null)
						{
							spregionalSettings.LocaleId = Convert.ToUInt32(obj4, CultureInfo.InvariantCulture);
						}
						if (obj5 != null)
						{
							spregionalSettings.AdjustHijriDays = Convert.ToInt16(obj5, CultureInfo.InvariantCulture);
						}
						if (obj6 != null)
						{
							spregionalSettings.CalendarType = Convert.ToInt16(obj6, CultureInfo.InvariantCulture);
						}
						if (obj7 != null)
						{
							spregionalSettings.AlternateCalendarType = Convert.ToInt16(obj7, CultureInfo.InvariantCulture);
						}
						if (obj8 != null)
						{
							spregionalSettings.ShowWeeks = (bool)obj8;
						}
						if (obj9 != null)
						{
							spregionalSettings.WorkDays = Convert.ToInt16(obj9, CultureInfo.InvariantCulture);
						}
						if (obj10 != null)
						{
							spregionalSettings.WorkDayStartHour = Convert.ToInt16(obj10, CultureInfo.InvariantCulture);
						}
						if (obj11 != null)
						{
							spregionalSettings.WorkDayEndHour = Convert.ToInt16(obj11, CultureInfo.InvariantCulture);
						}
						if (obj12 != null)
						{
							spregionalSettings.FirstDayOfWeek = Convert.ToUInt32(obj12, CultureInfo.InvariantCulture);
						}
						if (obj13 != null)
						{
							spregionalSettings.FirstWeekOfYear = Convert.ToInt16(obj13, CultureInfo.InvariantCulture);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(820579U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error retrieving user's regional settings from provider '{0}'", new object[]
					{
						this.ProviderDefinition.DisplayName,
						ex
					});
					throw;
				}
			}
			return spregionalSettings;
		}

		// Token: 0x06006E05 RID: 28165 RVA: 0x00337F68 File Offset: 0x00336168
		public SPLanguageSettings GetUserLanguageSettings(object providerContext, SPUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (!this.IsUserSettingsInitialized(providerContext, user))
			{
				return null;
			}
			SPLanguageSettings splanguageSettings = null;
			using (new SPMonitoredScope("SPUserSettingsProvider.FillUserLanguageSettings"))
			{
				try
				{
					object obj;
					object obj2;
					if (this.FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Language_DisplayLanguages, out obj) && this.FillUserSettingsPropertyValue(providerContext, user, SPUserSettingsProperty.Language_ContentLanguages, out obj2))
					{
						splanguageSettings = new SPLanguageSettings();
						string text = obj as string;
						string text2 = obj2 as string;
						if (!string.IsNullOrEmpty(text))
						{
							splanguageSettings.MUILanguages = SPUtility.CreateLanguageCollectionFromBcp47String(text);
						}
						if (!string.IsNullOrEmpty(text2))
						{
							splanguageSettings.ContentLanguages = SPUtility.CreateLanguageCollectionFromBcp47String(text2);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(820608U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error retrieving user's language settings from provider '{0}'", new object[] { this.DisplayName, ex });
					throw;
				}
			}
			return splanguageSettings;
		}

		// Token: 0x06006E06 RID: 28166 RVA: 0x00338060 File Offset: 0x00336260
		public void UpdateUserRegionalSettings(object providerContext, SPUser user, SPRegionalSettings regionalSettings)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			using (new SPMonitoredScope("SPUserSettingsProvider.UpdateUserRegionalSettings"))
			{
				try
				{
					List<SPUserSettingsProperty> list = new List<SPUserSettingsProperty>();
					List<object> list2 = new List<object>();
					if (regionalSettings == null)
					{
						if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_FollowWebSettings))
						{
							list.Add(SPUserSettingsProperty.Regional_FollowWebSettings);
							list2.Add(true);
						}
					}
					else
					{
						if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_FollowWebSettings))
						{
							list.Add(SPUserSettingsProperty.Regional_FollowWebSettings);
							list2.Add(false);
						}
						if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_TimeZone))
						{
							list.Add(SPUserSettingsProperty.Regional_TimeZone);
							list2.Add(regionalSettings.TimeZone);
						}
						if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_Use24HourFormat))
						{
							list.Add(SPUserSettingsProperty.Regional_Use24HourFormat);
							list2.Add(regionalSettings.Time24);
						}
						if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_LocaleId))
						{
							list.Add(SPUserSettingsProperty.Regional_LocaleId);
							list2.Add(regionalSettings.LocaleId);
						}
						if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_AdjustHijriDays))
						{
							list.Add(SPUserSettingsProperty.Regional_AdjustHijriDays);
							list2.Add(regionalSettings.AdjustHijriDays);
						}
						if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_CalendarType))
						{
							list.Add(SPUserSettingsProperty.Regional_CalendarType);
							list2.Add(regionalSettings.CalendarType);
						}
						if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_AlternateCalendarType))
						{
							list.Add(SPUserSettingsProperty.Regional_AlternateCalendarType);
							list2.Add(regionalSettings.AlternateCalendarType);
						}
						if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_ShowWeekNumber))
						{
							list.Add(SPUserSettingsProperty.Regional_ShowWeekNumber);
							list2.Add(regionalSettings.ShowWeeks);
						}
						if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_WorkDays))
						{
							list.Add(SPUserSettingsProperty.Regional_WorkDays);
							list2.Add(regionalSettings.WorkDays);
						}
						if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_WorkDayStartHour))
						{
							list.Add(SPUserSettingsProperty.Regional_WorkDayStartHour);
							list2.Add(regionalSettings.WorkDayStartHour);
						}
						if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_WorkDayEndHour))
						{
							list.Add(SPUserSettingsProperty.Regional_WorkDayEndHour);
							list2.Add(regionalSettings.WorkDayEndHour);
						}
						if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_FirstDayOfWeek))
						{
							list.Add(SPUserSettingsProperty.Regional_FirstDayOfWeek);
							list2.Add(regionalSettings.FirstDayOfWeek);
						}
						if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Regional_FirstWeekOfYear))
						{
							list.Add(SPUserSettingsProperty.Regional_FirstWeekOfYear);
							list2.Add(regionalSettings.FirstWeekOfYear);
						}
					}
					list.Add(SPUserSettingsProperty.Regional_IsRegionalSettingsInitialized);
					list2.Add(true);
					this.UpdateUserSettingsProperties(providerContext, user, list.ToArray(), list2.ToArray());
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1574096U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error update user's regional settings from provider '{0}'", new object[] { this.DisplayName, ex });
					throw;
				}
			}
		}

		// Token: 0x06006E07 RID: 28167 RVA: 0x00338334 File Offset: 0x00336534
		public void UpdateUserDisplayLanguageSettings(object providerContext, SPUser user, string muiLanguages)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			using (new SPMonitoredScope("SPUserSettingsProvider.UpdateUserDisplayLanguageSettings"))
			{
				try
				{
					muiLanguages = SPUserSettingsProvider.ValidateBcp47String(muiLanguages);
					List<SPUserSettingsProperty> list = new List<SPUserSettingsProperty>();
					List<object> list2 = new List<object>();
					if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Language_DisplayLanguages))
					{
						list.Add(SPUserSettingsProperty.Language_DisplayLanguages);
						list2.Add(muiLanguages);
						list.Add(SPUserSettingsProperty.Regional_IsRegionalSettingsInitialized);
						list2.Add(true);
						this.UpdateUserSettingsProperties(providerContext, user, list.ToArray(), list2.ToArray());
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2127122U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error update user's language settings from provider '{0}'", new object[] { this.DisplayName, ex });
					throw;
				}
			}
		}

		// Token: 0x06006E08 RID: 28168 RVA: 0x00338414 File Offset: 0x00336614
		public void UpdateUserContentLanguageSettings(object providerContext, SPUser user, string contentLanguages)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			using (new SPMonitoredScope("SPUserSettingsProvider.UpdateUserContentLanguageSettings"))
			{
				try
				{
					contentLanguages = SPUserSettingsProvider.ValidateBcp47String(contentLanguages);
					List<SPUserSettingsProperty> list = new List<SPUserSettingsProperty>();
					List<object> list2 = new List<object>();
					if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Language_ContentLanguages))
					{
						list.Add(SPUserSettingsProperty.Language_ContentLanguages);
						list2.Add(contentLanguages);
						list.Add(SPUserSettingsProperty.Regional_IsRegionalSettingsInitialized);
						list2.Add(true);
						this.UpdateUserSettingsProperties(providerContext, user, list.ToArray(), list2.ToArray());
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2127123U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error update user's language settings from provider '{0}'", new object[] { this.DisplayName, ex });
					throw;
				}
			}
		}

		// Token: 0x06006E09 RID: 28169 RVA: 0x003384F4 File Offset: 0x003366F4
		public void UpdateUserLanguageSettings(object providerContext, SPUser user, string muiLanguages, string contentLanguages)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			using (new SPMonitoredScope("SPUserSettingsProvider.UpdateUserLanguageSettings"))
			{
				try
				{
					muiLanguages = SPUserSettingsProvider.ValidateBcp47String(muiLanguages);
					contentLanguages = SPUserSettingsProvider.ValidateBcp47String(contentLanguages);
					List<SPUserSettingsProperty> list = new List<SPUserSettingsProperty>();
					List<object> list2 = new List<object>();
					if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Language_DisplayLanguages))
					{
						list.Add(SPUserSettingsProperty.Language_DisplayLanguages);
						list2.Add(muiLanguages);
					}
					if (this.IsUserEditable(providerContext, user, SPUserSettingsProperty.Language_ContentLanguages))
					{
						list.Add(SPUserSettingsProperty.Language_ContentLanguages);
						list2.Add(contentLanguages);
					}
					if (list.Count > 0)
					{
						list.Add(SPUserSettingsProperty.Regional_IsRegionalSettingsInitialized);
						list2.Add(true);
						this.UpdateUserSettingsProperties(providerContext, user, list.ToArray(), list2.ToArray());
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1574097U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error update user's language settings from provider '{0}'", new object[] { this.DisplayName, ex });
					throw;
				}
			}
		}

		// Token: 0x06006E0A RID: 28170 RVA: 0x00338608 File Offset: 0x00336808
		public object GetProviderContext(SPUser user)
		{
			object obj;
			using (new SPMonitoredScope("SPUserSettingsProvider.GetProviderContext"))
			{
				try
				{
					if (!this.FillProviderContext(user, out obj))
					{
						obj = null;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1574098U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error update user's language settings from provider '{0}'", new object[] { this.DisplayName, ex });
					throw;
				}
			}
			return obj;
		}

		// Token: 0x06006E0B RID: 28171 RVA: 0x00338688 File Offset: 0x00336888
		private static string ValidateBcp47String(string languages)
		{
			return SPUtility.Bcp47StringFromLanguageCollection(SPUtility.CreateLanguageCollectionFromBcp47String(languages));
		}
	}
}
